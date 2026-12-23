# ADR-007 · Localization of internal texts

- **Status:** Proposed (2026-11-11, issue #74)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Modified by:** [ADR-016](ADR-016-english-neutral-language.md): from 1.2.0 onwards the neutral language is **English**
  (`Ph4Texts.resx`) and Spanish goes in `Ph4Texts.es.resx`. What follows describes the original decision.
- **Extended by:** [ADR-018](ADR-018-application-texts.md): the own texts of the demo and of the applications
  (`.resx` per page with `IStringLocalizer`, also with the culture of `Ph4Culture`).
- **Plan:** extends the scope for S-Brain (issues #68–#75)

## Context

The components have their own texts: accessible names (`aria-label="Cerrar"`, "Ruta de navegación"), "Paginación",
screen-reader-only texts ("Cargando...", "Anterior"), default titles and buttons ("Iniciar sesión", "Personalizar el
tema"), formats ("{0} de {1}", "{0} sin leer") and validation messages of the authentication models. Until now they
were the default value of a parameter, fixed in Spanish: an application in another language, or with a language
selector, had to pass them one by one in each instance. S-Brain needs Spanish and English, with the browser language
as the default and the texts in resources.

Constraints:

- Work in **Static SSR, Interactive Server, WebAssembly and Auto** without extra mandatory configuration: if the
  application registers nothing, the components still paint their texts (in Spanish or according to the culture).
- In Server each circuit has its culture (that of the request that opened it); in **WebAssembly the application sets
  the culture** before starting. The library does not decide or store the language: it reads
  `CultureInfo.CurrentUICulture`.
- The library is trimmable and AOT-compatible, does not depend on ASP.NET Core, and already requires `AddPh4Blazor()`.
- Keep allowing text per instance, and break the public API as little as possible.

Options:

1. **`IStringLocalizer<T>` + `.resx`**: the .NET standard, but it forces the application to call `AddLocalization()`
   (otherwise injection fails), adds the `Microsoft.Extensions.Localization` dependency to the core and does not allow
   replacing a library text without recompiling it.
2. **`IPh4Texts` service with texts in code**: no dependencies or satellite assemblies, but the texts are not in
   resources (which S-Brain asks for and which translation tools use).
3. **Hybrid**: `.resx` resources in the library, read with `ResourceManager`, behind a replaceable and optional
   `IPh4Texts` service.

## Decision

Option 3 is adopted.

- **Resources**: `src/Ph4Blazor/Localization/Ph4Texts.resx` (Spanish, the assembly's neutral culture:
  `<NeutralLanguage>es</NeutralLanguage>`) and `Ph4Texts.en.resx` (English, satellite assembly
  `en/Ph4Blazor.resources.dll`). The keys are constants of `Ph4TextKeys` (with the text in both languages in its
  documentation). A culture without its own resources uses those of its parent culture and, finally, Spanish.
- **Service**: `IPh4Texts.Get(key)` returns the text in `CultureInfo.CurrentUICulture`. The default implementation is
  `Ph4Texts` (stateless, `virtual Get(key, culture)` to inherit from). `AddPh4Blazor()` registers it with `TryAdd`, and
  `UseTexts<T>()`/`UseTexts(instancia)` replace it (another language, the application's own texts, or an adapter to its
  `IStringLocalizer`).
- **Optional**: `Ph4ComponentBase` resolves the service with `IServiceProvider.GetService` and, if there is none, uses
  `Ph4Texts.Default`; it exposes `Texts`, `GetText(key)` and `FormatText(key, args)` to the components.
- **Parameters**: the text parameters become `string?` **without a default value**. If they are passed, they win; if not,
  the component uses `Param ?? GetText(Ph4TextKeys.X)` on each render. In those that previously accepted `null` to
  paint nothing (placeholders, separator, greeting, title of `SignOutForm`), the **empty string** is now used. The
  `Func<int, string>` parameters (`Pagination.PageLabel`, `AvatarGroup.MoreLabel`, `SearchBox.CountText`) keep their
  type: the constructor assigns them a localized delegate. `SettingsPanelLabels` becomes `string?` properties and the
  panel fills in the missing ones.
- **Formats**: composite texts (`«{0} de {1}»`) and the dates and numbers that a component paints are formatted with
  `CultureInfo.CurrentCulture` (e.g. `NotificationItem.Timestamp` → time `"t"` and date `"D"`).
- **Validation**: the authentication models use `ErrorMessageResourceType = typeof(Ph4ValidationMessages)`, which reads
  the same resources in the current culture (DataAnnotations does not go through DI: these messages do not use the
  registered `IPh4Texts`).
- **Out of scope**: exception messages (for the developer) remain in Spanish.

### Local culture (`Ph4Culture`)

Added on 2026-11-11: in the demo, a global ES/EN selector that only translated the library texts (and left everything
from the application in Spanish) was confusing. It is necessary to be able to paint the components in another culture
**only in one part of the page** (a preview in another language, a sample page, a document in the recipient's
language) without touching the thread culture.

- `<Ph4Culture Culture="en">…</Ph4Culture>` (or `CultureInfo="…"`, which takes priority) cascades a named `CultureInfo`
  (`Ph4Culture.CascadingValueName`). Without its own culture, it cascades that of an outer `Ph4Culture` (or none);
  when nested, the innermost one wins.
- `Ph4ComponentBase` receives it as an optional `[CascadingParameter]` and exposes `Culture` (formats) and `UICulture`
  (texts): the cascaded value or, if there is none, `CurrentCulture`/`CurrentUICulture`. `GetText` and `FormatText` use
  them, and so do the own formats of each component (dates of `NotificationDropdown`, "{0} de {1}" of `Carousel`,
  `Lightbox` and `PageHeader`, texts of `SettingsPanel`). The `Func<int, string>` assigned in the constructor
  (`Pagination.PageLabel`, `AvatarGroup.MoreLabel`, `SearchBox.CountText`) call `FormatText` when rendering, so they
  respect it without changes. `InputPassword` (which inherits from `InputBase`) receives the same cascaded parameter.
- `IPh4Texts` gains `Get(string key, CultureInfo culture)` as a **default interface member**: existing implementations
  still compile and, for them, the default implementation calls `Get(key)` with `CurrentUICulture` changed to that
  culture only during the call (useful for adapters over `IStringLocalizer`). `Ph4Texts` already had
  `virtual Get(key, culture)`, which now implements it. New overload `Ph4TextsExtensions.Format(texts, culture, key, args)`.
- **Validation**: DataAnnotations reads the messages in `CurrentUICulture` and does not know about the cascade. The
  authentication forms wrap their `DataAnnotationsValidator` with an internal component that, on each notice from the
  `EditContext` (validation or field change, which the validator handles synchronously, also in the Static SSR POST),
  sets the culture of `Ph4ValidationMessages` in an `AsyncLocal` and removes it afterwards. It does not change the
  thread culture.
- Render modes: it is a normal cascaded value; it does not cross `@rendermode` boundaries (like any cascade: the
  `Ph4Culture` has to be inside the boundary). In Static SSR the value comes from the request (e.g. a URL parameter);
  with interactivity, changing `Culture` repaints the interior right away.
- **WebAssembly**: the runtime only loads the satellite assemblies of the current culture at startup. If a `Ph4Culture`
  asks for another (a Spanish application with an English view), the application has to load all of them
  (`loadAllSatelliteResources`, see [localization.md](../localization.md#local-culture-ph4culture)); otherwise the texts
  fall back to Spanish.

Discarded alternatives: changing `CultureInfo.CurrentUICulture` around the render of the content (not possible in
Blazor: the children are rendered afterwards and, with interactivity, at any time) or a `Culture` parameter on each
component (a much larger API, repeated across all of them).

## Consequences

- Without registering anything, an English-culture (`en-*`) application sees the library texts in English, and any other
  in Spanish. To set the language, it is enough to set the culture: on the server with `UseRequestLocalization`
  (request and prerendering; for the Server circuit, additionally the culture cookie) and in WebAssembly with
  `CultureInfo.DefaultThreadCurrentCulture`/`UICulture` **before** `RunAsync` (Blazor then loads the satellite assemblies
  of that culture; changing language requires reloading). With `InvariantGlobalization` in WebAssembly only Spanish is
  available. See [localization.md](../localization.md).
- **API break** (pre-1.0, CHANGELOG): the text parameters change from `string` to `string?`, their default value becomes
  `null` (whoever read the parameter to know the default text receives `null`), and in some cases `null` no longer hides
  the text (use `""`). The carousel's `aria-roledescription` is now localized ("carrusel"/"diapositiva" in Spanish).
- With `Ph4Culture`, a part of the page can be in another culture without changing the application's culture; outside
  it, everything works as before. A custom implementation of `IPh4Texts` that does not read the current culture must
  override `Get(key, culture)` to respect it.
- Adding a language to the library means adding `Ph4Texts.{cultura}.resx`; an application can add it without touching
  the library, by inheriting from `Ph4Texts`.
- Each new component with its own texts follows the convention in [components.md](../components.md#10-internal-texts-and-localization)
  and adds its keys to both resources (a test checks that all the keys exist in both with the same placeholders).
