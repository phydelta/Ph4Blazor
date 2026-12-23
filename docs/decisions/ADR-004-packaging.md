# ADR-004 · NuGet packages and distribution

- **Status:** Accepted (2026-11-01, issue #5). **Modified by [ADR-015](ADR-015-license-and-publishing.md)**: MIT license, public packages on nuget.org with the names `Phydelta.Ph4Blazor.*`. **And by [ADR-019](ADR-019-own-phoenix-theme.md)**: `Themes.Phoenix` rewritten, MIT and public. **And by [ADR-021](ADR-021-github-repository.md)**: no private feed; code on GitHub.
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Plan:** sections 3 and 6

## Context

The Phoenix theme derives from a commercial template (ThemeWagon): its SCSS, images and compiled CSS cannot be
redistributed publicly. The rest of the code (components, icons, wrappers) contains no material from the
Phoenix theme.

## Decision

| Package | Content | Required |
|---|---|---|
| `Ph4Blazor` | Components, layout, forms, tables and services; **without theme CSS** | Yes |
| `Ph4Blazor.Themes.Phoenix` | Compiled CSS of the template's SCSS (+RTL), fonts, brand images | One of the themes |
| `Ph4Blazor.Themes.Bootstrap` | Unmodified Bootstrap 5.3 + `ph4blazor-compat.css` | One of the themes |
| `Ph4Blazor.Icons` | `Icon` component, Feather (inline SVG) and FontAwesome (webfont) | Optional |
| `Ph4Blazor.Charts` | Wrapper for Apache ECharts | Optional |
| `Ph4Blazor.Integrations.Editor` / `.Calendar` / `.Maps` | TinyMCE, FullCalendar, Leaflet | Optional |
| `Ph4Blazor.Integrations.QuickGrid` | `QuickGrid` and its paging with the look of the theme (`ThemedQuickGrid`, `ThemedPaginator`…); depends on `Microsoft.AspNetCore.Components.QuickGrid` (#88). Its styles are in the theme sheets | Optional |
| `Ph4Blazor.Integrations.CodeEditor` | `CodeEditor` over CodeMirror 6, packaged as a single ESM module in `wwwroot/vendor/codemirror/` (#68, ADR-013-code-editor). Its styles go in the package's isolated CSS | Optional |

- The themes, `Charts` and `Integrations.*` depend on `Ph4Blazor`; the core does not depend on any theme.
- An application references `Ph4Blazor` + **one** `Themes.*` + the optional ones it needs.
- A single version for all packages (`<Version>` in `Directory.Build.props`).
- All of them are published **only to the private Gitea NuGet feed** (`/api/packages/phydelta/nuget`).
  **`Themes.Phoenix` is never published outside it.** The rest could be opened in the future, because they do not
  contain Phoenix theme material, but today this is not done.

## Consequences

- The repository is private and the release (`ci/publicar-release.sh`) publishes only to Gitea.
- The feed is served over `http://`: consuming and publishing require `allowInsecureConnections`.
- Opening any package in the future would require separating repositories or the publishing pipeline.
