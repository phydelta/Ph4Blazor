// Support module for the popups of Ph4Blazor (ADR-003, issue #15): only what the browser requires and
// .NET cannot do. It is loaded lazily by Phydelta.Ph4Blazor.Interop.OverlayJsModule (see
// docs/components.md, "JS support module"). It does not create or remove DOM nodes managed by Blazor: it only sets
// position styles on the floating element (and on its arrow), listens to events and, for Tooltip and Popover (#16),
// ARIA attributes on the element that triggers them (annotate).
//
// Each function returns an object with dispose() (an IJSObjectReference in .NET) that removes everything it added.
// Notifications to .NET go to a DotNetObjectReference with these [JSInvokable] methods:
//   OnOverlayDismiss(reason)       reason: 'escape' | 'outside' | 'inside' | 'focusout' | 'breakpoint' (layer, #17)
//   OnOverlayHover(entered)        true when the pointer enters, false when it leaves
//   OnOverlayResize(width, height) size of the border box in px
//   OnCarouselNavigate, OnCarouselInteraction, OnScrollspyActivate: carousel and scrollspy (#18), at the end of the module

import { arrow, autoUpdate, computePosition, flip, offset, shift } from '../vendor/floating-ui/floating-ui.dom.js';

const DISMISS = 'OnOverlayDismiss';
const HOVER = 'OnOverlayHover';
const RESIZE = 'OnOverlayResize';
// As in Bootstrap (clearMenus): a click on a form control inside the floating element does not close it.
const FORM_CONTROL = /^(input|select|option|textarea|form)$/i;
const FOCUSABLE = 'a[href], area[href], button:not([disabled]), input:not([disabled]):not([type="hidden"]), ' +
  'select:not([disabled]), textarea:not([disabled]), iframe, [contenteditable=""], [contenteditable="true"], ' +
  '[tabindex]:not([tabindex="-1"])';

async function notify(dotNetRef, method, ...args) {
  try {
    await dotNetRef.invokeMethodAsync(method, ...args);
  } catch {
    // Circuit disconnected or reference already released: there is nobody to notify.
  }
}

function contains(element, node) {
  return !!element && !!node && (element === node || element.contains(node));
}

function isVisible(element) {
  return !!(element.offsetWidth || element.offsetHeight || element.getClientRects().length);
}

// ---------------------------------------------------------------------------------------------------------
// Positioning with Floating UI (replaces Popper).
// ---------------------------------------------------------------------------------------------------------

// side: 'top' | 'bottom' | 'start' | 'end' (logical: start/end are translated to left/right according to the direction of the
// reference's text). align: 'start' | 'end' | null (centered). If alignProperty names a CSS custom property
// of the floating element (e.g. --bs-position, which dropdown-menu-end and dropdown-menu-lg-end set) and it is
// 'start' or 'end', it takes precedence over align: this is how Bootstrap's responsive alignments work.
function resolvePlacement(reference, floating, options) {
  const rtl = getComputedStyle(reference).direction === 'rtl';
  let side = options.side || 'bottom';
  if (side === 'start') {
    side = rtl ? 'right' : 'left';
  } else if (side === 'end') {
    side = rtl ? 'left' : 'right';
  }

  let align = options.align ?? null;
  if (options.alignProperty) {
    const value = getComputedStyle(floating).getPropertyValue(options.alignProperty).trim();
    if (value === 'start' || value === 'end') {
      align = value;
    }
  }
  // Floating UI already flips start/end of top/bottom in RTL (aligns with the right edge).
  return align ? `${side}-${align}` : side;
}

class Positioner {
  #reference;
  #floating;
  #options;
  #arrow;
  #placementAttribute;
  #cleanup;
  #disposed = false;

  constructor(reference, floating, options, arrowElement) {
    this.#reference = reference;
    this.#floating = floating;
    this.#options = options || {};
    this.#arrow = arrowElement || null;
    // autoUpdate recalculates on scroll, on window resize, and on changes to the reference or the floating element.
    this.#cleanup = autoUpdate(reference, floating, () => this.update());
  }

