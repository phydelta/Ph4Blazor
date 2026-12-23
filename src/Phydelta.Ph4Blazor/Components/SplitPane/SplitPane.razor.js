// SplitPane (#70): dragging of the separators with mouse and touch (pointer events), sizes by CSSOM (style.flexGrow,
// no style attributes: compatible with a strict CSP), a ResizeObserver on the container and saving to localStorage. The
// state (sizes, limits, collapsed panels) and the keyboard are handled by .NET; here we only prevent page scrolling
// with the keys the separator handles.

const SEPARATOR = '[data-p4b-split-separator]';
const PANEL = '[data-p4b-split-panel]';
const KEYS = new Set(['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End', 'Enter']);

/** State saved under the given key, or null. */
export function load(key) {
  try {
    return key ? window.localStorage.getItem(key) : null;
  } catch {
    return null;
  }
}

/**
 * Connects the container of a SplitPane. options: { vertical, storageKey }. Returns an object with measure(),
 * apply(sizes, limits, state) and dispose().
 */
export function create(container, dotnet, options) {
  const vertical = !!options?.vertical;
  const storageKey = options?.storageKey || null;
  let sizes = [];
  let limits = [];
  let drag = null;
  let lastAvailable = -1;
  let timer = 0;

  const children = selector => Array.from(container.children).filter(e => e.matches(selector));

  function measure() {
    const rect = container.getBoundingClientRect();
    let available = vertical ? rect.height : rect.width;
    for (const separator of children(SEPARATOR)) {
      const r = separator.getBoundingClientRect();
      available -= vertical ? r.height : r.width;
    }
    const rtl = getComputedStyle(container).direction === 'rtl';
    return [Math.max(0, available), rtl ? 1 : 0];
  }

  function applySizes() {
    children(PANEL).forEach((panel, i) => {
      if (i < sizes.length) {
        panel.style.flexGrow = String(sizes[i]);
      }
    });
  }

  function separatorOf(target) {
    const separator = target instanceof Element ? target.closest(SEPARATOR) : null;
    return separator && separator.parentElement === container ? separator : null;
  }

  function onKeyDown(e) {
    if (KEYS.has(e.key) && !e.altKey && !e.ctrlKey && !e.metaKey && separatorOf(e.target) === e.target) {
      e.preventDefault();
    }
  }

  function onPointerDown(e) {
    const separator = separatorOf(e.target);
    if (!separator || (e.pointerType === 'mouse' && e.button !== 0)) {
      return;
    }
    const index = Number(separator.dataset.p4bSplitSeparator);
    const lo = limits[2 * index];
    const hi = limits[2 * index + 1];
    if (!Number.isFinite(lo) || !Number.isFinite(hi) || hi <= lo) {
      return;
    }
    const [available, rtl] = measure();
    if (available <= 0) {
      return;
    }
    e.preventDefault();
    try {
      separator.setPointerCapture(e.pointerId);
    } catch {
      // Without capture, dragging keeps working while the pointer is over the container.
    }
    separator.focus({ preventScroll: true });
    drag = {
      index,
      separator,
      pointerId: e.pointerId,
      start: vertical ? e.clientY : e.clientX,
      startSize: sizes[index],
      total: sizes[index] + sizes[index + 1],
      lo,
      hi,
      available,
      sign: !vertical && rtl ? -1 : 1,
      value: sizes[index],
    };
    container.setAttribute('data-p4b-dragging', '');
  }

  function onPointerMove(e) {
    if (!drag || e.pointerId !== drag.pointerId) {
      return;
    }
    const position = vertical ? e.clientY : e.clientX;
    const delta = ((position - drag.start) * drag.sign / drag.available) * 100;
    const value = Math.min(drag.hi, Math.max(drag.lo, drag.startSize + delta));
    drag.value = value;
    sizes[drag.index] = value;
    sizes[drag.index + 1] = drag.total - value;
    applySizes();
    drag.separator.setAttribute('aria-valuenow', String(Math.round(value)));
  }

  function onPointerUp(e) {
    if (!drag || e.pointerId !== drag.pointerId) {
      return;
    }
    const finished = drag;
    drag = null;
    container.removeAttribute('data-p4b-dragging');
    try {
      finished.separator.releasePointerCapture(finished.pointerId);
    } catch {
      // Already released.
    }
    if (finished.value !== finished.startSize) {
      dotnet.invokeMethodAsync('OnSeparatorMoved', finished.index, finished.value).catch(() => { });
    }
  }

  // The minimums and maximums in pixels depend on the container's size: .NET is notified (grouping the changes).
  const observer = typeof ResizeObserver === 'function'
    ? new ResizeObserver(() => {
      clearTimeout(timer);
      timer = setTimeout(() => {
        const [available, rtl] = measure();
        if (Math.abs(available - lastAvailable) >= 1) {
          lastAvailable = available;
          dotnet.invokeMethodAsync('OnResized', available, rtl === 1).catch(() => { });
        }
      }, 50);
    })
    : null;
  observer?.observe(container);

  container.addEventListener('keydown', onKeyDown);
  container.addEventListener('pointerdown', onPointerDown);
  container.addEventListener('pointermove', onPointerMove);
  container.addEventListener('pointerup', onPointerUp);
  container.addEventListener('pointercancel', onPointerUp);

  return {
    measure() {
      const result = measure();
      lastAvailable = result[0];
      return result;
    },
    apply(newSizes, newLimits, state) {
      sizes = Array.from(newSizes || []);
      limits = Array.from(newLimits || []);
      applySizes();
      if (state != null && storageKey) {
        try {
          window.localStorage.setItem(storageKey, state);
        } catch {
          // Storage not available (private mode, quota): nothing is saved.
        }
      }
    },
    dispose() {
      clearTimeout(timer);
      observer?.disconnect();
      container.removeEventListener('keydown', onKeyDown);
      container.removeEventListener('pointerdown', onPointerDown);
      container.removeEventListener('pointermove', onPointerMove);
      container.removeEventListener('pointerup', onPointerUp);
      container.removeEventListener('pointercancel', onPointerUp);
      container.removeAttribute('data-p4b-dragging');
      drag = null;
    },
  };
}
