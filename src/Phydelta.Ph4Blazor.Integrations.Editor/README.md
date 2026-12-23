# Phydelta.Ph4Blazor.Integrations.Editor

Optional integration of `Phydelta.Ph4Blazor` with **TinyMCE 8**: `TinyMceEditor`, a rich text editor with
`@bind-Value` (HTML), `EditForm` validation with the theme classes, `FormField`, read-only mode, configurable toolbar
and plugins, and the look of the active theme in light and dark mode (it follows `ThemeState`).

> **This package does not include TinyMCE.** TinyMCE 7+ is distributed under the **GPLv2 or later** license or under a
> **commercial license** from Tiny Technologies. So that the package does not pull in GPL code without you knowing it,
> TinyMCE is provided by the application (self-hosted, no CDN) and the application declares its license.

```sh
dotnet add package Phydelta.Ph4Blazor.Integrations.Editor
```

## 1. Host TinyMCE in your application

Copy TinyMCE into the application's `wwwroot` (the server project in a Blazor Web App). With the script from the
Ph4Blazor repository (it only copies the minified files that get loaded, plus `license.md`):

```sh
node scripts/actualizar-tinymce.mjs --destino ../MiApp/wwwroot/lib/tinymce --idiomas es
```

Or by hand, from the `tinymce` npm package (`node_modules/tinymce/*` → `wwwroot/lib/tinymce/`) and, for languages, the
files in `tinymce-i18n/langs8/` → `wwwroot/lib/tinymce/langs/`. With a commercial license, use the Tiny download
(it includes the `licensekeymanager` plugin).

## 2. Register it

```csharp
builder.Services.AddPh4Blazor()
    .AddBootstrapTheme() // or the theme you use
    .AddTinyMceEditor(o =>
    {
        o.ScriptPath = "lib/tinymce/tinymce.min.js"; // default; relative to <base href>
        o.LicenseKey = "gpl";                        // or your commercial key; without it TinyMCE 8 disables the editor
        o.Languages.Add("es");                       // langs/es.js; the editor picks one based on the UI culture
    });
```

In a Blazor Web App with WebAssembly or Auto, register it the same way in the client project.

## 3. Use it

```razor
@using Phydelta.Ph4Blazor.Integrations.Editor

<EditForm Model="article" FormName="article" OnValidSubmit="SaveAsync">
  <DataAnnotationsValidator />
  <FormField Label="Body" Help="Required">
    <TinyMceEditor @bind-Value="article.Body" Height="300px" Placeholder="Type here…" />
  </FormField>
</EditForm>
```

No CSS needs to be linked: the component's module links the stylesheet with the editor's look
(`_content/Phydelta.Ph4Blazor.Integrations.Editor/css/tinymce-skin.css`) the first time, and the editor content uses
`tinymce-content.css` with the colors and font of the active theme.

| Parameter | Default | What it does |
|---|---|---|
| `@bind-Value` | — | Editor HTML (`string?`). Updated on TinyMCE's `change` event (on blur, undo/redo, each undo level). |
| `Immediate` / `Debounce` | `false` / 300 ms | Also updates while typing, with that delay. |
| `Toolbar` | `DefaultToolbar` (undo, formatting, alignment, lists, link) | Toolbar using TinyMCE syntax; `""` for no toolbar. |
| `Plugins` | `DefaultPlugins` (`link image lists table media`) | TinyMCE plugins. |
| `ShowMenuBar` / `MenuBar` | `false` / TinyMCE's | Menu bar and its menus. |
| `ShowStatusBar` | `false` | Status bar (path, counter, resize handle). |
| `Height` | 200 px (TinyMCE) | Height as a CSS value (`"300px"`, `"50vh"`). |
| `Rows` | 8 | Rows of the `<textarea>` in Static SSR and during prerendering. |
| `Placeholder`, `AriaLabel` | — | Placeholder text and accessible name (by default, the `FormField` label). |
| `ReadOnly`, `Disabled` | `false` | Read-only / disabled; they change without recreating the editor. |
| `Language` | based on the culture | Language pack code (`langs/{code}.js`). |
| `Options` | — | Additional `tinymce.init` options (JSON-serializable), which take precedence over the above. |
| `Size`, `class`, `style`, other attributes | — | `Size` goes to the `<textarea>`; `class`, `style` and the rest, to the container. |
| `OnReady` | — | When TinyMCE has created the editor. |

### Customization with CSS variables

The package stylesheets do not declare values for the `--p4b-editor-*` variables: they use fallback values (from the
theme's `--p4b-theme-*` and, if those do not exist, from Bootstrap's `--bs-*`). To change them, declare them in `:root`
(TinyMCE dialogs hang from `<body>`); they win regardless of the stylesheet load order. UI:
`--p4b-editor-bg`, `-ui-color`, `-border-color`, `-radius`, `-focus-shadow`, `-toolbar-bg`, `-toolbar-icon-color`,
`-toolbar-icon-active-color`, `-button-hover-bg`, `-button-active-bg`, `-button-size`, `-select-width`,
`-select-label-width`, `-menu-hover-bg`, `-field-bg`, `-label-color`, `-overflow-bg`, `-backdrop-bg`. Iframe content
(the module copies them via CSSOM): `--p4b-editor-color`, `-bg`, `-placeholder`, `-placeholder-size`,
`-placeholder-weight`, `-link`, `-code`, `-border`, `-font`, `-font-size`.

Methods: `FocusAsync()`. Property: `IsReady`.

Changing the toolbar, plugins, height, language, light/dark theme or RTL **recreates** the editor (TinyMCE only reads
them on initialization): it keeps the value, not the undo history.

## Render modes

- **Static SSR**: a `<textarea class="form-control">` with the HTML and the field's `name`: it is edited as text and
  submitted with the form (`FormName`). No JS.
- **Prerendering**: the same `<textarea>`; once interactive, TinyMCE replaces it. If TinyMCE cannot be loaded
  (misconfigured path), the `<textarea>` remains, still bound to the model.
- **Server, WebAssembly, Auto**: the editor.

## CSP

No CDN, no `eval` and no inline scripts: TinyMCE, its skins and its plugins are loaded from the same origin
(`script-src 'self'`, `style-src 'self'`), and the component does not use `content_style` (the content colors are set
via CSSOM). Details in `docs/csp.md` in the repository.

## Security

The value is HTML of whatever the user types (TinyMCE filters it with its schema and DOMPurify, but a client can send
anything, especially in Static SSR). **Sanitize it on the server** before storing it or rendering it with
`MarkupString`.

## Licenses

- This package (component, JS module and stylesheets): the Ph4Blazor license. The stylesheets are an original design.
- TinyMCE and its language packs: **not included**; GPLv2+ or commercial, depending on the `LicenseKey` you declare. If
  you accept the GPL (`"gpl"`), the GPL obligations apply to your application when you distribute it.