  /** Recalculates the position; with options, first replaces the options. */
  async update(options) {
    if (options) {
      this.#options = options;
    }
    if (this.#disposed) {
      return;
    }

    const o = this.#options;
    const strategy = o.strategy === 'fixed' ? 'fixed' : 'absolute';
    const padding = o.padding ?? 0;
    const middleware = [];
    if (o.offset) {
      middleware.push(offset(o.offset));
    }
    if (o.flip !== false) {
      middleware.push(flip({ padding }));
    }
    if (o.shift !== false) {
      middleware.push(shift({ padding }));
    }
    // Tooltip and Popover (#16): the arrow is centered on the reference (arrow middleware, always the last one).
    if (this.#arrow) {
      middleware.push(arrow({ element: this.#arrow, padding: o.arrowPadding ?? 0 }));
    }

    const { x, y, placement, middlewareData } = await computePosition(this.#reference, this.#floating, {
      placement: resolvePlacement(this.#reference, this.#floating, o),
      strategy,
      middleware,
    });
    if (this.#disposed) {
      return;
    }

    // inset and margin override the static positioning from CSS ([data-bs-popper] in Bootstrap).
    const style = this.#floating.style;
    style.position = strategy;
    style.inset = `${Math.round(y)}px auto auto ${Math.round(x)}px`;
    style.margin = '0';
    this.#floating.setAttribute('data-p4b-placement', placement);

    // Tooltip and Popover (#16): attribute with the final side that the theme's style sheets read
    // (.bs-tooltip-auto[data-popper-placement^=top]…) and the arrow position, as Popper did.
    if (this.#placementAttribute && this.#placementAttribute !== o.placementAttribute) {
      this.#floating.removeAttribute(this.#placementAttribute);
    }
    this.#placementAttribute = o.placementAttribute || null;
    if (this.#placementAttribute) {
      this.#floating.setAttribute(this.#placementAttribute, placement);
    }
    if (this.#arrow) {
      const data = middlewareData.arrow || {};
      const arrowStyle = this.#arrow.style;
      arrowStyle.position = 'absolute';
      arrowStyle.left = data.x != null ? `${Math.round(data.x)}px` : '';
      arrowStyle.top = data.y != null ? `${Math.round(data.y)}px` : '';
    }
  }

  dispose() {
    if (this.#disposed) {
      return;
    }
    this.#disposed = true;
    this.#cleanup();
    const style = this.#floating.style;
    style.removeProperty('position');
    style.removeProperty('inset');
    style.removeProperty('margin');
    this.#floating.removeAttribute('data-p4b-placement');
    if (this.#placementAttribute) {
      this.#floating.removeAttribute(this.#placementAttribute);
    }
    if (this.#arrow) {
      const arrowStyle = this.#arrow.style;
      arrowStyle.removeProperty('position');
      arrowStyle.removeProperty('left');
      arrowStyle.removeProperty('top');
    }
  }
}

/**
 * Positions `floating` relative to `reference` and keeps it positioned (autoUpdate) until dispose().
 * options: { side, align, alignProperty, offset (px or { mainAxis, crossAxis }), flip, shift, padding, strategy }.
 * Tooltip and Popover (#16), optional: `arrowElement` (the arrow, placed with the arrow middleware;
 * options.arrowPadding keeps it apart from the corners), options.placementAttribute (attribute of the floating element with the side
 * final, e.g. data-popper-placement) and options.awaitFirst (returns a promise that resolves after the first
 * placement, to show the floating element already in place).
 */
export function position(reference, floating, options, arrowElement) {
  const positioner = new Positioner(reference, floating, options, arrowElement);
  const first = positioner.update();
  return options?.awaitFirst ? first.then(() => positioner, () => positioner) : positioner;
}

// ---------------------------------------------------------------------------------------------------------
// Dismissal: Escape, click outside/inside and focus out.
// ---------------------------------------------------------------------------------------------------------

class Dismisser {
  #abort = new AbortController();

  constructor(reference, floating, dotNetRef, options) {
    const o = options || {};
    const since = performance.now();
    const signal = this.#abort.signal;
    // An event prior to creation (the click that opened the floating element, if it still propagates) does not count.
    const fresh = e => e.timeStamp >= since;

    if (o.escape !== false) {
      document.addEventListener('keydown', e => {
        if (e.key !== 'Escape' || e.defaultPrevented || !fresh(e)) {
          return;
        }
        const target = e.target;
        if (contains(reference, target) || contains(floating, target) || target === document.body) {
          // It does not go on up to a modal or offcanvas that contains the floating element.
          e.preventDefault();
          e.stopPropagation();
          notify(dotNetRef, DISMISS, 'escape');
        }
      }, { signal, capture: true });
    }

    if (o.click !== false) {
      document.addEventListener('click', e => {
        if (!fresh(e)) {
          return;
        }
        const path = e.composedPath();
        if (reference && path.includes(reference)) {
          return; // La referencia (el toggle) gestiona sus propios clics.
        }
        if (path.includes(floating)) {
          if (!FORM_CONTROL.test(e.target.tagName)) {
            notify(dotNetRef, DISMISS, 'inside');
          }
          return;
        }
        notify(dotNetRef, DISMISS, 'outside');
      }, { signal });
    }

    if (o.focusOut !== false) {
      document.addEventListener('focusin', e => {
        if (!contains(reference, e.target) && !contains(floating, e.target)) {
          notify(dotNetRef, DISMISS, 'focusout');
        }
      }, { signal });
    }
  }

  dispose() {
    this.#abort.abort();
  }
}

/**
 * Notifies .NET (OnOverlayDismiss) of Escape with focus on the reference or the floating element, of clicks outside
 * both ('outside') or inside the floating element ('inside', except on form controls) and of focus leaving
 * them ('focusout'). Clicks on the reference are not notified. options: { escape, click, focusOut } (true by
 * default). .NET decides whether it closes.
 */
export function dismiss(reference, floating, dotNetRef, options) {
  return new Dismisser(reference, floating, dotNetRef, options);
}

// ---------------------------------------------------------------------------------------------------------
// Keyboard: arrows, Home and End between the items of a menu.
// ---------------------------------------------------------------------------------------------------------

class MenuNavigator {
  #abort = new AbortController();
  #floating;
  #selector;

  constructor(reference, floating, options) {
    const o = options || {};
    this.#floating = floating;
    this.#selector = o.itemSelector || '[role="menuitem"]';
    const handler = e => this.#onKeyDown(e);
    const signal = this.#abort.signal;
    reference?.addEventListener('keydown', handler, { signal });
    floating.addEventListener('keydown', handler, { signal });
    if (o.initialFocus === 'first' || o.initialFocus === 'last') {
      this.focus(o.initialFocus);
    }
  }

  #items() {
    return [...this.#floating.querySelectorAll(this.#selector)].filter(el =>
      !el.disabled && el.getAttribute('aria-disabled') !== 'true' && isVisible(el));
  }

  /** Moves focus to the first ('first') or the last ('last') element. */
  focus(which) {
    const items = this.#items();
    const item = which === 'last' ? items[items.length - 1] : items[0];
    item?.focus();
  }

  #onKeyDown(e) {
    if (e.defaultPrevented || e.altKey || e.ctrlKey || e.metaKey) {
      return;
    }
    if (!['ArrowDown', 'ArrowUp', 'Home', 'End'].includes(e.key)) {
      return;
    }
    // In a text field inside the menu, Home/End and the arrows belong to the field.
    if (/^(input|textarea|select)$/i.test(e.target.tagName)) {
      return;
    }
    const items = this.#items();
    if (items.length === 0) {
      return;
    }
    e.preventDefault();

    const index = items.indexOf(document.activeElement);
    let next;
    if (e.key === 'Home') {
      next = 0;
    } else if (e.key === 'End') {
      next = items.length - 1;
    } else if (index < 0) {
      // From the reference: arrow down goes to the first, arrow up to the last (as Bootstrap).
      next = e.key === 'ArrowDown' ? 0 : items.length - 1;
    } else {
      // Inside the list it does not wrap around (as Bootstrap).
      next = Math.min(Math.max(index + (e.key === 'ArrowDown' ? 1 : -1), 0), items.length - 1);
    }
    items[next].focus();
  }

  dispose() {
    this.#abort.abort();
  }
}

/**
 * Keyboard navigation between the items (options.itemSelector, by default [role="menuitem"]) that are visible and
 * enabled in `floating`: up/down arrows, Home and End, also from `reference`.
 * options.initialFocus: 'first' | 'last' to focus an element right away (opening with the keyboard).
 */
export function navigate(reference, floating, options) {
  return new MenuNavigator(reference, floating, options);
}

// ---------------------------------------------------------------------------------------------------------
// Opening on pointer hover.
// ---------------------------------------------------------------------------------------------------------

class HoverWatcher {
  #abort = new AbortController();

