// LinkPreview (#107): preview of the links in a container (generated HTML: markdown in Prose…). Event delegation of
// events on the container: pointerenter/pointerleave (in the capture phase, because they do not bubble) and focusin/focusout
// on the elements that match the selector. Delays, the active state, Escape and aria-describedby are handled here;
// .NET requests and paints the content (a DotNetObjectReference with OnLinkPreviewRequested and OnLinkPreviewClosed). The
// panel is placed with the popups module (js/overlay.js, Floating UI) through CSSOM: compatible with a strict CSP.

import { position } from '../../js/overlay.js';

const REQUESTED = 'OnLinkPreviewRequested';
const CLOSED = 'OnLinkPreviewClosed';

function normalize(options) {
  const o = options || {};
  return {
    selector: o.selector || 'a[data-p4b-preview]',
    attribute: o.attribute || 'data-p4b-preview',
    openDelay: Math.max(0, Number(o.openDelay) || 0),
    closeDelay: Math.max(0, Number(o.closeDelay) || 0),
    disabled: !!o.disabled,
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

/**
 * Connects the container of a LinkPreview. options: { selector, attribute, openDelay, closeDelay, disabled, position }
 * (position: options for position() from overlay.js). Returns an object with show(seq, panel), hide(seq),
 * update(options) and dispose().
 */
export function create(container, dotnet, options) {
  let o = normalize(options);
  let seq = 0;
  let anchor = null; // active link: requested from .NET or already shown
  let shown = null; // { panel, anchor, positioner, token }
  let pending = null; // link waiting for the opening delay
  let dismissed = null; // link closed with Escape: it does not reopen until the pointer leaves it
  let openTimer = 0;
  let closeTimer = 0;
  let disposed = false;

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
    return hovered(anchor) || focusedWithin(anchor) || hovered(panel) || focusedWithin(panel);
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

  function activate(link) {
    deactivate(true);
    const value = valueOf(link);
    if (!value || disposed || o.disabled) {
      return;
    }
    anchor = link;
    seq += 1;
    call(REQUESTED, value, seq);
  }

  // Removes the position, the panel listeners and the link's aria-describedby (does not touch Blazor's DOM).
  function release() {
    if (!shown) {
      return;
    }
    const { panel, anchor: link, positioner, token } = shown;
    shown = null;
    positioner?.dispose();
    panel.removeEventListener('pointerenter', cancelClose);
    panel.removeEventListener('pointerleave', scheduleClose);
    panel.removeEventListener('focusout', onPanelFocusOut);
    if (token) {
      const rest = (link.getAttribute('aria-describedby') || '').split(/\s+/).filter(t => t && t !== token);
      if (rest.length) {
        link.setAttribute('aria-describedby', rest.join(' '));
      } else {
        link.removeAttribute('aria-describedby');
      }
    }
  }

  function deactivate(notify) {
    cancelClose();
    if (!anchor) {
      return;
    }
    const closed = seq;
    release();
    anchor = null;
    if (notify) {
      call(CLOSED, closed);
    }
  }

  function onPanelFocusOut(e) {
    if (!shown || !shown.panel.contains(e.relatedTarget)) {
      scheduleClose();
    }
  }

  function onPointerEnter(e) {
    if (e.pointerType === 'touch') {
      return; // on touch the tap follows the link; the preview opens with focus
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
      scheduleClose();
    }
  }

  function onKeyDown(e) {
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
      const token = panel.id || null;
      const entry = { panel, anchor, positioner: null, token };
      shown = entry;
      if (token) {
        const tokens = (anchor.getAttribute('aria-describedby') || '').split(/\s+/).filter(Boolean);
        if (!tokens.includes(token)) {
          tokens.push(token);
        }
        anchor.setAttribute('aria-describedby', tokens.join(' '));
      }
      panel.addEventListener('pointerenter', cancelClose);
      panel.addEventListener('pointerleave', scheduleClose);
      panel.addEventListener('focusout', onPanelFocusOut);

      const positioner = await position(anchor, panel, { ...o.position, awaitFirst: true });
      if (shown !== entry) {
        positioner.dispose();
        return false;
      }
      entry.positioner = positioner;
      // The pointer may already have left while the content was arriving.
      if (!engaged()) {
        scheduleClose();
      }
      return true;
    },
    /** .NET shows nothing for request seq (null content, disabled…). */
    hide(s) {
      if (s === seq) {
        deactivate(false);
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
      deactivate(false);
      container.removeEventListener('pointerenter', onPointerEnter, true);
      container.removeEventListener('pointerleave', onPointerLeave, true);
      container.removeEventListener('focusin', onFocusIn);
      container.removeEventListener('focusout', onFocusOut);
      document.removeEventListener('keydown', onKeyDown);
    },
  };
}
