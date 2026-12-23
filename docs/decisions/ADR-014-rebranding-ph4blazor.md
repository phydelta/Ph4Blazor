# ADR-014 · Rebranding: the library is renamed Ph4Blazor, and "Phoenix" is kept only as the name of a theme

- **Status:** Accepted (2026-11-18, issue #91)
- **Related:** [ADR-001](ADR-001-class-contract.md) (class contract and `IStyleProvider`),
  [ADR-004](ADR-004-packaging.md) (packages), [ADR-007](ADR-007-localization.md) (internal texts). It changes the names
  of packages, namespaces and types used by all the previous ADRs; their decisions do not change.

## Context

The library was born as the Blazor migration of the commercial Phoenix template (ThemeWagon) and took its name:
*Phoenix4Blazor*. Since M1 it has two themes (Phoenix and Bootstrap), the core does not depend on either, and in M6
integrations that do not come from the template were added. The name:

1. ties the library's identity to just one of its themes and suggests it is the official port of the template;
2. has leaked into the public API (`PhoenixComponentBase`, `PhoenixTexts`, `PhoenixLayout`…), into the CSS classes the
   core emits (`phoenix-offcanvas`, `phoenix-pills`…) and into the variables that the integrations read (`--phoenix-*`),
   so the core "knows" the Phoenix theme even though it does not depend on it;
3. keeps the template's sources (`phoenix-v1.23.0/`, 885 files) at the root of the repository as if they were part of
   the product, although the build does not use them: only comments and documentation cite them.

## Decision

| Element | Before | After |
|---|---|---|
| Product, solution, repository | Phoenix4Blazor | **Ph4Blazor** |
| Projects, namespaces, PackageId, `_content/…` | `Phoenix4Blazor[.X]` | `Ph4Blazor[.X]` |
| Theme | `Phoenix4Blazor.Themes.Phoenix` | `Ph4Blazor.Themes.Phoenix` (keeps "Phoenix") |
| Public types of the core | `PhoenixComponentBase`, `PhoenixInputBase`, `PhoenixTexts`, `IPhoenixTexts`, `PhoenixCulture`… | prefix **`Ph4`**: `Ph4ComponentBase`, `Ph4InputBase`, `Ph4Texts`, `IPh4Texts`, `Ph4Culture`… |
| Layout | `PhoenixLayout`, `PhoenixFooter`, `PhoenixLayoutContext` | `Ph4Layout`, `Ph4Footer`, `Ph4LayoutContext`, **in the core** (both themes use them) |
| Registration and options | `AddPhoenix4Blazor`, `Phoenix4BlazorOptions`, `IPhoenix4BlazorBuilder` | `AddPh4Blazor`, `Ph4BlazorOptions`, `IPh4BlazorBuilder` |
| Types of the Phoenix theme | `PhoenixStyleProvider`, `AddPhoenixTheme`, `PhoenixThemeOptions`, `PhoenixFont`… | **unchanged** (they belong to the theme) |
| Own CSS prefix | `p4b-` | **unchanged** (it does not name the template) |
| Cookie and `localStorage` key of the theme | `phoenix4blazor-theme` | `ph4blazor-theme` |
| Template sources | `phoenix-v1.23.0/` | `vendor/phoenix-v1.23.0/` |
| Variants with the theme's name | `ButtonVariant.Phoenix`, `BadgeVariant.Phoenix`, `AlertVariant.Phoenix`, `CarouselVariant.Phoenix`, `NavVariant.PhoenixPills`, `OffcanvasVariant.Phoenix` | `ButtonVariant.Neutral`, `BadgeVariant.Soft`, `AlertVariant.Neutral`, `CarouselVariant.Styled`, `NavVariant.Segmented`, `OffcanvasVariant.Contained` |
| Members of `IStyleProvider` | `PhoenixOffcanvas`, `PhoenixOffcanvasBackdrop`, `PhoenixOffcanvasContainer` | `ContainedOffcanvas`, `ContainedOffcanvasBackdrop`, `ContainedOffcanvasContainer` |
| Map filters | `MapColorFilters.PhoenixDark`, `PhoenixLight` | `MapColorFilters.Dark`, `Light` |
| Style sheets | `phoenix4blazor-compat.css` (Bootstrap), `phoenix4blazor.css` (Phoenix), `tinymce-phoenix.css` (Editor) | `ph4blazor-compat.css`, `ph4blazor.css`, `tinymce-skin.css` |

**Membership rule.** "Phoenix" may appear only in:

- `src/Ph4Blazor.Themes.Phoenix/` (code, styles and documentation of the theme);
- `vendor/phoenix-v1.23.0/` (historical path: the copy was removed from the repository in #97);
- texts that talk about the theme by its name: its documentation, the theme selector of the demo and this ADR;
- provenance notices (`THIRD-PARTY-NOTICES.md`, `LICENSE.txt`). At first some style sheets and values of the
  integrations (Calendar, Editor, Maps, Charts) derived from the template; R7 (#97) replaced them with a design of each
  package's own and moved the template's look to the Phoenix theme (`Styles/ph4blazor/_calendar.scss`, `_editor.scss`,
  `_maps.scss`, `_charts.scss`), which redefines each package's own variables (`--p4b-calendar-*`, `--p4b-editor-*`,
  `--p4b-leaflet-*`, `--p4b-chart-*`). Outside the theme no material derived from the template remains.

The core, the icons, the charts, the integrations and the Bootstrap theme do not know the Phoenix theme:

- the template's own classes that the core emits today go through `IStyleProvider` (ADR-001) or become `p4b-` classes
  that the Phoenix theme styles;
- with the default provider, those variants emit neutral classes (`p4b-badge-soft`, `p4b-alert-neutral-*`,
  `p4b-nav-segmented`, `p4b-offcanvas*`) that the compat layer of the Bootstrap theme covers; `PhoenixStyleProvider`
  overrides them with the Phoenix theme's;
- outside the theme, `--p4b-theme-*` variables are read with a `--bs-*` fallback; the Phoenix theme declares them from its
  `--phoenix-*` in `ph4blazor.css`, in `:root` and in each `[data-bs-theme]` (so they follow light/dark mode also in a
  container with its own `data-bs-theme`). A new variable used outside the theme is added to that bridge;
- the comments and documentation of the core and the demo do not cite template files.

A CI step (`ci/comprobar-marca.sh`) fails if "phoenix" appears outside that list. The tests are excluded: they verify
on purpose the behavior of the Phoenix theme.

**Clean break.** The library is in 0.x: there is no `[Obsolete]`, no type redirections and no bridge packages with the
old names. The CHANGELOG lists the equivalence table as a migration guide (S-Brain). The git history is not rewritten.
No version is published because of this change: the `Ph4Blazor.*` packages ship with the next one due.

**Detachment from the template.** Moving `phoenix-v1.23.0/` to `vendor/` is the **first step** to detach the repository
from that copy: it is out of the product, the build no longer uses it, and nothing outside the theme cites it.
Removing it entirely (or replacing it with an external reference) is a later decision, once the Phoenix theme no
longer needs it as reference material. **Done in R7 (#97):** the copy was removed from the repository (it remains in
the git history); the Phoenix theme keeps in `Styles/` the part of the SCSS it uses, and to update to another version
one starts from ThemeWagon's distributable.

## Consequences

- Breaking change for any consumer: packages, `@using`, `AddPh4Blazor`, `Ph4*` types, `_content/Ph4Blazor*/…` paths and
  renamed style sheets (`ph4blazor-compat.css`, `ph4blazor.css`, `tinymce-skin.css`).
- The theme preference saved by users is lost once (the cookie and storage key change).
- Previous ADRs keep their decisions; only the names are updated, with a note pointing to this ADR.
- The Gitea repository becomes `phydelta/Ph4Blazor` (Gitea redirects the old URL).
- Execution: issues #92 (projects and packages), #93 (public API), #94 (decoupling the core and integrations from the
  theme), #95 (documentation, demo and CI guard) in a single PR, and #96 (steps outside the tree) after merging it.