  constructor(element, dotNetRef, options) {
    const o = options || {};
    const media = o.minWidth > 0 ? window.matchMedia(`(min-width: ${o.minWidth}px)`) : null;
    const applies = () => !media || media.matches;
    const signal = this.#abort.signal;
    element.addEventListener('mouseenter', () => {
      if (applies()) {
        notify(dotNetRef, HOVER, true);
      }
    }, { signal });
    element.addEventListener('mouseleave', () => {
      if (applies()) {
        notify(dotNetRef, HOVER, false);
      }
    }, { signal });
  }

  dispose() {
    this.#abort.abort();
  }
}

/** Notifies .NET (OnOverlayHover) when the pointer enters and leaves `element` if the window is at least options.minWidth px wide. */
export function hover(element, dotNetRef, options) {
  return new HoverWatcher(element, dotNetRef, options);
}

// ---------------------------------------------------------------------------------------------------------
// Focus trap and scroll lock (for modals and offcanvas).
// ---------------------------------------------------------------------------------------------------------

const focusTraps = [];

class FocusTrap {
  #abort = new AbortController();
  #previous;
  #restore;

  constructor(container, options) {
    const o = options || {};
    this.#previous = document.activeElement;
    this.#restore = o.restoreFocus !== false;
    const signal = this.#abort.signal;
    const focusables = () => [...container.querySelectorAll(FOCUSABLE)].filter(isVisible);
    // With several traps at once (a modal over another, #17) only the last one acts: otherwise they would take the focus away from each other.
    const active = () => focusTraps[focusTraps.length - 1] === this;
    focusTraps.push(this);

    document.addEventListener('focusin', e => {
      if (active() && !contains(container, e.target)) {
        (focusables()[0] || container).focus();
      }
    }, { signal });
    container.addEventListener('keydown', e => {
      if (e.key !== 'Tab' || !active()) {
        return;
      }
      const items = focusables();
      if (items.length === 0) {
        e.preventDefault();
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
    }, { signal });

    if (o.initialFocus !== false && !contains(container, document.activeElement)) {
      // 'autofocus' (modals and panels, #17): the element with [autofocus] or, if there is none, the container itself, as
      // Bootstrap; true: the first focusable element.
      const first = o.initialFocus === 'autofocus' ? container.querySelector('[autofocus]') : focusables()[0];
      (first || container).focus();
    }
  }

  dispose() {
    this.#abort.abort();
    const index = focusTraps.indexOf(this);
    if (index < 0) {
      return;
    }
    focusTraps.splice(index, 1);
    if (this.#restore && this.#previous && typeof this.#previous.focus === 'function' && this.#previous.isConnected) {
      this.#previous.focus();
    }
  }
}

/**
 * Keeps focus inside `container` (Tab and Shift+Tab wrap around). options: { initialFocus, restoreFocus }
 * (true by default): focus the first element right away and return focus to the previous one in dispose().
 */
export function trapFocus(container, options) {
  return new FocusTrap(container, options);
}

let scrollLocks = 0;
let savedScroll = null;

class ScrollLock {
  #released = false;

