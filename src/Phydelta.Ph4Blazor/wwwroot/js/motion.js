// Reduced-motion preference for CountUp and TypedText (#32): the only thing they need from the browser. The animation
// is done by .NET (timer and render); here only prefers-reduced-motion is queried. No styles or nodes.

/** true if the user prefers reduced motion (prefers-reduced-motion: reduce). */
export function prefersReducedMotion() {
  return typeof matchMedia === 'function' && matchMedia('(prefers-reduced-motion: reduce)').matches;
}
