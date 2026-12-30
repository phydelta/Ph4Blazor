// LinkPreview (#107): preview of the links in a container (generated HTML: markdown in Prose…). Event delegation of
// events on the container: pointerenter/pointerleave (in the capture phase, because they do not bubble) and focusin/focusout
// on the elements that match the selector. Delays, the active state, Escape and aria-describedby are handled here;
// .NET requests and paints the content (a DotNetObjectReference with OnLinkPreviewRequested and OnLinkPreviewClosed). The
// panel is placed with the popups module (js/overlay.js, Floating UI) through CSSOM: compatible with a strict CSP.
// Optional (#27): opening with a tap (tapSelector) and a panel with controls (interactive: non-modal dialog).

import { position } from '../../js/overlay.js';

const REQUESTED = 'OnLinkPreviewRequested';
const CLOSED = 'OnLinkPreviewClosed';
const TABBABLE = 'a[href], area[href], button, input:not([type="hidden"]), select, textarea, summary, iframe, ' +
  '[contenteditable=""], [contenteditable="true"], [tabindex]';

function normalize(options) {
  const o = options || {};
  return {
    selector: o.selector || 'a[data-p4b-preview]',
    attribute: o.attribute || 'data-p4b-preview',
    openDelay: Math.max(0, Number(o.openDelay) || 0),
    closeDelay: Math.max(0, Number(o.closeDelay) || 0),
    disabled: !!o.disabled,
    tapSelector: o.tapSelector || null,
    interactive: !!o.interactive,
    position: o.position || { side: 'bottom', strategy: 'fixed', awaitFirst: true },
  };
}

function hovered(element) {
  try {
    return !!element && element.matches(':hover');
  } catch {
    return false;
  }
}

function focusedWithin(element) {
  const active = document.activeElement;
  return !!element && !!active && (element === active || element.contains(active));
}

function tabbables(panel) {
  return [...panel.querySelectorAll(TABBABLE)]
    .filter(e => e.tabIndex >= 0 && !e.matches(':disabled') && e.getClientRects().length > 0);
}

/**
 * Connects the container of a LinkPreview. options: { selector, attribute, openDelay, closeDelay, disabled, tapSelector,
 * interactive, position } (position: options for position() from overlay.js). Returns an object with show(seq, panel),
 * hide(seq, nothingToShow), update(options) and dispose().
 */