  constructor() {
    if (scrollLocks++ === 0) {
      const body = document.body;
      const scrollbar = window.innerWidth - document.documentElement.clientWidth;
      savedScroll = { overflow: body.style.overflow, paddingRight: body.style.paddingRight };
      body.style.overflow = 'hidden';
      if (scrollbar > 0) {
        // Compensates for the scrollbar that disappears so the content does not jump (as Bootstrap).
        const current = parseFloat(getComputedStyle(body).paddingRight) || 0;
        body.style.paddingRight = `${current + scrollbar}px`;
      }
    }
  }

  dispose() {
    if (this.#released) {
      return;
    }
    this.#released = true;
    if (--scrollLocks === 0 && savedScroll) {
      document.body.style.overflow = savedScroll.overflow;
      document.body.style.paddingRight = savedScroll.paddingRight;
      savedScroll = null;
    }
  }
}

/** Locks the page scroll (with a count: it is released when dispose() is called on the last lock). */
export function lockScroll() {
  return new ScrollLock();
}

// ---------------------------------------------------------------------------------------------------------
// ResizeObserver.
// ---------------------------------------------------------------------------------------------------------

class ResizeWatcher {
  #observer;
  #frame = 0;

  constructor(element, dotNetRef) {
    this.#observer = new ResizeObserver(entries => {
      const entry = entries[entries.length - 1];
      cancelAnimationFrame(this.#frame);
      // At most one notification per frame.
      this.#frame = requestAnimationFrame(() => {
        const box = entry.borderBoxSize?.[0];
        const width = box ? box.inlineSize : entry.contentRect.width;
        const height = box ? box.blockSize : entry.contentRect.height;
        notify(dotNetRef, RESIZE, width, height);
      });
    });
    this.#observer.observe(element);
  }

  dispose() {
    cancelAnimationFrame(this.#frame);
    this.#observer.disconnect();
  }
}

