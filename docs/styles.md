# Styles pipeline (Phoenix theme SCSS)

> The **Bootstrap** theme (`src/Phydelta.Ph4Blazor.Themes.Bootstrap`) has no pipeline: its CSS is a versioned copy of
> `bootstrap` (npm), updated by hand with `node scripts/actualizar-bootstrap.mjs`, always at the same version that
> this pipeline compiles, plus `ph4blazor-compat.css`, written by hand. See its
> [README](../src/Phydelta.Ph4Blazor.Themes.Bootstrap/README.md) and, to switch themes,
> [theme.md](theme.md#switching-theme-themes-packages).

The Phoenix theme CSS is compiled **inside the build** of `src/Phydelta.Ph4Blazor.Themes.Phoenix` (issue #6,
[plan §3.2](migration-plan.md#32-style-pipeline)). Nothing has to be run by hand: `dotnet build` (or the Visual
Studio build, CI and Docker) generates `wwwroot/css/phoenix*.css`, which **is not versioned**. The exception is
`wwwroot/css/ph4blazor.css`: the components' own styles (`p4b-*` classes of `IStyleProvider`, such as the accordion
fallback in Static SSR), written by hand, versioned and linked by `ThemeHead` after the theme's sheets (the equivalent
of `ph4blazor-compat.css` in the Bootstrap theme).

