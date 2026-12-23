// DataTable (#31): state of the header "select all" checkbox. "indeterminate" is a DOM property without an
// HTML attribute, so Blazor cannot set it; when leaving that state "checked" is also set, which the user click
// may have changed without the render attribute changing. The rest (selection, sort, search) is C#.

export function setCheckState(element, indeterminate, checked) {
  if (!element) {
    return;
  }

  element.indeterminate = indeterminate;
  if (!indeterminate) {
    element.checked = checked;
  }
}
