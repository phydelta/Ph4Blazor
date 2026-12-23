# ADR-002 · Render modes

- **Status:** Accepted (2026-11-01, issue #5)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Plan:** sections 2 (goal 2), 3 and 5; risks in section 7

## Context

The libraries must serve any Blazor Web App: Static SSR, Interactive Server, Interactive WebAssembly and Auto. The
Phoenix theme template stores the theme (light/dark), RTL and the menu state in `localStorage`, which causes a
visual *flash* if they are applied after prerendering.

## Decision

1. Components **do not set `@rendermode`**: the application decides it (per page or globally).
2. Each component works in **Static SSR** with graceful degradation where possible (e.g. `Collapse`/`Accordion` with
   `<details>`, links instead of buttons) or **documents** that it requires interactivity. Popups (dropdown, tooltip,
   popover) require interactivity.
3. The **theme and layout** (light/dark/auto, RTL, collapsed menu) are also persisted in a **cookie**: `ThemeState`
   reads it on the server during prerendering, and `<ThemeHead />` emits a minimal inline script that applies
   `data-bs-theme`/`dir` before the first paint.
4. The libraries are compatible with trimming and AOT (`IsTrimmable`/`IsAotCompatible`) for WebAssembly.

## Consequences

- The demo tests each component in Static SSR and in Auto (`Demo` and `Demo.Client` projects).
- Each component states its render compatibility in its documentation.
- Stateful services (`ThemeState`, `ModalService`, `ToastService`) must work with per-circuit scope in Server and
  per-application scope in WebAssembly, and tolerate prerendering.

## Review (2026-11-01, issue #60)

Audit of all the components of M1 and M2 in the four modes, with and without prerendering
([render-modes.md](../render-modes.md)). The decision stands; it is made concrete as follows:

1. **"Graceful degradation or documentation" becomes "always degrade"**: in Static SSR no component leaves a control
   that looks usable and does nothing. If there is no alternative without events, the control is disabled
   (`Button`/`CloseButton`/`ListGroupItem` with `OnClick`, `Pagination` in button mode, controlled `InputColorScheme`)
   or not rendered (the close "×" of `Alert Dismissible`). Documenting it is no longer enough.
2. **Common criterion** in `Ph4ComponentBase`: `IsStaticRendering` (`AssignedRenderMode is null` and a non-interactive
   renderer) and `IsPrerendering`. Degradation happens only in Static SSR, never during prerendering, so that the
   prerendering HTML matches the interactive one (no flicker). Controls handled by the theme script keep deciding
   with `RendererInfo.IsInteractive`.
3. **The demo tests each page in the four modes** (not only Static SSR and Auto): `App.razor` applies the chosen mode
   to `<Routes>` (`?modo=` or selector) and the pages do not set `@rendermode`. It replaces the consequence "The demo
   tests each component in Static SSR and in Auto".
4. **Automatic check**: HTTP tests of each page in each mode in CI, and E2E with Playwright locally (they are skipped
   without a browser; basis for #40).
5. Confirmed that `ThemeState` receives the server state through `PersistentComponentState` also without prerendering,
   and that it keeps the theme in the Auto Server→WebAssembly switch.