/** Notifies .NET (OnOverlayResize) when the size of `element` changes. */
export function observeResize(element, dotNetRef) {
  return new ResizeWatcher(element, dotNetRef);
}

// ---------------------------------------------------------------------------------------------------------
// Tooltip and Popover (#16): ARIA attributes on the element that triggers the floating element.
// ---------------------------------------------------------------------------------------------------------

const TOKEN_LIST = /^aria-(describedby|labelledby|controls|owns)$/;

class Annotator {
  #target;
  #original = new Map();
  #tokens = new Map();

  constructor(container) {
    // The container itself if it is focusable (tabindex) or, if not, its first focusable descendant: it is the element
    // that receives focus and whose name and description screen readers announce.
    const own = container.matches('[tabindex]:not([tabindex="-1"])');
    this.#target = own ? container : (container.querySelector(FOCUSABLE) || container);
  }

  /**
   * Sets the attributes (null removes the value set). aria-describedby and the other id lists are added to the
   * ids the element already had, instead of replacing them.
   */
  set(attributes) {
    for (const [name, value] of Object.entries(attributes || {})) {
      if (TOKEN_LIST.test(name)) {
        this.#setToken(name, value);
      } else {
        this.#setValue(name, value);
      }
    }
  }

  #setToken(name, value) {
    const previous = this.#tokens.get(name);
    const ids = (this.#target.getAttribute(name) || '').split(/\s+/).filter(id => id && id !== previous);
    if (value) {
      ids.push(value);
      this.#tokens.set(name, value);
    } else {
      this.#tokens.delete(name);
    }
    if (ids.length) {
      this.#target.setAttribute(name, ids.join(' '));
    } else {
      this.#target.removeAttribute(name);
    }
  }

  #setValue(name, value) {
    if (!this.#original.has(name)) {
      this.#original.set(name, this.#target.getAttribute(name));
    }
    const restored = value ?? this.#original.get(name);
    if (restored == null) {
      this.#target.removeAttribute(name);
    } else {
      this.#target.setAttribute(name, restored);
    }
  }

  dispose() {
    for (const name of [...this.#tokens.keys()]) {
      this.#setToken(name, null);
    }
    for (const [name, value] of this.#original) {
      if (value == null) {
        this.#target.removeAttribute(name);
      } else {
        this.#target.setAttribute(name, value);
      }
    }
    this.#original.clear();
  }
}

/**
 * Sets attributes (`aria-describedby`, `aria-expanded`…) on the element that triggers a floating element: `container` if it is
 * focusable or its first focusable descendant (the button or link wrapping a Tooltip). set(attributes) changes them
 * and dispose() restores the ones it had. It only touches those attributes: the rest of the DOM still belongs to Blazor.
 */
export function annotate(container, attributes) {
  const annotator = new Annotator(container);
  annotator.set(attributes);
  return annotator;
}

// ---------------------------------------------------------------------------------------------------------
// Modal layers (Modal and Offcanvas, issue #17): Escape only on the top one, click on the backdrop and closing when reaching
// a breakpoint. Transitions: reflow and waiting for the end of the CSS transition.
// ---------------------------------------------------------------------------------------------------------

const layers = [];

class Layer {
  #abort = new AbortController();

