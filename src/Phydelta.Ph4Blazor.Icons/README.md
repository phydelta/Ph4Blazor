# Phydelta.Ph4Blazor.Icons

`Icon` component for Blazor **with no JavaScript** (replaces `feather.replace()`, FontAwesome's `all.min.js` and
manual loading of Unicons). Renders the same in Static SSR, Server, WebAssembly and Auto.

| Set | How it is drawn | What the package includes |
|---|---|---|
| **Feather** 4.29.2 (287 icons) | Inline SVG | `FeatherIcons.*` (generated C# code) + `FeatherIconCatalog` |
| **FontAwesome Free** 7.3.1 | Webfont via classes (`fa-solid fa-house`) | `FontAwesomeIcons` + CSS and webfonts (optional static assets) |
| **Unicons** | Webfont via classes (`uil uil-bell`) | `UniconsIcons` (classes only; the app loads the CSS) |

## Usage

```razor
@using Phydelta.Ph4Blazor.Icons

<Icon Source="FeatherIcons.Bell" />                                   @* decorative: aria-hidden="true" *@
<Icon Source="FeatherIcons.Bell" Title="Notifications" />             @* role="img" + aria-label + <title> *@
<Icon Source="FeatherIcons.Star" Size="IconSize.Large" Color="Color.Warning" Class="me-2" />
<Icon Source='@FontAwesomeIcons.Solid("house")' />
<Icon Source='@FontAwesomeIcons.Brands("github")' Title="GitHub" />
<Icon Source='@UniconsIcons.Line("bell")' />
<Icon Source='@IconSource.Css("fas fa-home")' />                      @* arbitrary classes *@
<Icon Source='@IconSource.Svg("<circle cx=\"8\" cy=\"8\" r=\"8\"/>", "0 0 16 16")' />
```

Requires `AddPh4Blazor()` (the color is resolved by the theme's `IStyleProvider`: `Color.Danger` →
`text-danger`).

| Parameter | Description |
|---|---|
| `Source` | `IconSource` (required): `SvgIconSource` or `CssIconSource`. |
| `Size` | `IconSize`: `Inherit` (1em, default), `ExtraSmall`, `Small`, `Large`, `ExtraLarge`, `Double`, `Triple`. Relative to the text. |
| `Color` | Core `Color?`; when unset, inherits the text color. |
| `Title` | Alternative text. Without it, the icon is decorative. |
| `Id`, `Class`, `Style`, extra attributes | Those of `Ph4ComponentBase`. `Class` is appended without duplicates; on SVGs, extra attributes (`width`, `stroke-width`…) take precedence over the icon's own. |

Icons are `1em` in size and use `currentColor`, so they follow the font size and text color
(`Class="fs-3 text-primary"` works too). The size classes (`p4b-icon-*`) and vertical alignment
live in CSS isolation: they ship with the application's usual `{App}.styles.css`.

### FontAwesome Free

The CSS and webfonts ship in the package as static assets, but **are not loaded** unless the app links them:

```razor
<link rel="stylesheet" href="@Assets[FontAwesomeIcons.StylesheetPath]" />
@* = _content/Phydelta.Ph4Blazor.Icons/fontawesome/css/all.min.css *@
```

FontAwesome 5 names (`fas fa-home`, `far fa-bell`) still work: the version 7 CSS
keeps the aliases.

### Unicons

Not bundled. If you use them, load their CSS (the version in `UniconsIcons.CdnStylesheet`, from the Iconscout CDN):

```razor
<link rel="stylesheet" href="@UniconsIcons.CdnStylesheet" />
```

### Dynamic names and listings

`FeatherIcons.*` are properties: the name is resolved at compile time. If the name arrives at
runtime (database, configuration) or you need to list them all (search box, picker), use
`FeatherIconCatalog`:

```csharp
FeatherIconCatalog.All                          // 287 IconCatalogEntry (Name, MemberName, Source, Tags)
FeatherIconCatalog.TryGet("arrow-down-circle", out var icon)
FeatherIconCatalog.Search("alert")              // by name or tag
```

## Trimming (WebAssembly)

The package is `IsTrimmable`/`IsAotCompatible`, so the trimmer (ILLink) always trims it when publishing for
WebAssembly. The icons are generated so that **only the ones you use are downloaded**:

- Each icon is a **static property with its own getter**
  (`public static SvgIconSource Home => field ??= Create("home", """<path …/>""");`). The SVG literal only
  appears in that getter's IL, and the cache field belongs exclusively to that property. ILLink keeps
  only the reachable getters and rewrites the assembly with just their strings: everything else disappears.
- **No static constructor or per-icon `static readonly` fields**: a `static readonly` is initialized in
  the class's `.cctor`, which references every literal; if one is used, all of them are kept.
- **No `const string`**: the compiler would copy the SVG into the caller's assembly (coupling the app to the
  version it was compiled against, and preventing the component from knowing which set it belongs to), and
  listing the icons would require reflection, which is not trimming-compatible.
- **The listing lives in a separate class** (`FeatherIconCatalog`), the only one that references every
  getter. If the app doesn't use it, it is removed; if it does, all 287 are kept (≈ 45 KB of SVG, about
  170 KB of uncompressed assembly).

Verified by publishing a WebAssembly app that only uses `FeatherIcons.Home`: `Phydelta.Ph4Blazor.Icons.wasm`
ends up at 11 KB (174 KB untrimmed), with the `home` SVG and without the other icons, the catalog or the
FontAwesome helpers.

## Updating the icons

Feather (C# code) and FontAwesome (CSS + webfonts) are generated/copied from npm by a script, and the result
is checked into source control:

```sh
node scripts/actualizar-iconos.mjs                                  # latest versions
node scripts/actualizar-iconos.mjs --feather 4.29.2 --fontawesome 7.3.1
```

The script (Node 18+, no dependencies) downloads the packages into a temporary directory with
`npm install --ignore-scripts`, regenerates `Feather/FeatherIcons.g.cs` and `Feather/FeatherIconCatalog.g.cs`
(with Feather's search tags), copies `all.min.css`, `webfonts/` and the FontAwesome license to
`wwwroot/fontawesome/` and the Feather license to `Licencias/`. Then: review the diff, update the
versions in this README and in `THIRD-PARTY-NOTICES.md`, run `sh ci/build-y-test.sh` (the catalog
test checks the number of icons) and commit.

## Third-party licenses

See `THIRD-PARTY-NOTICES.md` (included in the package):

- **Feather**: MIT, © 2013-2023 Cole Bemis (`licencias/feather-icons-LICENSE.txt`).
- **FontAwesome Free**: icons CC BY 4.0, fonts SIL OFL 1.1, code MIT, © Fonticons, Inc.
  (`wwwroot/fontawesome/LICENSE.txt`, served alongside the CSS).
- **Unicons**: not included; its license is the responsibility of the application that loads it.
