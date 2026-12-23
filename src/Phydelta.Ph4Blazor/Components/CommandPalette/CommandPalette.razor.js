// CommandPalette (#105): what Blazor cannot do without JavaScript in the palette field (role="combobox").
//   - Removes the default effect of the keys the component handles while the list has items
//     (aria-expanded="true"): the arrows, Home and End do not move the field cursor and Enter does nothing else.
//   - Scrolls the list to the active item when aria-activedescendant changes.
// C# handles the keyboard (@onkeydown); the focus trap and return, Escape and the backdrop are in the support module (Modal).

const KEYS = new Set(['ArrowDown', 'ArrowUp', 'Home', 'End', 'Enter']);

export function attach(input, list) {
  const onKeyDown = event => {
    if (!event.isComposing && KEYS.has(event.key) && input.getAttribute('aria-expanded') === 'true') {
      event.preventDefault();
    }
  };

  const reveal = () => {
    const id = input.getAttribute('aria-activedescendant');
    const option = id ? document.getElementById(id) : null;
    if (!option || !list || !list.contains(option)) {
      return;
    }

    const top = option.getBoundingClientRect().top - list.getBoundingClientRect().top + list.scrollTop;
    const bottom = top + option.offsetHeight;
    if (top < list.scrollTop) {
      list.scrollTop = top;
    } else if (bottom > list.scrollTop + list.clientHeight) {
      list.scrollTop = bottom - list.clientHeight;
    }
  };

  const observer = new MutationObserver(reveal);
  observer.observe(input, { attributes: true, attributeFilter: ['aria-activedescendant'] });
  input.addEventListener('keydown', onKeyDown);

  return {
    dispose() {
      observer.disconnect();
      input.removeEventListener('keydown', onKeyDown);
    }
  };
}
