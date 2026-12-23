// ZoomPanViewer (#108): zoom and panning of the viewer's content. The transform is applied by CSSOM
// (style.transform, no style attributes: compatible with a strict CSP). The scale and position live here, as do the wheel
// with Ctrl, dragging and pinch (pointer events), double click, the ResizeObservers and the browser's full screen. The
// keyboard and buttons are handled by .NET, which calls zoom/fit/actualSize/pan; here we only prevent page scrolling
// with those keys. Changes that originate here (wheel, gesture, refit) are reported to .NET
// grouped (OnScaleChanged).

const KEYS = new Set(['+', '=', '-', '_', '0', '1', 'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown']);
const ANIMATE = 'data-p4b-animate';
const DRAGGING = 'data-p4b-dragging';
const HEIGHT = '--p4b-zoom-pan-height';
const DRAG_THRESHOLD = 3;
const WHEEL_SPEED = 0.002;

function number(value, fallback) {
  const n = Number(value);
  return Number.isFinite(n) && n > 0 ? n : fallback;
}

function editable(target) {
  return target instanceof HTMLElement
    && (target.isContentEditable || /^(INPUT|TEXTAREA|SELECT)$/.test(target.tagName));
}

/**
 * Connects a viewer. options: { minScale, maxScale, height }. Returns an object with zoom(factor), fit(), actualSize(),
 * pan(dx, dy), fullscreen(on), update(options) and dispose(); zoom, fit, actualSize and update return the scale.
 */
