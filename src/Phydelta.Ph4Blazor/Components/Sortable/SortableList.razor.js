// SortableList (#33, ADR-008): drag and drop with pointer events (mouse, pen and touch, with a long press outside the
// handle), instead of SortableJS and HTML5 drag and drop (which does not work with a finger in every browser, does not
// allow handles or delays, and would send .NET a continuous dragover). It does not change the DOM that Blazor paints: the
// copy that follows the pointer goes in the body (position by CSSOM, compatible with a strict CSP) and the provisional
// position is painted by .NET, which is notified only when it changes. It also filters the keys of the focused element
// (prevents their default action) and passes them to .NET, which keeps the state; and scrolls the page or the container
// near the edges.

const LIST = '[data-p4b-sortable]';
const ITEM = '[data-p4b-sortable-item]';
const HANDLE = '[data-p4b-sortable-handle]';
const FOCUS = '[data-p4b-sortable-focus]';
const FIELDS = 'input, textarea, select, option, [contenteditable=""], [contenteditable="true"]';
const KEYS = new Set([' ', 'Enter', 'Escape', 'Tab', 'ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Home', 'End']);
const THRESHOLD = 4;
const EDGE = 40;
const SPEED = 12;

const split = value => String(value || '').split(/\s+/).filter(Boolean);
const itemsOf = list => Array.from(list.children).filter(e => e.matches(ITEM));

/**
 * Connects a SortableList. options: { touchDelay, mirrorClass, draggingClass }. The group, orientation, handles and whether it
 * is disabled are read from the DOM (data-p4b-sortable-*) on each gesture. Returns an object with focus(index) and
 * dispose().
 */
