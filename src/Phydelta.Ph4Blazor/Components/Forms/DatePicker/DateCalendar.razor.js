// DateCalendar, DatePicker and DateRangePicker (#22): only what the browser requires. The calendar keyboard (arrows,
// Home, End, PageUp, PageDown) is handled by .NET; here those keys are kept from scrolling the page, and in the popup dialog
// Tab and Shift+Tab wrap around (ARIA "date picker dialog" pattern). No styles or nodes.

const DAY = '[data-p4b-day]';
const KEYS = new Set(['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End', 'PageUp', 'PageDown']);
const FOCUSABLE = 'a[href], button:not([disabled]), input:not([disabled]):not([type="hidden"]), select:not([disabled]), ' +
  'textarea:not([disabled]), [tabindex]:not([tabindex="-1"])';

/** Cancels page scrolling with the navigation keys over the days of `element`. */
export function grid(element) {
  const abort = new AbortController();
  element.addEventListener('keydown', e => {
    if (KEYS.has(e.key) && !e.altKey && !e.ctrlKey && !e.metaKey && e.target.closest(DAY)) {
      e.preventDefault();
    }
  }, { signal: abort.signal });
  return { dispose: () => abort.abort() };
}

/** Tab and Shift+Tab wrap around inside `container` (keyboard focus does not leave the dialog). */
export function cycleFocus(container) {
  const abort = new AbortController();
  container.addEventListener('keydown', e => {
    if (e.key !== 'Tab') {
      return;
    }
    const items = [...container.querySelectorAll(FOCUSABLE)].filter(el => el.getClientRects().length > 0);
    if (items.length === 0) {
      return;
    }
    const first = items[0];
    const last = items[items.length - 1];
    if (e.shiftKey && document.activeElement === first) {
      e.preventDefault();
      last.focus();
    } else if (!e.shiftKey && document.activeElement === last) {
      e.preventDefault();
      first.focus();
    }
  }, { signal: abort.signal });
  return { dispose: () => abort.abort() };
}