export function create(root, viewport, content, dotnet, options) {
  let min = 0.1;
  let max = 8;
  let scale = 1;
  let x = 0;
  let y = 0;
  // 'fit' as long as it is not moved or zoomed by hand: it is readjusted when the viewer or the content changes size.
  let mode = 'free';
  let initialized = false;
  let fullscreen = false;
  let native = false;
  let reported = 1;
  let reportTimer = 0;
  let animateTimer = 0;
  const pointers = new Map();
  let gesture = null;

  function setOptions(o) {
    min = number(o?.minScale, 0.1);
    max = Math.max(min, number(o?.maxScale, 8));
    if (o?.height) {
      root.style.setProperty(HEIGHT, String(o.height));
    } else {
      root.style.removeProperty(HEIGHT);
    }
  }

  // An SVG with a viewBox and no width of its own (or in %, like Mermaid's) has no natural size: it gets the viewBox's.
  function prepare() {
    const svg = content.firstElementChild;
    if (!(svg instanceof SVGSVGElement) || svg !== content.lastElementChild) {
      return;
    }
    const width = (svg.getAttribute('width') || '').trim();
    const box = svg.viewBox?.baseVal;
    if (box && box.width > 0 && box.height > 0 && (!width || width.endsWith('%'))) {
      svg.style.width = `${box.width}px`;
      svg.style.height = `${box.height}px`;
    }
  }

  const clampScale = value => Math.min(max, Math.max(min, value));

  // If the content fits, it is centered; otherwise, without leaving gaps at the edges.
  function clamp() {
    const vw = viewport.clientWidth;
    const vh = viewport.clientHeight;
    const w = content.offsetWidth * scale;
    const h = content.offsetHeight * scale;
    x = w <= vw ? (vw - w) / 2 : Math.min(0, Math.max(vw - w, x));
    y = h <= vh ? (vh - h) / 2 : Math.min(0, Math.max(vh - h, y));
  }

  function apply(animate) {
    clearTimeout(animateTimer);
    if (animate) {
      content.setAttribute(ANIMATE, '');
      animateTimer = setTimeout(() => content.removeAttribute(ANIMATE), 300);
    } else {
      content.removeAttribute(ANIMATE);
    }
    // x and y are the corner of the content in the viewer; in RTL the content starts from the right (offsetLeft).
    content.style.transform = `translate(${x - content.offsetLeft}px, ${y - content.offsetTop}px) scale(${scale})`;
  }

  function report() {
    clearTimeout(reportTimer);
    reportTimer = setTimeout(() => {
      if (Math.abs(scale - reported) > 1e-6) {
        reported = scale;
        dotnet.invokeMethodAsync('OnScaleChanged', scale).catch(() => { });
      }
    }, 120);
  }

  // Changes the scale keeping the point (px, py) of the viewer fixed.
  function zoomAt(factor, px, py, animate) {
    const next = clampScale(scale * factor);
    mode = 'free';
    if (Math.abs(next - scale) > 1e-9) {
      x = px - (px - x) * (next / scale);
      y = py - (py - y) * (next / scale);
      scale = next;
    }
    clamp();
    apply(animate);
    return scale;
  }

  function fit(animate) {
    mode = 'fit';
    const cw = content.offsetWidth;
    const ch = content.offsetHeight;
    const vw = viewport.clientWidth;
    const vh = viewport.clientHeight;
    if (cw > 0 && ch > 0 && vw > 0 && vh > 0) {
      scale = clampScale(Math.min(vw / cw, vh / ch));
    }
    clamp();
    apply(animate);
    return scale;
  }

  function actualSize(animate) {
    if (!initialized) {
      // Initial view: from the top corner.
      mode = 'free';
      scale = clampScale(1);
      x = 0;
      y = 0;
      clamp();
      apply(false);
      return scale;
    }
    return zoomAt(1 / scale, viewport.clientWidth / 2, viewport.clientHeight / 2, animate);
  }

  function point(clientX, clientY) {
    const rect = viewport.getBoundingClientRect();
    return [clientX - rect.left - viewport.clientLeft, clientY - rect.top - viewport.clientTop];
  }

  function onWheel(e) {
    // Without Ctrl (or Cmd) the wheel scrolls the page; in full screen there is no page to scroll.
    if (!(e.ctrlKey || e.metaKey || fullscreen)) {
      return;
    }
    e.preventDefault();
    const unit = e.deltaMode === 1 ? 16 : e.deltaMode === 2 ? viewport.clientHeight : 1;
    const [px, py] = point(e.clientX, e.clientY);
    zoomAt(Math.exp(-e.deltaY * unit * WHEEL_SPEED), px, py, false);
    report();
  }

  function onPointerDown(e) {
    if (e.pointerType === 'mouse' && e.button !== 0) {
      return;
    }
    if (e.pointerType === 'mouse') {
      // No text selection or native image dragging; the viewer keeps the focus (for the keyboard).
      e.preventDefault();
      viewport.focus({ preventScroll: true });
    }
    pointers.set(e.pointerId, { x: e.clientX, y: e.clientY });
    if (pointers.size === 1) {
      gesture = { kind: 'pan', id: e.pointerId, startX: e.clientX, startY: e.clientY, x0: x, y0: y, moved: false };
    } else if (pointers.size === 2) {
      const [a, b] = Array.from(pointers.values());
      gesture = { kind: 'pinch', distance: Math.hypot(a.x - b.x, a.y - b.y), scale0: scale };
      viewport.setAttribute(DRAGGING, '');
    }
  }

  function onPointerMove(e) {
    if (!pointers.has(e.pointerId) || !gesture) {
      return;
    }
    pointers.set(e.pointerId, { x: e.clientX, y: e.clientY });
    if (gesture.kind === 'pan' && e.pointerId === gesture.id) {
      const dx = e.clientX - gesture.startX;
      const dy = e.clientY - gesture.startY;
      if (!gesture.moved) {
        // A click (a link inside the SVG) is not a drag.
        if (Math.hypot(dx, dy) < DRAG_THRESHOLD) {
          return;
        }
        gesture.moved = true;
        try {
          viewport.setPointerCapture(e.pointerId);
        } catch {
          // Without capture, the drag continues while the pointer is over the viewer.
        }
        viewport.setAttribute(DRAGGING, '');
      }
      mode = 'free';
      x = gesture.x0 + dx;
      y = gesture.y0 + dy;
      clamp();
      apply(false);
    } else if (gesture.kind === 'pinch' && pointers.size >= 2 && gesture.distance > 0) {
      const [a, b] = Array.from(pointers.values());
      const [px, py] = point((a.x + b.x) / 2, (a.y + b.y) / 2);
      const target = gesture.scale0 * Math.hypot(a.x - b.x, a.y - b.y) / gesture.distance;
      zoomAt(target / scale, px, py, false);
      report();
    }
  }

  function onPointerUp(e) {
    if (!pointers.delete(e.pointerId)) {
      return;
    }
    try {
      viewport.releasePointerCapture(e.pointerId);
    } catch {
      // Already released.
    }
    if (pointers.size === 1) {
      // From the pinch, it switches to dragging with the remaining finger.
      const [[id, p]] = Array.from(pointers.entries());
      gesture = { kind: 'pan', id, startX: p.x, startY: p.y, x0: x, y0: y, moved: true };
    } else if (pointers.size === 0) {
      gesture = null;
      viewport.removeAttribute(DRAGGING);
    }
  }

  function onDoubleClick(e) {
    const [px, py] = point(e.clientX, e.clientY);
    zoomAt(e.shiftKey ? 0.5 : 2, px, py, true);
    report();
  }

  function onDragStart(e) {
    e.preventDefault();
  }

  function onKeyDown(e) {
    if (!e.altKey && !e.ctrlKey && !e.metaKey && KEYS.has(e.key) && !editable(e.target)) {
      e.preventDefault();
    }
  }

  function onFullscreenChange() {
    const active = document.fullscreenElement === root;
    if (active) {
      native = true;
    } else if (native) {
      native = false;
      if (fullscreen) {
        // Exited with Escape (or from the browser): .NET removes the layer.
        fullscreen = false;
        dotnet.invokeMethodAsync('OnFullscreenExited').catch(() => { });
      }
    }
  }

  // Size changes of the viewer (window, full screen) or of the content (image loaded, another SVG).
  const resizeObserver = typeof ResizeObserver === 'function'
    ? new ResizeObserver(() => {
      if (mode === 'fit') {
        fit(false);
        report();
      } else {
        clamp();
        apply(false);
      }
    })
    : null;
  const mutationObserver = typeof MutationObserver === 'function' ? new MutationObserver(prepare) : null;

  setOptions(options);
  prepare();
  resizeObserver?.observe(viewport);
  resizeObserver?.observe(content);
  mutationObserver?.observe(content, { childList: true });
  root.addEventListener('keydown', onKeyDown);
  viewport.addEventListener('wheel', onWheel, { passive: false });
  viewport.addEventListener('pointerdown', onPointerDown);
  viewport.addEventListener('pointermove', onPointerMove);
  viewport.addEventListener('pointerup', onPointerUp);
  viewport.addEventListener('pointercancel', onPointerUp);
  viewport.addEventListener('dblclick', onDoubleClick);
  content.addEventListener('dragstart', onDragStart);
  document.addEventListener('fullscreenchange', onFullscreenChange);

  // What .NET asks for: it is animated (except with prefers-reduced-motion, in the CSS) and returns the scale.
  const command = run => {
    const result = run();
    initialized = true;
    reported = result;
    return result;
  };

  return {
    zoom(factor) {
      return command(() => zoomAt(number(factor, 1), viewport.clientWidth / 2, viewport.clientHeight / 2, true));
    },
    fit() {
      return command(() => fit(initialized));
    },
    actualSize() {
      return command(() => actualSize(true));
    },
    pan(dx, dy) {
      mode = 'free';
      x += Number(dx) || 0;
      y += Number(dy) || 0;
      clamp();
      apply(true);
    },
    fullscreen(on) {
      fullscreen = !!on;
      if (fullscreen) {
        if (document.fullscreenEnabled && typeof root.requestFullscreen === 'function' && !document.fullscreenElement) {
          // If the browser does not grant it, the CSS fixed layer remains.
          root.requestFullscreen().catch(() => { });
        }
        viewport.focus({ preventScroll: true });
      } else if (document.fullscreenElement === root) {
        native = false;
        document.exitFullscreen().catch(() => { });
      }
    },
    update(newOptions) {
      setOptions(newOptions);
      return command(() => {
        if (mode === 'fit') {
          return fit(false);
        }
        scale = clampScale(scale);
        clamp();
        apply(false);
        return scale;
      });
    },
    dispose() {
      clearTimeout(reportTimer);
      clearTimeout(animateTimer);
      resizeObserver?.disconnect();
      mutationObserver?.disconnect();
      root.removeEventListener('keydown', onKeyDown);
      viewport.removeEventListener('wheel', onWheel);
      viewport.removeEventListener('pointerdown', onPointerDown);
      viewport.removeEventListener('pointermove', onPointerMove);
      viewport.removeEventListener('pointerup', onPointerUp);
      viewport.removeEventListener('pointercancel', onPointerUp);
      viewport.removeEventListener('dblclick', onDoubleClick);
      content.removeEventListener('dragstart', onDragStart);
      document.removeEventListener('fullscreenchange', onFullscreenChange);
      viewport.removeAttribute(DRAGGING);
      if (document.fullscreenElement === root) {
        document.exitFullscreen().catch(() => { });
      }
      pointers.clear();
      gesture = null;
    },
  };
}