`ph4blazor.css` starts with the **variable bridge** (ADR-014): in `:root` and in each `[data-bs-theme]`, it declares
the `--p4b-theme-*` variables from the theme's `--phoenix-*` ones (`--p4b-theme-primary: var(--phoenix-primary)`…).
Outside the theme (charts, integrations, the demo) the CSS never names the `--phoenix-*` variables: it uses
`var(--p4b-theme-x, var(--bs-x))`, which takes the bridge value with the Phoenix theme and the Bootstrap value with the
Bootstrap theme. If a new variable is used outside the theme, add it to that block; details in
[theme.md](theme.md#css-variables).

## Parts

| Part | What it is |
|---|---|
| `Styles/` | The theme's own SCSS, written from scratch in #119 ([ADR-019](decisions/ADR-019-own-phoenix-theme.md)). The entry point is `phoenix.scss`, which compiles the theme tokens, Bootstrap with the `phoenix-` prefix, the shared compat layer and the theme's own classes. Structure in [Styles/README.md](../src/Phydelta.Ph4Blazor.Themes.Phoenix/Styles/README.md). |
| `ph4blazor-compat.css` (of the Bootstrap theme) | Compat layer shared by both themes. The script includes it in `phoenix.css` when compiling (`@import 'ph4blazor-compat'`), replacing `--bs-*` with `--phoenix-*`, and does not run it through rtlcss, because it already uses logical properties. |
| `package.json` / `package-lock.json` | Pipeline dependencies: `bootstrap` 5.3.x (SCSS), `sass` (Dart Sass), `postcss` + `autoprefixer`, `rtlcss`, `source-map-js`. The lock file is versioned; `node_modules/` is not. |
| `scripts/compilar-scss.mjs` | Compiles `phoenix.scss`: Sass (expanded) → autoprefixer → `phoenix.css`; rtlcss → `phoenix.rtl.css`; both minified with Sass → `phoenix.min.css`, `phoenix.rtl.min.css`. Sourcemaps with the SCSS embedded and relative paths (reproducible build). It also leaves the already transformed compat layer in `obj/scss/`, for the package. |
| `Phydelta.Ph4Blazor.Themes.Phoenix.Scss.targets` | MSBuild targets that orchestrate it (imported from the `.csproj`). |

`browserslist` in `package.json`: `last 5 version`.

## Targets and incrementality

They hook in before `ResolveProjectStaticWebAssets`, which is where the SDK turns `Content` from `wwwroot/` into
static web assets:

1. **`PhoenixNpmCi`** — `npm ci --no-audit --no-fund`.
   `Inputs`: `package.json`, `package-lock.json`. `Outputs`: `node_modules/.package-lock.json` (npm writes it on each
   install, and the target touches it when it finishes). It only runs if `node_modules` is missing or the lock has
   changed.
2. **`PhoenixCompilarScss`** — `node scripts/compilar-scss.mjs`.
   `Inputs`: `Styles/**/*.scss`, the script, the `ph4blazor-compat.css` of the Bootstrap theme, `package*.json` and
   the npm marker. `Outputs`: the 4 CSS files, their 4 `.map` files and `obj/scss/ph4blazor-compat.css`. If nothing
   has changed, MSBuild skips it (with `-v:n` it reports that the target is skipped). It takes about 3 s when it runs.
3. **`PhoenixIncluirCss`** — always: adds `wwwroot/css/**` to `Content`. In a clean build the CSS did not exist when
   the project was evaluated, so without this it would not enter as a static web asset or in the `.nupkg`.

`dotnet clean` deletes the generated CSS (`PhoenixLimpiarCss`). In Visual Studio design-time builds
(`DesignTimeBuild`) and with `--no-build`, nothing runs.

### Warnings and errors

- The build has `TreatWarningsAsErrors`: the `Exec` tasks use `IgnoreStandardErrorWarningFormat` so that npm/Sass
  output never becomes an MSBuild warning, and the script writes its warnings as `notice: …`.
- Dart Sass: the `import`, `global-builtin` and `if-function` deprecations are explicitly silenced
  (the theme's SCSS, like Bootstrap 5.3, still uses `@import`); `quietDeps` silences the ones from Bootstrap. If a new
  deprecation appears when Sass is updated, it will show up as `notice: sass (deprecation)`.
- Dart Sass 2 removed color functions that Bootstrap 5.3 still calls (`red`, `green`, `blue`, `opacity`):
  `Styles/_compat-sass-2.scss` defines them. Delete it when Bootstrap no longer needs them.
- Errors: `P4B0001` (no Node on the PATH), `P4B0002` (`npm ci` failed), `P4B0003` (Sass failed; the message before it
  gives the file and line).

## Without Node: `PhoenixSkipScss`

```sh
dotnet build -p:PhoenixSkipScss=true
```

It does not run npm or Sass and uses the CSS already in `wwwroot/css` (if there is none, the RCL ends up with no
CSS). Useful for working on C# on a machine without Node. CI, Docker and the release **do not** use it.

## Environments

| Environment | Node |
|---|---|
| Windows (development) | Node.js 18+ installed (`node` and `npm` on the PATH). |
| CI (`.github/workflows/ci.yml`) | `mcr.microsoft.com/dotnet/sdk:11.0-alpine` + `apk add nodejs npm`. |
| Docker (`Dockerfile`) | Same as CI; `npm ci` runs in its own layer (it only repeats if the lock changes). The restore also copies the `.targets` file (the `.csproj` imports it). `.dockerignore` excludes `node_modules/` and the generated CSS. |

## NuGet package

- `staticwebassets/css/phoenix*.css` (+ `.map`) → `_content/Phydelta.Ph4Blazor.Themes.Phoenix/css/…`.
- `staticwebassets/fonts/nunito-sans/` (Nunito Sans variable, `woff2`, OFL) and `staticwebassets/img/` (logo and
  default avatars, own drawing from `scripts/generar-imagenes-tema-phoenix.py`). These **are** versioned in `wwwroot/`.
- `<ThemeHead />` links the sheets with `Assets[...]` (`MapStaticAssets` fingerprints) and switches to the RTL version
  according to `dir`; usage, options and paths in the [package README](../src/Phydelta.Ph4Blazor.Themes.Phoenix/README.md).
- `scss/`: the contents of `Styles/` plus the `ph4blazor-compat.css` already transformed, so the consumer can
  recompile with its own variables (see the
  [package README](../src/Phydelta.Ph4Blazor.Themes.Phoenix/README.md#customizing-the-theme-with-your-variables)).

## Updating dependencies

```sh
cd src/Phydelta.Ph4Blazor.Themes.Phoenix
npm install --save-dev bootstrap@5.3.x sass@latest   # updates package.json and package-lock.json
dotnet build                                          # npm ci + rebuild
```

Check that no new Sass warnings appear and compare the resulting CSS before merging. If the Bootstrap version changes,
copy the same version to the Bootstrap theme with `node scripts/actualizar-bootstrap.mjs` (from the root); the test
`Bootstrap_VersionedCopy_IsSameVersionAsPhoenixTheme` fails while they do not match.
