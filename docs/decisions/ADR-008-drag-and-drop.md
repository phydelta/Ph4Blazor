# ADR-008 · Drag and drop: own module with pointer events instead of HTML5 DnD or SortableJS

- **Status:** Proposed (2026-11-11, issue #33)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Modifies:** [ADR-003](ADR-003-javascript-replacement.md) at one point: *sortable* stops being "native in C# with
  HTML5 drag and drop" and becomes "minimal JS" (a placed module). The rest of ADR-003 remains in force.

## Context

The Phoenix theme template uses **SortableJS** (`[data-sortable]`, `sortable.js`) for the sortable lists
(`modules/components/sortable.pug`) and the kanban (`apps/kanban`, `crm/deals`), with `forceFallback: true` (ignores
HTML5 drag and drop and simulates dragging with mouse and touch events), `delay: 100` for touch only, shared groups and
the classes `sortable-ghost`, `sortable-drag` and `sortable-dragging` (`theme/_sortable.scss`). ADR-003 foresaw
replacing it with HTML5 drag and drop handled from C# (`draggable`, `@ondragstart`, `@ondragover`, `@ondrop`).

When implementing it (#33), HTML5 drag and drop does not cover what the issue asks for:

- **Touch**: on mobile the support is uneven (iOS only from Safari 15 and with its own gesture; Chrome for Android
  depending on version), with no way to set the long press or to prevent page scrolling. SortableJS discards it for the
  same reason (`forceFallback`).
- **Handles**: `draggable` is set on the whole element; limiting the drag to the handle requires changing it on
  `pointerdown`, and with Interactive Server the round trip arrives too late.
- **Cost**: `dragover` fires continuously while dragging; with `@ondragover` each one would be a message to the circuit.
  Moreover `@ondragover:preventDefault` is fixed per render (a target from another group cannot be rejected at the
  moment).
- **Look**: the drag image is drawn by the browser (it cannot be rotated or styled like `.sortable-drag`).

Wrapping SortableJS does not work either: it moves the DOM nodes that Blazor paints and breaks its *diffing* (the reason
for ADR-003).

## Decision

`SortableList<TItem>` uses an **own placed JS module** (`SortableList.razor.js`, ~350 lines, no dependencies), loaded on
the first interactive render, with *pointer events* (mouse, pen and touch):

1. The module **does not change Blazor's DOM**. The copy that follows the pointer (`IStyleProvider.SortableMirror()`) is a
   `cloneNode` that is added to the `body`, positioned via CSSOM (compatible with a strict CSP). The class of the `body`
   during the drag comes from `IStyleProvider.SortableDragging()`.
2. **The provisional position is painted by C#.** The module calculates, under the pointer, the list (of the same group,
   by `data-p4b-sortable-group`) and the position, and notifies .NET **only when they change** (`OnDragMove`). The
   component repaints the lists with the element in its gap (`SortableItemState.Ghost`) and, if it has moved to another
   list, the original **hidden** in its place (`Hidden`, so that the touch gesture does not lose its element). On drop
   (`OnDragEnd`) it fires the events; the collection is changed by the consumer.
3. **Touch**: outside the handle, the drag starts after a long press (`TouchDelay`, 100 ms, as in the template); if the
   finger moves before that, the page scrolls. During the drag `touchmove` (no scrolling) and the context menu are
   cancelled. The handle has `touch-action: none` and starts when moved. Automatic scrolling of the page and of the
   containers with a scrollbar near the edges.
4. **Keyboard in C#** with the same state: the module only filters the keys of the focused element (or handle), prevents
   their default action and passes them to .NET (`OnItemKeyDown`); this way the keys of the controls that the element
   contains do not take it over. Space/Enter pick up and drop, arrows move (those of the other axis change list within
   the group), Home/End, Escape and Tab cancel; notices in an `aria-live` region with localized texts.
5. An internal scoped service (`SortableRegistry`, registered by `AddPh4Blazor()`) gathers the live lists and the drag in
   progress to move elements between lists.

## Consequences

- It works the same with mouse, pen and finger in all browsers with *pointer events*; no third-party packages.
- Dragging, the keyboard and the events **require interactivity**. In Static SSR the list is painted in its order, without
  focus or JS (row in `docs/render-modes.md`). Prerendering gives the same markup as the interactive one.
- With Interactive Server there is a round trip for each change of gap (not for each pointer movement); the copy follows
  the pointer without waiting for the server.
- The visible behavior (positions, events, keyboard, accessibility) is tested with bUnit by invoking the `[JSInvokable]`
  methods; the real gesture (mouse and touch via CDP), with Playwright (`SortableE2ETests`).
- No animation of the elements that move (SortableJS `animation: 150`): it can be added later with CSS transitions without
  changing the API.
