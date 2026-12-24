# Styles

The library has no CSS build step: `dotnet build` needs neither Node.js nor Sass.

| Where | What it is |
|---|---|
| `src/Phydelta.Ph4Blazor.Themes.Bootstrap/wwwroot/css/bootstrap*.css` | Versioned, unmodified copy of `bootstrap` (npm). It is updated by hand with `node scripts/actualizar-bootstrap.mjs`. |
| `src/Phydelta.Ph4Blazor.Themes.Bootstrap/wwwroot/css/ph4blazor-compat.css` | Compatibility layer, written by hand: the Ph4Blazor extensions that Bootstrap does not have (`p4b-*` classes and the ones listed in the [package README](../src/Phydelta.Ph4Blazor.Themes.Bootstrap/README.md)). It uses `--bs-*` variables and logical properties, so the same sheet serves light, dark, LTR and RTL. |
| `src/Phydelta.Ph4Blazor.Themes.Bootstrap/wwwroot/css/ph4blazor-variants.css` and `css/palettes/` | Palettes and the layer that applies them to Bootstrap (ADR-023). Generated: edit and run `node scripts/generar-paletas.mjs`, also after updating Bootstrap. |
| `src/Phydelta.Ph4Blazor.Themes.Bootstrap/wwwroot/css/typographies/` and `fonts/` | Typographies, written by hand, and their fonts (`node scripts/actualizar-fuentes.mjs`). |
| CSS of `Charts` and `Integrations.*` | Neutral look of each package. It reads `var(--p4b-theme-x, var(--bs-x))`, never the variables of a specific theme ([theme.md](theme.md#css-variables)). |

The core has no CSS (ADR-001). To add classes to a component, see
[components.md](components.md#3-if-the-component-needs-new-classes-extend-the-provider).

## Customizing

- **Palettes and typographies**, those of the package or your own ([theme.md](theme.md#palettes-and-typographies)).
- **Custom properties** (`--bs-*`) in a sheet linked after `<ThemeHead />`.
- **Your own compiled Bootstrap 5.3**, with your SCSS variables, instead of the one in the package, plus
  `ph4blazor-compat.css`. The steps are in the demo page `/guia/personalizar-estilos`.
- **Other classes**: inherit from `Bootstrap5StyleProvider` and register it with `.UseStyleProvider<T>()`.