  constructor(element, backdrop, dotNetRef, options) {
    const o = options || {};
    const signal = this.#abort.signal;
    const top = () => layers[layers.length - 1] === this;
    layers.push(this);

    // In the bubbling phase: an open dropdown menu inside the layer takes its Escape first (Dismisser
    // captures it and stops it), as in Bootstrap.
    document.addEventListener('keydown', e => {
      if (e.key === 'Escape' && !e.defaultPrevented && top()) {
        e.preventDefault();
        notify(dotNetRef, DISMISS, 'escape');
      }
    }, { signal });

    if (o.backdrop !== false) {
      // As in Bootstrap: the click counts if it starts and ends on the backdrop (not when released there after dragging from the
      // dialog). In a modal the "backdrop" is the .modal itself, which covers the window around the dialog.
      const target = backdrop || element;
      let down = false;
      target.addEventListener('mousedown', e => {
        down = e.target === target;
      }, { signal });
      target.addEventListener('click', e => {
        if (down && e.target === target && top()) {
          notify(dotNetRef, DISMISS, 'outside');
        }
        down = false;
      }, { signal });
    }

    if (o.hideFrom > 0) {
      // Responsive offcanvas (offcanvas-lg, or the Contained variant with a breakpoint): from that width it stops being
      // a panel and closes, as Bootstrap's offcanvas.js does.
      const media = window.matchMedia('(min-width: ' + o.hideFrom + 'px)');
      media.addEventListener('change', e => {
        if (e.matches) {
          notify(dotNetRef, DISMISS, 'breakpoint');
        }
      }, { signal });
    }
  }

  dispose() {
    this.#abort.abort();
    const index = layers.indexOf(this);
    if (index >= 0) {
      layers.splice(index, 1);
    }
  }
}

/**
 * Modal layer (open modal or offcanvas): notifies .NET (OnOverlayDismiss) of Escape ('escape') if it is the layer on
 * top, of clicks on the backdrop ('outside'; on `backdrop`, or on `element` itself if it is null) except with
 * options.backdrop === false, and of the window reaching options.hideFrom px ('breakpoint'). .NET decides whether it
 * closes (or whether it "bounces", with a static backdrop).
 */
export function layer(element, backdrop, dotNetRef, options) {
  return new Layer(element, backdrop, dotNetRef, options);
}

/** Forces the style computation of `element` so that the next class change animates (Bootstrap's reflow()). */
export function reflow(element) {
  if (element) {
    void element.offsetHeight;
  }
}

function transitionDuration(element) {
  const style = getComputedStyle(element);
  // As getTransitionDurationFromElement in Bootstrap: the first value of each list, in milliseconds.
  const seconds = value => parseFloat(value.split(',')[0]) || 0;
  return (seconds(style.transitionDuration) + seconds(style.transitionDelay)) * 1000;
}

/**
 * Resolves when the CSS transition of `element` ends (transitionend on the element itself) or, if it does not arrive, after
 * its duration plus 5 ms (emulateTransitionEnd in Bootstrap). Without a transition (or with prefers-reduced-motion), immediately.
 */
export function waitForTransition(element) {
  if (!element || !element.isConnected) {
    return Promise.resolve();
  }
  const duration = transitionDuration(element);
  if (duration <= 0) {
    return Promise.resolve();
  }
  return new Promise(resolve => {
    let done = false;
    const onEnd = e => {
      if (e.target === element) {
        finish();
      }
    };
    const finish = () => {
      if (!done) {
        done = true;
        element.removeEventListener('transitionend', onEnd);
        resolve();
      }
    };
    element.addEventListener('transitionend', onEnd);
    setTimeout(finish, duration + 5);
  });
}

// ---------------------------------------------------------------------------------------------------------
// Carousel, Scrollspy and Lightbox (issue #18): keyboard, touch gesture and pause of a carousel; visible sections of
// a scrollspy with IntersectionObserver. Like the rest of the module, it does not touch the classes or nodes of Blazor: it only
// listens and notifies .NET, which decides.
//   OnCarouselNavigate(direction)          direction: 'next' | 'prev' (arrows or gesture, already translated for RTL)
//   OnCarouselInteraction(kind, active)    kind: 'hover' | 'focus' | 'reducedMotion'
//   OnScrollspyActivate(id)                id of the section reached, or null if none
// ---------------------------------------------------------------------------------------------------------