export function create(container, dotnet, options) {
  let o = normalize(options);
  let seq = 0;
  let anchor = null; // active link: requested from .NET or already shown
  let shown = null; // { panel, anchor, positioner, restore, focused }
  let pending = null; // link waiting for the opening delay
  let dismissed = null; // link closed with Escape: it does not reopen until the pointer leaves it
  let openTimer = 0;
  let closeTimer = 0;
  let disposed = false;
  let touch = null; // last pointerdown on the container: { type, link, open }
  let tapped = false; // the active link was opened with a tap: it stays open until something closes it
  let following = false; // the click comes from follow()

  const call = (method, ...args) => dotnet.invokeMethodAsync(method, ...args).catch(() => { });

  function linkOf(target) {
    if (!(target instanceof Element)) {
      return null;
    }
    let link = null;
    try {
      link = target.closest(o.selector);
    } catch {
      return null; // invalid selector
    }
    return link && container.contains(link) ? link : null;
  }

  function valueOf(link) {
    return (link.getAttribute(o.attribute) || link.getAttribute('href') || '').trim();
  }

  function engaged() {
    if (!anchor) {
      return false;
    }
    const panel = shown?.panel;
    return tapped || hovered(anchor) || focusedWithin(anchor) || hovered(panel) || focusedWithin(panel);
  }

  function cancelOpen() {
    clearTimeout(openTimer);
    openTimer = 0;
    pending = null;
  }

  function cancelClose() {
    clearTimeout(closeTimer);
    closeTimer = 0;
  }

  function scheduleOpen(link) {
    cancelClose();
    if (o.disabled || disposed || link === dismissed || link === anchor || link === pending) {
      return;
    }
    cancelOpen();
    pending = link;
    // With a preview already open, moving to another link switches it without waiting.
    openTimer = setTimeout(() => {
      openTimer = 0;
      pending = null;
      activate(link);
    }, shown ? 0 : o.openDelay);
  }

  function scheduleClose() {
    cancelClose();
    if (!anchor) {
      return;
    }
    closeTimer = setTimeout(() => {
      closeTimer = 0;
      if (!engaged()) {
        deactivate(true);
      }
    }, o.closeDelay);
  }

  function activate(link, tap = false) {
    deactivate(true);
    const value = valueOf(link);
    if (!value || disposed || o.disabled) {
      return;
    }
    anchor = link;
    tapped = tap;
    seq += 1;
    call(REQUESTED, value, seq);
  }

  // aria-* attributes of the link while its panel is open. Returns the function that undoes them.
  function annotate(link, id) {
    if (!id) {
      return () => { };
    }
    if (o.interactive) {
      const attributes = { 'aria-haspopup': 'dialog', 'aria-expanded': 'true', 'aria-controls': id };
      const previous = Object.keys(attributes).map(name => [name, link.getAttribute(name)]);
      Object.entries(attributes).forEach(([name, value]) => link.setAttribute(name, value));
      return () => previous.forEach(([name, value]) =>
        value === null ? link.removeAttribute(name) : link.setAttribute(name, value));
    }
    const tokens = () => (link.getAttribute('aria-describedby') || '').split(/\s+/).filter(t => t && t !== id);
    link.setAttribute('aria-describedby', [...tokens(), id].join(' '));
    return () => {
      const rest = tokens();
      if (rest.length) {
        link.setAttribute('aria-describedby', rest.join(' '));
      } else {
        link.removeAttribute('aria-describedby');
      }
    };
  }

  // Removes the position, the panel listeners and the link's aria-* attributes (does not touch Blazor's DOM).
  function release() {
    if (!shown) {
      return;
    }
    const { panel, positioner, restore } = shown;
    shown = null;
    positioner?.dispose();
    panel.removeEventListener('pointerenter', cancelClose);
    panel.removeEventListener('pointerleave', scheduleClose);
    panel.removeEventListener('focusin', onPanelFocusIn);
    panel.removeEventListener('focusout', onPanelFocusOut);
    panel.removeEventListener('keydown', onPanelKeyDown);
    restore();
  }

  // Whether closing the interactive panel leaves the focus nowhere: it is inside, or .NET has already removed the panel with it.
  function losesFocus() {
    if (!shown || !o.interactive) {
      return false;
    }
    const active = document.activeElement;
    return focusedWithin(shown.panel)
      || (shown.focused && !shown.panel.isConnected && (!active || active === document.body));
  }

  function deactivate(notify, returnFocus = true) {
    cancelClose();
    if (!anchor) {
      return;
    }
    const closed = seq;
    if (returnFocus && losesFocus()) {
      anchor.focus(); // still the active link: its focusin does not request the preview again
      cancelClose();
    }
    release();
    anchor = null;
    tapped = false;
    if (notify) {
      call(CLOSED, closed);
    }
  }

  // Whether the focus goes to another element. A focusable ancestor (a modal, <main tabindex="-1">) does not count: it
  // receives the focus when tapping any text inside it, also that of the panel.
  function movesAway(target) {
    return !!target && !target.contains(container);
  }

  function onPanelFocusIn() {
    if (shown) {
      shown.focused = true;
    }
  }

  function onPanelFocusOut(e) {
    if (!shown || !shown.panel.contains(e.relatedTarget)) {
      if (shown && e.relatedTarget) {
        shown.focused = false;
        tapped = tapped && (e.relatedTarget === anchor || !movesAway(e.relatedTarget));
      }
      scheduleClose();
    }
  }

  // Keyboard inside the interactive panel. On the panel, not on the document: a menu open inside it takes its Escape first
  // (js/overlay.js captures it) and a modal that contains the link does not receive this one.
  function onPanelKeyDown(e) {
    if (!shown || !o.interactive || e.defaultPrevented) {
      return;
    }
    if (e.key === 'Escape') {
      e.preventDefault();
      e.stopPropagation();
      dismissed = anchor;
      cancelOpen();
      deactivate(true);
      return;
    }
    if (e.key !== 'Tab' || e.ctrlKey || e.altKey || e.metaKey) {
      return;
    }
    const { panel } = shown;
    const items = tabbables(panel);
    const active = document.activeElement;
    if (e.shiftKey && (active === panel || active === items[0])) {
      e.preventDefault();
      anchor.focus();
    } else if (!e.shiftKey && (items.length === 0 || active === items[items.length - 1])) {
      // The browser goes on from the link. The panel may be what follows it in the DOM: it is skipped, or Tab would never leave.
      anchor.focus();
      panel.inert = true;
      setTimeout(() => {
        panel.inert = false;
      });
    }
  }

  // ----- Opening with a tap (tapSelector) -----

  function opensOnTap(link) {
    try {
      return !!o.tapSelector && link.matches(o.tapSelector);
    } catch {
      return false; // invalid selector
    }
  }

  function onPointerDown(e) {
    const link = linkOf(e.target);
    // Requested with an earlier tap (even if its content has not arrived) or already visible: this tap follows the link.
    touch = { type: e.pointerType, link, open: !!link && link === anchor && (tapped || !!shown?.positioner) };
  }

  function onClick(e) {
    const start = touch;
    touch = null;
    if (following || disposed || o.disabled || e.defaultPrevented || e.ctrlKey || e.shiftKey || e.altKey || e.metaKey) {
      return;
    }
    // Not every browser sends pointerType in click; the keyboard one has detail 0.
    const type = e.pointerType || (e.detail > 0 ? start?.type : null);
    const link = linkOf(e.target);
    if (type !== 'touch' || !link || !opensOnTap(link) || !valueOf(link)) {
      return;
    }
    cancelOpen();
    if (start?.open && start.link === link) {
      deactivate(true, false); // second tap: it follows the link
      return;
    }
    e.preventDefault();
    dismissed = null;
    if (link === anchor) {
      tapped = true; // the focus of this tap had already requested it
      cancelClose();
    } else {
      activate(link, true);
    }
  }

  // pointerup and not pointerdown: scrolling with a finger (pointercancel) does not close it.
  function onDocumentPointerUp(e) {
    if (tapped && anchor && !anchor.contains(e.target) && !shown?.panel.contains(e.target)) {
      deactivate(true, false);
    }
  }

  function follow(link) {
    if (link.isConnected) {
      following = true;
      link.click();
      following = false;
    }
  }

  function onPointerEnter(e) {
    if (e.pointerType === 'touch') {
      return; // on touch the tap follows the link; the preview opens with focus
    }
    if (shown && o.interactive && focusedWithin(shown.panel)) {
      return; // someone is using the controls of the panel: passing over another link does not replace it
    }
    const link = e.target instanceof Element && linkOf(e.target) === e.target ? e.target : null;
    if (link) {
      scheduleOpen(link);
    }
  }

  function onPointerLeave(e) {
    const link = e.target instanceof Element && linkOf(e.target) === e.target ? e.target : null;
    if (!link) {
      return;
    }
    if (link === dismissed && !focusedWithin(link)) {
      dismissed = null;
    }
    if (link === pending && !focusedWithin(link)) {
      cancelOpen();
    }
    if (link === anchor) {
      scheduleClose();
    }
  }

  function onFocusIn(e) {
    const link = linkOf(e.target);
    if (link) {
      scheduleOpen(link);
    }
  }

  function onFocusOut(e) {
    const link = linkOf(e.target);
    if (!link || link.contains(e.relatedTarget)) {
      return;
    }
    if (link === dismissed && !hovered(link)) {
      dismissed = null;
    }
    if (link === pending && !hovered(link)) {
      cancelOpen();
    }
    if (link === anchor && !(shown && shown.panel.contains(e.relatedTarget))) {
      tapped = tapped && !movesAway(e.relatedTarget);
      scheduleClose();
    }
  }

  function onKeyDown(e) {
    // Interactive panel: Tab goes from the link to its first control (e.target: onPanelKeyDown may have just focused the link).
    if (e.key === 'Tab' && !e.shiftKey && !e.ctrlKey && !e.altKey && !e.metaKey && !e.defaultPrevented
      && o.interactive && shown?.positioner && anchor.contains(e.target)) {
      const first = tabbables(shown.panel)[0];
      if (first) {
        e.preventDefault();
        first.focus();
      }
      return;
    }
    if (e.key === 'Escape' && (anchor || pending)) {
      dismissed = anchor || pending;
      cancelOpen();
      deactivate(true);
    }
  }

  container.addEventListener('pointerenter', onPointerEnter, true);
  container.addEventListener('pointerleave', onPointerLeave, true);
  container.addEventListener('focusin', onFocusIn);
  container.addEventListener('focusout', onFocusOut);
  container.addEventListener('pointerdown', onPointerDown, true);
  container.addEventListener('click', onClick);
  document.addEventListener('pointerup', onDocumentPointerUp, true);
  document.addEventListener('keydown', onKeyDown);

  return {
    /** .NET has painted the panel for request seq: it is placed next to the link. Returns whether it is still current. */
    async show(s, panel) {
      if (disposed || s !== seq || !anchor || !panel) {
        return false;
      }
      if (shown && shown.panel === panel) {
        return true;
      }
      release();
      const entry = { panel, anchor, positioner: null, restore: annotate(anchor, panel.id), focused: false };
      shown = entry;
      panel.addEventListener('pointerenter', cancelClose);
      panel.addEventListener('pointerleave', scheduleClose);
      panel.addEventListener('focusin', onPanelFocusIn);
      panel.addEventListener('focusout', onPanelFocusOut);
      panel.addEventListener('keydown', onPanelKeyDown);

      const positioner = await position(anchor, panel, { ...o.position, awaitFirst: true });
      if (shown !== entry) {
        positioner.dispose();
        return false;
      }
      entry.positioner = positioner;
      if (tapped && o.interactive) {
        panel.focus({ preventScroll: true }); // screen readers announce the dialog that the tap opens
      }
      // The pointer may already have left while the content was arriving.
      if (!engaged()) {
        scheduleClose();
      }
      return true;
    },
    /** .NET closes request seq, or (nothingToShow) it had no content: a tapped link is then followed. */
    hide(s, nothingToShow) {
      if (s === seq) {
        const link = nothingToShow && tapped ? anchor : null;
        deactivate(false);
        if (link) {
          follow(link);
        }
      }
    },
    update(options) {
      o = normalize(options);
      if (o.disabled) {
        cancelOpen();
        deactivate(true);
      } else if (shown?.positioner) {
        shown.positioner.update({ ...o.position, awaitFirst: false });
      }
    },
    dispose() {
      disposed = true;
      cancelOpen();
      deactivate(false, false);
      container.removeEventListener('pointerenter', onPointerEnter, true);
      container.removeEventListener('pointerleave', onPointerLeave, true);
      container.removeEventListener('focusin', onFocusIn);
      container.removeEventListener('focusout', onFocusOut);
      container.removeEventListener('pointerdown', onPointerDown, true);
      container.removeEventListener('click', onClick);
      document.removeEventListener('pointerup', onDocumentPointerUp, true);
      document.removeEventListener('keydown', onKeyDown);
    },
  };
}
