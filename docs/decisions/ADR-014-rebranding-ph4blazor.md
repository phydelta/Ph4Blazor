# ADR-014 · Rebranding: the library is named Ph4Blazor

- **Status:** Accepted (2026-11-18, issues #91–#96). **Modified by [ADR-022](ADR-022-single-theme.md)**: the naming rule.
- **Note:** condensed with ADR-022, without the former names.

## Context

The library had the name of the HTML template that it took as a reference, and that name had leaked into the public API,
the CSS classes that the core emits and the variables that the integrations read. The core "knew" a specific theme even
though it did not depend on it.

## Decision

- Product, solution, repository, projects, namespaces, packages and `_content/` routes: **Ph4Blazor**.
- Public types of the core: **`Ph4`** prefix (`Ph4ComponentBase`, `Ph4Layout`, `IPh4Texts`, `Ph4Culture`…). Registration:
  `AddPh4Blazor`, `Ph4BlazorOptions`, `IPh4BlazorBuilder`.
- Enumeration values with a meaning, not the name of a theme: `ButtonVariant.Neutral`, `BadgeVariant.Soft`,
  `AlertVariant.Neutral`, `CarouselVariant.Styled`, `NavVariant.Segmented`, `OffcanvasVariant.Contained`.
- Own CSS classes and variables: `p4b-` prefix. Stylesheets `ph4blazor*.css`; cookie and `localStorage` key
  `ph4blazor-theme`.
- Clean break: no aliases or obsolete types with the former names.

The core, the icons, the charts, the integrations and the demo do not know any theme:

- the default provider emits neutral classes (`p4b-badge-soft-*`, `p4b-alert-neutral-*`, `p4b-nav-segmented`,
  `p4b-offcanvas*`), covered by `ph4blazor-compat.css`;
- outside a theme, `--p4b-theme-*` variables are read with a `--bs-*` fallback; a theme with its own variables declares
  them in `:root` and in each `[data-bs-theme]`.

A CI step (`ci/comprobar-marca.sh`) watches the names.

## Consequences

- A theme can be added, replaced or removed without touching the core.
- Breaking change for the private pre-releases, with a migration table in their changelog at that time.