const CAROUSEL_NAVIGATE = 'OnCarouselNavigate';
const CAROUSEL_INTERACTION = 'OnCarouselInteraction';
const SCROLLSPY_ACTIVATE = 'OnScrollspyActivate';
// As Bootstrap's carousel.js: the gesture counts from 40 px on.
const SWIPE_THRESHOLD = 40;
const REDUCED_MOTION = '(prefers-reduced-motion: reduce)';

function isRtl(element) {
  return getComputedStyle(element).direction === 'rtl';
}

class Carousel {
  #abort = new AbortController();

  constructor(element, dotNetRef, options) {
    const o = options || {};
    const signal = this.#abort.signal;
    // With right-to-left text, "next" is on the left (as _directionToOrder in Bootstrap).
    const toward = right => (right !== isRtl(element) ? 'next' : 'prev');

    if (o.keyboard) {
      element.addEventListener('keydown', e => {
        if (/^(input|textarea|select)$/i.test(e.target.tagName) || e.target.isContentEditable) {
          return;
        }
        if (e.key === 'ArrowRight' || e.key === 'ArrowLeft') {
          e.preventDefault();
          notify(dotNetRef, CAROUSEL_NAVIGATE, toward(e.key === 'ArrowRight'));
        }
      }, { signal });
    }

    if (o.touch) {
      // Touch and pen only (the mouse uses the controls), as Bootstrap's Swipe with pointer events.
      let startX = null;
      element.addEventListener('pointerdown', e => {
        startX = e.pointerType === 'touch' || e.pointerType === 'pen' ? e.clientX : null;
      }, { signal });
      element.addEventListener('pointerup', e => {
        if (startX === null) {
          return;
        }
        const delta = e.clientX - startX;
        startX = null;
        if (Math.abs(delta) > SWIPE_THRESHOLD) {
          // Dragging to the left shows the one on the right: the next one in LTR.
          notify(dotNetRef, CAROUSEL_NAVIGATE, toward(delta < 0));
        }
      }, { signal });
      element.addEventListener('pointercancel', () => {
        startX = null;
      }, { signal });
      // Images are not dragged: the gesture must not drag them out of the carousel.
      element.addEventListener('dragstart', e => {
        if (e.target instanceof HTMLImageElement) {
          e.preventDefault();
        }
      }, { signal });
    }

    if (o.autoplay) {
      if (o.pauseOnHover) {
        element.addEventListener('mouseenter', () => notify(dotNetRef, CAROUSEL_INTERACTION, 'hover', true), { signal });
        element.addEventListener('mouseleave', () => notify(dotNetRef, CAROUSEL_INTERACTION, 'hover', false), { signal });
      }
      element.addEventListener('focusin', () => notify(dotNetRef, CAROUSEL_INTERACTION, 'focus', true), { signal });
      element.addEventListener('focusout', e => {
        if (!contains(element, e.relatedTarget)) {
          notify(dotNetRef, CAROUSEL_INTERACTION, 'focus', false);
        }
      }, { signal });
      // With reduced motion the carousel does not advance on its own (WCAG 2.2.2 and 2.3.3).
      const media = window.matchMedia(REDUCED_MOTION);
      if (media.matches) {
        notify(dotNetRef, CAROUSEL_INTERACTION, 'reducedMotion', true);
      }
      media.addEventListener('change', e => notify(dotNetRef, CAROUSEL_INTERACTION, 'reducedMotion', e.matches), { signal });
    }
  }

  dispose() {
    this.#abort.abort();
  }
}

/**
 * Behavior of a carousel (replaces the handlers of carousel.js): left/right arrows
 * (options.keyboard), touch gesture (options.touch) and, if it advances on its own (options.autoplay), pointer-over notices
 * (options.pauseOnHover), focus inside and reduced motion to pause it.
 */
export function carousel(element, dotNetRef, options) {
  return new Carousel(element, dotNetRef, options);
}

class ScrollSpy {
  #abort = new AbortController();
  #observer = null;
  #frame = 0;
  #targets = [];
  #visible = new Set();
  #active;