export function create(container, dotnet, options) {
  const touchDelay = Math.max(0, Number(options?.touchDelay ?? 100));
  const mirrorClasses = split(options?.mirrorClass);
  const draggingClasses = split(options?.draggingClass);
  let pending = null;
  let drag = null;

  function itemOf(target) {
    const item = target instanceof Element ? target.closest(ITEM) : null;
    return item && item.parentElement === container ? item : null;
  }

  // ---------------------------------------------------------------------------------------------------------------
  // Pointer
  // ---------------------------------------------------------------------------------------------------------------

  function onPointerDown(e) {
    if (pending || drag || !e.isPrimary || (e.pointerType === 'mouse' && e.button !== 0)
      || container.hasAttribute('data-p4b-sortable-disabled')) {
      return;
    }
    const item = itemOf(e.target);
    if (!item || item.hasAttribute('data-p4b-sortable-disabled') || item.hasAttribute('data-p4b-sortable-moving')) {
      return;
    }
    const handle = e.target.closest(HANDLE);
    const ownHandle = handle && handle.closest(ITEM) === item ? handle : null;
    if (container.hasAttribute('data-p4b-sortable-handles') ? !ownHandle : e.target.closest(FIELDS)) {
      return;
    }
    // With a finger and outside the handle, dragging starts after a long press: before that, the gesture scrolls the page.
    const delayed = e.pointerType === 'touch' && !ownHandle;
    pending = {
      item,
      index: itemsOf(container).indexOf(item),
      pointerId: e.pointerId,
      x: e.clientX,
      y: e.clientY,
      ready: !delayed,
      timer: 0,
    };
    if (delayed) {
      pending.timer = setTimeout(() => {
        if (pending) {
          pending.ready = true;
          start(pending.x, pending.y);
        }
      }, touchDelay);
    }
    listen(true);
  }

  function onPointerMove(e) {
    if (pending && e.pointerId === pending.pointerId) {
      const moved = Math.hypot(e.clientX - pending.x, e.clientY - pending.y) > THRESHOLD;
      if (!pending.ready) {
        if (moved) {
          abortPending();
        }
      } else if (moved) {
        start(e.clientX, e.clientY);
      }
      return;
    }
    if (drag && e.pointerId === drag.pointerId) {
      drag.x = e.clientX;
      drag.y = e.clientY;
      place();
      hitTest();
    }
  }

  function onPointerUp(e) {
    if (pending && e.pointerId === pending.pointerId) {
      abortPending();
    } else if (drag && e.pointerId === drag.pointerId) {
      finish(e.type === 'pointerup');
    }
  }

  function onDocumentKeyDown(e) {
    if (drag && e.key === 'Escape') {
      e.preventDefault();
      e.stopPropagation();
      finish(false);
    }
  }

  // While dragging with a finger, neither scrolling nor the long-press context menu.
  function onTouchMove(e) {
    if ((drag || pending?.ready) && e.cancelable) {
      e.preventDefault();
    }
  }

  function onContextMenu(e) {
    if (drag || pending?.ready) {
      e.preventDefault();
    }
  }

  function onBlur() {
    abortPending();
    finish(false);
  }

  function listen(on) {
    const method = on ? 'addEventListener' : 'removeEventListener';
    document[method]('pointermove', onPointerMove);
    document[method]('pointerup', onPointerUp);
    document[method]('pointercancel', onPointerUp);
    document[method]('keydown', onDocumentKeyDown, true);
    document[method]('touchmove', onTouchMove, { passive: false });
    document[method]('contextmenu', onContextMenu);
    window[method]('blur', onBlur);
  }

  function abortPending() {
    if (pending) {
      clearTimeout(pending.timer);
      pending = null;
      if (!drag) {
        listen(false);
      }
    }
  }

  function start(x, y) {
    const p = pending;
    clearTimeout(p.timer);
    pending = null;
    const rect = p.item.getBoundingClientRect();

    const mirror = p.item.cloneNode(true);
    for (const el of [mirror, ...mirror.querySelectorAll('*')]) {
      el.removeAttribute('id');
      for (const name of el.getAttributeNames()) {
        if (name.startsWith('data-p4b-sortable') || name === 'tabindex') {
          el.removeAttribute(name);
        }
      }
    }
    mirror.setAttribute('aria-hidden', 'true');
    mirror.inert = true;
    mirror.classList.add(...mirrorClasses);
    mirror.style.boxSizing = 'border-box';
    mirror.style.width = `${rect.width}px`;
    mirror.style.height = `${rect.height}px`;
    mirror.style.pointerEvents = 'none';
    document.body.appendChild(mirror);
    document.body.classList.add(...draggingClasses);
    window.getSelection?.()?.removeAllRanges();

    const current = {
      pointerId: p.pointerId,
      mirror,
      dx: p.x - rect.left,
      dy: p.y - rect.top,
      x,
      y,
      list: container,
      index: p.index,
      accepted: false,
      ended: false,
      onAccepted: null,
      raf: 0,
    };
    drag = current;
    place();
    current.raf = requestAnimationFrame(tick);

    dotnet.invokeMethodAsync('OnDragStart', p.index).then(ok => {
      if (current.ended) {
        if (ok) {
          current.onAccepted?.();
        }
        return;
      }
      if (!ok) {
        finish(false, false);
        return;
      }
      current.accepted = true;
      hitTest();
    }, () => {
      if (drag === current) {
        finish(false, false);
      }
    });
  }

  function place() {
    drag.mirror.style.left = `${drag.x - drag.dx}px`;
    drag.mirror.style.top = `${drag.y - drag.dy}px`;
  }

  // List and position under the pointer; .NET is only notified when they change.
  function hitTest() {
    if (!drag?.accepted) {
      return;
    }
    const list = targetList(document.elementFromPoint(drag.x, drag.y));
    if (!list) {
      return;
    }
    const index = indexIn(list, drag.x, drag.y);
    if (list === drag.list && index === drag.index) {
      return;
    }
    drag.list = list;
    drag.index = index;
    dotnet.invokeMethodAsync('OnDragMove', list.getAttribute('data-p4b-sortable'), index).catch(() => { });
  }

  function targetList(el) {
    const group = container.getAttribute('data-p4b-sortable-group');
    for (let list = el instanceof Element ? el.closest(LIST) : null; list; list = list.parentElement?.closest(LIST) ?? null) {
      if (list === container
        || (group && list.getAttribute('data-p4b-sortable-group') === group && !list.hasAttribute('data-p4b-sortable-disabled'))) {
        return list;
      }
    }
    return null;
  }

  // Position among the list's items, not counting the one being dragged.
  function indexIn(list, x, y) {
    const horizontal = list.hasAttribute('data-p4b-sortable-horizontal');
    const rtl = horizontal && getComputedStyle(list).direction === 'rtl';
    const items = itemsOf(list).filter(i => !i.hasAttribute('data-p4b-sortable-moving'));
    for (let i = 0; i < items.length; i++) {
      const r = items[i].getBoundingClientRect();
      const middle = r.left + r.width / 2;
      if (horizontal
        ? y < r.top || (y <= r.bottom && (rtl ? x > middle : x < middle))
        : y < r.top + r.height / 2) {
        return i;
      }
    }
    return items.length;
  }

  function tick() {
    if (!drag) {
      return;
    }
    if (drag.accepted && autoScroll(drag.x, drag.y)) {
      hitTest();
    }
    drag.raf = requestAnimationFrame(tick);
  }

  // Scrolls the first scrollable container under the pointer, or the page, if the pointer is near the edge.
  function autoScroll(x, y) {
    const delta = (pos, lo, hi) => (pos < lo + EDGE ? -SPEED : pos > hi - EDGE ? SPEED : 0);
    for (let el = document.elementFromPoint(x, y); el && el !== document.body && el !== document.documentElement; el = el.parentElement) {
      const style = getComputedStyle(el);
      const r = el.getBoundingClientRect();
      let moved = false;
      if (/(auto|scroll)/.test(style.overflowY) && el.scrollHeight > el.clientHeight) {
        const before = el.scrollTop;
        el.scrollTop += delta(y, r.top, r.bottom);
        moved = el.scrollTop !== before;
      }
      if (/(auto|scroll)/.test(style.overflowX) && el.scrollWidth > el.clientWidth) {
        const before = el.scrollLeft;
        el.scrollLeft += delta(x, r.left, r.right);
        moved = moved || el.scrollLeft !== before;
      }
      if (moved) {
        return true;
      }
    }
    const dx = delta(x, 0, window.innerWidth);
    const dy = delta(y, 0, window.innerHeight);
    if (dx || dy) {
      const [sx, sy] = [window.scrollX, window.scrollY];
      window.scrollBy(dx, dy);
      return window.scrollX !== sx || window.scrollY !== sy;
    }
    return false;
  }

  // End of the drag: commit if released, not if cancelled. notify = false when .NET has rejected it.
  function finish(commit, notify = true) {
    const d = drag;
    if (!d) {
      return;
    }
    drag = null;
    d.ended = true;
    cancelAnimationFrame(d.raf);
    d.mirror.remove();
    document.body.classList.remove(...draggingClasses);
    listen(false);
    if (commit) {
      // The click that follows releasing must not activate whatever is underneath.
      const stop = ev => {
        ev.preventDefault();
        ev.stopPropagation();
      };
      window.addEventListener('click', stop, { capture: true, once: true });
      setTimeout(() => window.removeEventListener('click', stop, { capture: true }), 0);
    }
    if (!notify) {
      return;
    }
    const send = () => dotnet.invokeMethodAsync('OnDragEnd', commit).catch(() => { });
    if (d.accepted) {
      send();
    } else {
      d.onAccepted = send;
    }
  }

  // Images and links do not start native drag and drop inside the list.
  function onDragStart(e) {
    if (itemOf(e.target)) {
      e.preventDefault();
    }
  }

  // ---------------------------------------------------------------------------------------------------------------
  // Keyboard: only the keys of the focused element (or handle), not those of what it contains.
  // ---------------------------------------------------------------------------------------------------------------

  function onKeyDown(e) {
    if (e.altKey || e.ctrlKey || e.metaKey || !KEYS.has(e.key) || !(e.target instanceof Element) || !e.target.matches(FOCUS)) {
      return;
    }
    const item = itemOf(e.target);
    if (!item || (e.target !== item && e.target.closest(ITEM) !== item)) {
      return;
    }
    const grabbed = item.hasAttribute('data-p4b-sortable-grabbed');
    if (!grabbed && e.key !== ' ' && e.key !== 'Enter') {
      return;
    }
    if (e.key !== 'Tab') {
      e.preventDefault();
    }
    const rtl = getComputedStyle(container).direction === 'rtl';
    dotnet.invokeMethodAsync('OnItemKeyDown', itemsOf(container).indexOf(item), e.key, rtl).catch(() => { });
  }

  container.addEventListener('pointerdown', onPointerDown);
  container.addEventListener('dragstart', onDragStart);
  container.addEventListener('keydown', onKeyDown);
  // Marks that dragging is ready (Blazor does not paint this attribute, so it does not remove it).
  container.setAttribute('data-p4b-sortable-ready', '');

  return {
    focus(index) {
      const item = itemsOf(container)[index];
      if (!item) {
        return;
      }
      const target = item.matches(FOCUS)
        ? item
        : Array.from(item.querySelectorAll(FOCUS)).find(el => el.closest(ITEM) === item);
      target?.focus();
    },
    dispose() {
      abortPending();
      finish(false, false);
      listen(false);
      container.removeEventListener('pointerdown', onPointerDown);
      container.removeEventListener('dragstart', onDragStart);
      container.removeEventListener('keydown', onKeyDown);
      container.removeAttribute('data-p4b-sortable-ready');
    },
  };
}
