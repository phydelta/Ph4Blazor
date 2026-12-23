// Select and MultiSelect (#21): what Blazor cannot do without JavaScript in the search field (role="combobox").
//   - attach: removes the default effect of the keys the component handles (Enter does not submit the form while
//     the list is open or there is a typed search; the arrows and PageDown/PageUp do not move the cursor or the page), and while
//     the field shows the chosen value text (data-p4b-select-text), it selects all of it on focus and on the first
//     key so that what is typed replaces it. All in the browser: Blazor does not rewrite the field while typing.
//   - scrollToOption: scrolls the list to the active option (with Virtualize, by its position if it is not painted yet).

const NAVIGATION_KEYS = new Set(['ArrowDown', 'ArrowUp', 'PageDown', 'PageUp']);

export function attach(input) {
  const expanded = () => input.getAttribute('aria-expanded') === 'true';
  const showsValueText = () => {
    const text = input.getAttribute('data-p4b-select-text');
    return !!text && input.value === text;
  };

  const onKeyDown = event => {
    if (event.isComposing) {
      return;
    }

    const key = event.key;
    // First key over the value text: it is selected entirely so that what is typed (or Backspace) replaces it.
    if (!input.readOnly && showsValueText() && !event.ctrlKey && !event.metaKey && !event.altKey
      && (key.length === 1 || key === 'Backspace' || key === 'Delete')) {
      input.select();
    }

    if (NAVIGATION_KEYS.has(key)
      || (key === 'Enter' && (expanded() || (!input.readOnly && input.value !== '' && !showsValueText())))
      || ((key === 'Home' || key === 'End') && expanded() && input.readOnly)
      || (key === ' ' && input.readOnly)) {
      event.preventDefault();
    }
  };

  const onFocus = () => {
    if (!input.readOnly && showsValueText()) {
      input.select();
    }
  };

  input.addEventListener('keydown', onKeyDown);
  input.addEventListener('focus', onFocus);
  if (document.activeElement === input) {
    onFocus();
  }

  return {
    dispose() {
      input.removeEventListener('keydown', onKeyDown);
      input.removeEventListener('focus', onFocus);
    }
  };
}

export function scrollToOption(list, id, index, itemSize) {
  if (!list) {
    return;
  }

  const option = document.getElementById(id);
  if (option && list.contains(option)) {
    const top = option.getBoundingClientRect().top - list.getBoundingClientRect().top + list.scrollTop;
    const bottom = top + option.offsetHeight;
    if (top < list.scrollTop) {
      list.scrollTop = top;
    } else if (bottom > list.scrollTop + list.clientHeight) {
      list.scrollTop = bottom - list.clientHeight;
    }
    return;
  }

  // Virtualize: the option is not in the DOM yet; it scrolls to its row and Virtualize paints it.
  if (itemSize > 0 && index >= 0) {
    list.scrollTop = Math.max(0, index * itemSize - (list.clientHeight - itemSize) / 2);
  }
}
