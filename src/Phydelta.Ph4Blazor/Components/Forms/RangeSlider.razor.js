// RangeSlider (#23): positions the selected span and the tooltips through CSSOM (--p4b-range-start and
// --p4b-range-end properties on the track, between 0 and 1; no style attributes, so compatible with a strict CSP), and keeps the two
// handles of the double slider from crossing while dragging. The values, keyboard and submission are those of the
// native <input type="range">; .NET formats the tooltips and holds the bound value.

/**
 * Connects the track of a RangeSlider (the element with the <input type="range">). Returns an object with update() (after
 * changing the values from .NET) and dispose().
 */
export function create(track) {
  const inputs = () => track.querySelectorAll('input[type="range"]');

  const ratio = input => {
    const min = Number(input.min || 0);
    const max = Number(input.max || 100);
    const value = Number(input.value);
    return max > min ? Math.min(1, Math.max(0, (value - min) / (max - min))) : 0;
  };

  function update(event) {
    const [lower, upper] = inputs();
    if (!lower) {
      return;
    }

    // This listener runs before Blazor one (on the document): .NET already receives the clamped value.
    if (upper && event) {
      if (event.target === lower && Number(lower.value) > Number(upper.value)) {
        lower.value = upper.value;
      } else if (event.target === upper && Number(upper.value) < Number(lower.value)) {
        upper.value = lower.value;
      }
    }

    const start = upper ? ratio(lower) : 0;
    const end = upper ? ratio(upper) : ratio(lower);
    track.style.setProperty('--p4b-range-start', String(start));
    track.style.setProperty('--p4b-range-end', String(end));
    track.style.setProperty('--p4b-range-lower', String(ratio(lower)));

    // With both handles together, the one that can move stays on top: the lower one in the final half of the track.
    if (upper) {
      lower.style.zIndex = start > 0.5 ? '3' : '';
    }
  }

  track.addEventListener('input', update);
  update();

  return {
    update: () => update(),
    dispose: () => track.removeEventListener('input', update)
  };
}