  constructor(element, container, dotNetRef, options) {
    // The container arrives as an id (it may not be an element of the component) or as an element.
    this.container = (typeof container === 'string' ? document.getElementById(container) : container) || null;
    this.dotNetRef = dotNetRef;
    this.options = {};
    const signal = this.#abort.signal;

    // Click on a link to a section: smooth scrolling (smoothScroll in Bootstrap). Respects scroll-margin-top.
    element.addEventListener('click', e => {
      if (!this.options.smooth || e.defaultPrevented || e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) {
        return;
      }
      const link = e.target instanceof Element ? e.target.closest('a[href^="#"]') : null;
      const target = link && this.#targets.find(t => '#' + t.id === decodeURIComponent(link.getAttribute('href')));
      if (target) {
        e.preventDefault();
        const behavior = window.matchMedia(REDUCED_MOTION).matches ? 'auto' : 'smooth';
        target.scrollIntoView({ behavior, block: 'start' });
      }
    }, { signal });

    // The IntersectionObserver notifies when a section enters or leaves; the scroll (in a frame) covers the crossing of the line
    // of activation between two thresholds and reaching the end of the container.
    const scroller = this.container || window;
    scroller.addEventListener('scroll', () => this.#schedule(), { passive: true, signal });
    window.addEventListener('resize', () => this.#schedule(), { passive: true, signal });
    this.update(options);
  }

  update(options) {
    this.options = options || {};
    this.#observer?.disconnect();
    this.#visible.clear();
    const ids = this.options.ids || [];
    this.#targets = ids.map(id => document.getElementById(id)).filter(t => !!t)
      .sort((a, b) => (a.compareDocumentPosition(b) & Node.DOCUMENT_POSITION_FOLLOWING ? -1 : 1));
    const offset = Math.max(0, this.options.offset || 0);
    this.#observer = new IntersectionObserver(entries => {
      for (const entry of entries) {
        if (entry.isIntersecting) {
          this.#visible.add(entry.target);
        } else {
          this.#visible.delete(entry.target);
        }
      }
      this.#refresh();
    }, { root: this.container, rootMargin: `-${offset}px 0px 0px 0px`, threshold: [0, 1] });
    this.#targets.forEach(t => this.#observer.observe(t));
  }

  #schedule() {
    if (!this.#frame) {
      this.#frame = requestAnimationFrame(() => {
        this.#frame = 0;
        this.#refresh();
      });
    }
  }

  // The active section is the last one whose start has passed the activation line (top edge of the container
  // plus options.offset or its scroll-margin-top, whichever is greater); if none has, the first one if it is already visible; at
  // the end of the container, the last visible one (short sections at the end never reach the top).
  #refresh() {
    const top = this.container ? this.container.getBoundingClientRect().top : 0;
    const offset = Math.max(0, this.options.offset || 0);
    let active = null;
    for (const target of this.#targets) {
      const margin = parseFloat(getComputedStyle(target).scrollMarginTop) || 0;
      if (target.getBoundingClientRect().top <= top + Math.max(offset, margin) + 1) {
        active = target;
      }
    }
    if (!active && this.#targets.length && this.#visible.has(this.#targets[0])) {
      active = this.#targets[0];
    }
    const scroller = this.container || document.scrollingElement || document.documentElement;
    const atEnd = scroller.scrollHeight > scroller.clientHeight
      && Math.ceil(scroller.scrollTop + scroller.clientHeight) >= scroller.scrollHeight - 1;
    if (atEnd) {
      const visible = this.#targets.filter(t => this.#visible.has(t));
      if (visible.length) {
        active = visible[visible.length - 1];
      }
    }
    const id = active ? active.id : null;
    if (id !== this.#active) {
      this.#active = id;
      notify(this.dotNetRef, SCROLLSPY_ACTIVATE, id);
    }
  }

  dispose() {
    this.#abort.abort();
    this.#observer?.disconnect();
    if (this.#frame) {
      cancelAnimationFrame(this.#frame);
    }
  }
}

/**
 * Scrollspy (replaces Bootstrap's scrollspy.js): observes with IntersectionObserver the sections of options.ids
 * (in the scrolling `container`, an element or its id, or in the window if it is null) and notifies .NET (OnScrollspyActivate) of
 * the section reached. With options.smooth, clicks on #id links inside `element` scroll smoothly.
 * update(options) changes the sections or the options.
 */
export function scrollSpy(element, container, dotNetRef, options) {
  return new ScrollSpy(element, container, dotNetRef, options);
}
