# ADR-018 · The demo's own texts (and those of applications) in resources with `IStringLocalizer`

- **Status:** Proposed (2026-12-19, issue #82)
- **Extends:** [ADR-007](ADR-007-localization.md) (internal texts of the library and `Ph4Culture`) and
  [ADR-016](ADR-016-english-neutral-language.md) (English as the neutral language) to the texts that are **not** from
  the library.
- **Will be used by:** #81 (full demo in Spanish and English) and every new page of the demo.

## Context

ADR-007 solved the internal texts of the components. An application's **own** texts, such as titles, explanations,
menus or sample data, were left out. In the demo, the `/localizacion` page resolved them with literals in the code:

- `T("castellano", "inglés")`, with one argument per language;
- `@if (Ingles) … else …` blocks for the paragraphs with markup;
- a Spanish → English dictionary for the notification messages.

With 3 or more languages that does not scale: every text needs N arguments or N branches, and adding a language forces
touching every page. #81 needs a mechanism that scales. Also, `IStringLocalizer`, the ASP.NET Core standard, reads the
culture of the thread (`CurrentUICulture`), not the one a `Ph4Culture` passes down in cascade.

It has been tried on `/localizacion` with the two languages of the demo, English and Spanish. A third language does not
pay off while the library does not have its internal texts in it; the mechanism does not depend on the number of
languages.

## Options studied

| Option | Pros | Cons |
|---|---|---|
| **`.resx` per page + `IStringLocalizer<T>`** | Standard in .NET and ASP.NET Core. Same format as the library (ADR-007). Satellite assemblies per language (WebAssembly downloads only the ones needed). Well-known editors (Visual Studio, ResX Resource Manager). No third-party dependencies. | No plurals or typed keys. `IStringLocalizer` only reads the thread culture. |
| JSON files | Easy to edit by hand and to pass to web tools. | Require a custom or third-party `IStringLocalizer`. No satellites: WebAssembly downloads all languages or they must be loaded by hand. |
| PO / gettext | Built-in plurals per language. Mature translation tools (Poedit). | Third-party dependency (OrchardCore.Localization or similar) and a format foreign to the rest of the repository. |
| Code generator with typed keys | A missing key is a compile error. | One more generator to maintain. The keys used in `.razor` files are checked anyway by a test (below). |

## Decision

### Resources

- **One `.resx` per page or component, next to its `.razor`**: `Pagina.resx` in **English** (neutral language, as the
  library through ADR-016; the `.csproj` declares `<NeutralLanguage>en</NeutralLanguage>`) and `Pagina.es.resx` in
  Spanish. `IStringLocalizer<Pagina>` finds them by the full type name, without `ResourcesPath`.
- **Shared texts** (layout, menu, sample data used by several pages): a `.resx` with an empty marker class of the same
  name, such as `Layout/TextosDeLaBarraSuperior.cs`. A static class cannot be a type argument.
- **Keys**: PascalCase identifiers in Spanish, like the code (`Titulo`, `AlertaDescripcion`), not the text in one
  language. Proper names and language names in their own language ("Español", "English") are not translated. Example
  code is not translated either.
- `AddLocalization()` in both `Program.cs` files, because prerendering and Server mode resolve the localizer on the
  server. The client uses the `Microsoft.Extensions.Localization` package.

### Culture other than the thread's: `TextosLocales`

`samples/Phydelta.Ph4Blazor.Demo.Client/Textos/TextosLocales.cs` wraps an `IStringLocalizer` with an optional culture:

```razor
@inject IStringLocalizer<MiPagina> Localizador

<h1>@T["Titulo"]</h1>
<p>@T.Html("Introduccion", RendererInfo.Name)</p>
<span>@T.Plural("SinLeer", pendientes)</span>

@code {
    [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? CulturaLocal { get; set; }
    private TextosLocales T => new(Localizador, CulturaLocal);
}
```

- Without a culture (outside a `Ph4Culture`), it reads the thread culture: this is what the whole demo will do with the
  global selector of #81.
- With a culture, it sets `CurrentUICulture` only during the call, which is synchronous, and restores it. It is the same
  mechanism as the default implementation of `IPh4Texts.Get(key, culture)` (ADR-007).
- A page that **contains** its own `Ph4Culture` does not receive that cascade: it passes the culture it chooses itself (in
  `/localizacion`, the one from `?idioma=`). This is also what each column of the "Side by side" example does.
- **It stays in the demo, not in the library.** Moving it to `Phydelta.Ph4Blazor` would add to the core the dependency on
  `Microsoft.Extensions.Localization.Abstractions`, which ADR-007 avoided on purpose. Also, an application with a single
  language per user uses `IStringLocalizer` directly. It will be revisited if another application (S-Brain) needs to
  translate parts of a page into another language.

### Texts with markup

`T.Html(clave, args)` renders the resource as a `MarkupString` and **encodes the arguments**. Thus, a paragraph with `<code>`,
`<strong>` or a link (`<a href="{0}">`) is a single resource per language, and the translator sees the whole sentence.

- The resources belong to the repository and are reviewed in the PR: they never contain user data, which only enters as
  arguments. Each argument is formatted with the culture (`{0:N1}`) and HTML-encoded, also inside an attribute. Encoding
  does not validate a URL: a user argument that goes into an `href` is validated first (`http`/`https` or relative path).
- A literal brace is written doubled (`{{`), because the texts are always formatted.
- Allowed tags: `code`, `strong`, `em`, `a` and `kbd`. They must be balanced and without `on*` attributes or
  `javascript:`, and each translation has the same tags as the English one. A test checks it.
- Discarded: one paragraph per language with `@if`, which does not scale, and `RenderFragment` templates per marker,
  which complicate translation without gaining security for trusted texts.

### Sample data

Data is stored with the **key** of the text and translated when rendered. For example, `NotificationItem.Message` of
`DemoBarraSuperior.Notificaciones` is a key of `TextosDeLaBarraSuperior`, and `DemoBarraSuperior.Traducir(items, T)`
returns the translated copies.

- Where the language can change without reloading (`/localizacion`), it is translated on every render and the state
  (read) is kept.
- Where it cannot change (layout, `/layout/barra-superior`), translating once at startup is enough.

There are no longer any hand-written text dictionaries.

### Plurals and formats

- **Formats**: `T["Clave", args]` formats numbers and dates with the chosen culture (`{0:N1}`, `{0:D}`).
- **Plurals**: two keys, `Clave.One` and `Clave.Other` (the CLDR `one`/`other` categories), and `T.Plural(clave, n)` chooses
  with the language's rule: only 1 in English, Spanish, German, Italian, Dutch or Portuguese (Portugal); 0 and 1 in French
  and Portuguese (Brazil). Languages with more forms (Russian, Polish, Czech, Arabic…) would need more suffixes (`.Few`,
  `.Many`) or an ICU MessageFormat library, and those without plurals (Japanese, Chinese…) only `.Other`; this is out of
  scope while none is needed.
- The library's internal texts use their own keys (`CommandPaletteCountOne`/`…Many`); they are not touched, because they
  are public keys of `Ph4TextKeys`.

### Fallback and missing keys

- `ResourceManager` looks in the culture, then in its parent culture, and finally in the neutral one: `es-MX` → `es` →
  English. A key that does not exist returns the key itself, which is seen on the page.
- `tests/Phydelta.Ph4Blazor.Demo.Tests/Texts/DemoResourcesTests.cs` reads the repository files and checks:
  - every neutral `.resx` in `samples/` has its translation with the same keys, `{n}` placeholders and tags;
  - no text is empty and all are valid composite formats;
  - the allowed markup;
  - that every `.One` has its `.Other`;
  - that every key a `.razor` uses as `T["…"]`, `T.Html("…")` or `T.Plural("…")` exists in the `.resx` with the same name.
    That is why the convention is to call the `TextosLocales` instance `T` (or `T…`, such as `TColumna`, if there are several);
  - that the messages of the sample notifications are keys of `TextosDeLaBarraSuperior.resx`.

  Adding a language means adding its culture to `Culturas` in that test.

### Size in WebAssembly

Each language other than the neutral one is a satellite assembly per project. Measured in the demo (webcil, uncompressed /
gzip):

| Satellite `es/` | Keys | Size |
|---|---|---|
| `Phydelta.Ph4Blazor.resources` (library) | 322 | 26.9 KB / 10.8 KB |
| `Phydelta.Ph4Blazor.Demo.Client.resources` (`/localizacion` and top bar) | 36 | 9.0 KB / 3.7 KB |

That is about 35 bytes per key with gzip. A whole demo with about 3000 texts would come to about 100 KB compressed per
language. Blazor only downloads at startup the satellites of the current culture. The demo loads all of them
(`loadAllSatelliteResources` in `Phydelta.Ph4Blazor.Demo.Client.lib.module.js`) because `/localizacion` renders other
cultures without reloading. With two languages the cost is negligible. If the demo ends up with many languages, it is
better for the language change to reload the page (planned for the global selector of #81) and to remove
`loadAllSatelliteResources`.

### Translation workflow

- Resources are edited in the repository and enter through PRs, like the code. Editors: the Visual Studio `.resx` editor
  (all languages in one table) or ResX Resource Manager (Visual Studio extension or standalone application), which also
  exports to Excel and imports from Excel for an external translator.
- Bulk translations are done with lightweight agents. They are then verified with the resource test and reviewed in the PR.
- XLIFF is not adopted. It would only be needed for a professional translator with computer-assisted translation tools,
  and it can be generated from the `.resx` files when that happens.

## Consequences

- **Convention for #81 and for every new page of the demo**:
  - every user-facing text goes in the page's `.resx`, in English and in Spanish, used with `T[...]`, `T.Html(...)` and
    `T.Plural(...)`;
  - no literal visible text in the `.razor`;
  - sample data is stored with keys.

  It is summarized in [localization.md](../localization.md#application-specific-texts).
- `/localizacion` already works this way: its texts come from `Localizacion.resx`/`.es.resx`, and the notifications from
  `TextosDeLaBarraSuperior.resx`/`.es.resx`. Exception: the search results of the "Side by side" example are bilingual data
  on purpose. With #81, the whole demo works this way (below).
- The demo depends on `Microsoft.Extensions.Localization`. **The packages do not change**: neither API nor dependencies, so
  there is no entry in the CHANGELOG.
- If the library offers in the future a helper to localize with the `Ph4Culture` culture, `TextosLocales` is the starting
  point, without changing the applications' `.resx` files.

## Application to the whole demo (#81)

- **Language**: the browser's (`Accept-Language`) until another one is chosen in the top bar's selector, which saves it in
  the `.AspNetCore.Culture` cookie (one year) with a full reload (`/demo/idioma/{en|es}`; `/demo/idioma/navegador` deletes
  it). A browser in another language sees the demo in English, the neutral language. The supported cultures are the
  neutral `en` and `es` (`es-MX` → `es`), so the formats are those of these cultures. Without a cookie, a session one is
  saved with the resolved language so that the Interactive Server circuit starts in the same language as the prerender.
  WebAssembly takes it from `<html lang>`. Code: `samples/Phydelta.Ph4Blazor.Demo/Idiomas/IdiomaEndpoints.cs` and
  `IdiomasDeLaDemo` (client).
- **Menus**: the titles of `DemoMenu` are keys of `Layout/TextosDelMenu.resx`; `DemoMenu.Traducir` gives the copy in the
  current language (a custom `INavMenuProvider`, `DemoMenuProvider`, for the side menu). The top bar's data likewise
  (`DemoBarraSuperior.Traducir`).
- **Validation**: DataAnnotations attributes do not accept an `IStringLocalizer`. They read static properties of
  `Textos/MensajesDeValidacion` (`ErrorMessageResourceType`/`ErrorMessageResourceName`), in the current culture.
- **Anchors**: `Ejemplo` takes the anchor from the title, which changes with the language; `Id` sets it when something links to it.
- **Check**: besides the resource tests, `Http/UntranslatedTextsHttpTests` requests each page in both languages and looks for
  frequent words of the other language outside the example code (`pre`, `code`, `kbd`) and outside what is marked with
  `lang` or `translate="no"`. It is a heuristic: it does not see what is drawn on a canvas (the charts) or what only
  appears with interactivity.
