// Measurements and size for the Collapse animation (replaces Bootstrap's collapse.js). Blazor sets the classes; the
// height (or width) of the animation is set here through CSSOM (element.style), not with a generated style attribute, so that
// it works with a Content Security Policy without 'unsafe-inline' in style-src (#75). Reading scrollHeight forces the
// layout calculation, which is needed between the start and end heights for there to be a transition.

function toMilliseconds(value) {
  // "0.35s, 0s" → the largest, in milliseconds.
  return Math.max(0, ...value.split(',').map(v => {
    const n = parseFloat(v);
    return Number.isNaN(n) ? 0 : (v.trim().endsWith('ms') ? n : n * 1000);
  }));
}

/**
 * Returns [content size, current size, transition duration in ms] for the height or, if horizontal, for the
 * width. The duration is 0 with prefers-reduced-motion (Bootstrap removes the transition).
 * After measuring, `size` sets the inline size: 'content' (the content's), 'current' (the current one) or 'clear' (which
 * removes it); without it nothing changes.
 */
export function measure(element, horizontal, size) {
  if (!element) {
    return [0, 0, 0];
  }
  const style = getComputedStyle(element);
  const scroll = horizontal ? element.scrollWidth : element.scrollHeight;
  const rect = element.getBoundingClientRect();
  const current = horizontal ? rect.width : rect.height;
  const duration = toMilliseconds(style.transitionDuration) + toMilliseconds(style.transitionDelay);
  const property = horizontal ? 'width' : 'height';
  if (size === 'content') {
    element.style.setProperty(property, `${scroll}px`);
  } else if (size === 'current') {
    element.style.setProperty(property, `${current}px`);
  } else if (size === 'clear') {
    element.style.removeProperty(property);
  }
  return [scroll, current, duration];
}
