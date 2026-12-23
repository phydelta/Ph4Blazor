# ADR-019 · Own Phoenix theme: Bootstrap with tokens plus the shared compatibility layer, written in a clean room

- **Status:** Accepted (2026-12-19, issue #119; the approach was approved by the user in the issue)
- **Modifies:** [ADR-004](ADR-004-packaging.md) and [ADR-015](ADR-015-license-and-publishing.md): `Themes.Phoenix` stops
  being private and moves to the MIT license, and is published on nuget.org like the other packages.

## Context

`Phydelta.Ph4Blazor.Themes.Phoenix` was compiled from a copy of the SCSS of the commercial Phoenix v1.23.0 template:
about 16,600 lines in `Styles/theme/`, plus our own partials with the look of its plugins. That license prevented
publishing it outside the private feed, and for that reason the code could not go to GitHub with the theme (#121,
option B).

The inventory of #119 (comment of 2026-12-19) gave these figures. `phoenix.css` defines 3,542 classes that Bootstrap does
not provide. Of them, the provider, the library, the demo and the tests use **about 460**. The compatibility layer of the
Bootstrap theme (`ph4blazor-compat.css`, ours and MIT) already defines about **320** of those, because it reproduces on
Bootstrap what the components need.

## Decision

1. **Structure.** The theme is Bootstrap 5.3 (MIT) compiled with the `phoenix-` prefix and with **own tokens**: light and
   dark palettes, grays 50–1100, Nunito Sans, scales, radii, shadows and component variables. Then comes the **shared
   compatibility layer**: the same `ph4blazor-compat.css` of the Bootstrap theme, included when compiling with
   `--bs-*` → `--phoenix-*`, so as not to maintain two versions. At the end come the theme's own classes that the layer
   does not cover (`*-phoenix`, `treeview`, `timeline`, `phoenix-offcanvas`, `icon-item`, extended utilities…).
2. **"Same family" resemblance.** Same palette, typography, density and layout; small differences are accepted. The goal
   is not a pixel-perfect copy.
3. **Clean room.** The new SCSS is written by subagents that have not seen the original. They only have:
   - the contract: the list of classes and custom properties used by the code and the tests;
   - the design values (`tokens.md`): colors and measures;
   - screenshots of the demo with the old theme;
   - Bootstrap.
   The session that made the inventory did see the original, and for that reason it does not write theme rules. The old
   SCSS is deleted from the branch before starting, and a script compares the new SCSS with the old one from the history
   (result in the PR).
4. **Contract verified by tests.** `PhoenixThemeContractTests` requires that `phoenix.css` defines the classes and variables
   of `ContratoDelTemaPhoenix.{Clases,Variables}.txt`. If a component or the demo uses a new class of the theme, it is added
   to the list.
5. **Cleanup.** `phoenix-apps.css` (sample pages of the template) disappears: `IncludeApps` and `AppsStylesheet*` become
   `[Obsolete]` with no effect, and they are removed in 2.0 (#131). The template's images also go. The logo and the default
   avatars are our own drawings.
6. **License and publishing.** MIT, like the other packages. It goes into `ci/paquetes-publicos.txt` and is published on
   nuget.org with the next version. No package validation baseline until then.

## Consequences

- The theme can go to GitHub with the rest of the code (#121). It no longer needs to be excluded.
- A change in `ph4blazor-compat.css` affects both themes: the resource tests of both watch it.
- Customizing the theme through SCSS remains possible. The package ships `scss/` with the sources and the compatibility
  layer already transformed.
- The visual comparison with the old theme is done with screenshots of the demo (Playwright), not with automated tests.
- To keep the look of the family, `$min-contrast-ratio` is 2.5 (Bootstrap uses 4.5): the solid `success` and `warning`
  buttons and alerts have white text with a lower contrast than WCAG recommends. Whoever needs it can raise it when
  compiling the package's SCSS.
