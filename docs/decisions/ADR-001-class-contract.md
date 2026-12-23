# ADR-001 · Class contract between components and themes

- **Status:** Accepted (2026-11-01, issue #5)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Plan:** section 3.1

## Context

The Phoenix theme template adds its own classes to Bootstrap 5.3 (`btn-phoenix-*`, `badge-phoenix`, `avatar`,
`navbar-vertical`…). We want components not to include CSS and the appearance to come from an interchangeable theme
package, without rewriting components for each theme.

## Decision

1. The contract between components and themes is the **Bootstrap 5.3 class vocabulary** plus a small, explicit set
   of **Ph4Blazor extensions** (variants `btn-subtle-*`, `avatar`, `navbar-vertical`, `navbar-top`, own `p4b-*`
   classes such as `p4b-badge-soft` or `p4b-offcanvas`…). The equivalent classes of the Phoenix theme are emitted by
   its `IStyleProvider` (Phoenix theme: `btn-phoenix-*`, `badge-phoenix`, `phoenix-offcanvas`…).
2. Components do not write loose class literals: they ask an **`IStyleProvider`** registered in DI, with semantic
   methods (`Button(variant, size, outline)`, `Badge(...)`, `Alert(...)`…). The default implementation returns
   Bootstrap 5.3.
3. A theme package provides its CSS and, if it needs one, an `IStyleProvider` that inherits from the Bootstrap one
   and only overrides what changes.
4. Visual customization is done with **CSS custom properties** (`--bs-*` and, outside the themes, `--p4b-theme-*`
   with a `--bs-*` fallback), not by recompiling.
5. All components accept `Class`, `Style` and `AdditionalAttributes` (`CaptureUnmatchedValues`), which are
   **combined** with the generated ones and never replace them.
6. `Themes.Bootstrap` includes `ph4blazor-compat.css` to give reasonable styling to the extensions.

## Consequences

- Changing theme means changing package; a non-Bootstrap theme (Tailwind, Fluent…) would be possible without touching
  components, although 1.0 only covers Bootstrap-compatible themes.
- Cost: an indirection layer (`IStyleProvider`) in every component, and tests that check the class combination
  (`ShouldHaveClasses`, `ShouldHaveNoDuplicateClasses`).
- The list of Ph4Blazor extensions is part of the contract: adding one is an API change.
