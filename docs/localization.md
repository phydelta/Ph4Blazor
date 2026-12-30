# Localization

The texts the components render themselves (accessible names, hidden texts, default titles and buttons, formats and
validation messages) come from resources according to `CultureInfo.CurrentUICulture`. The library ships **English** (the
default, the neutral culture) and **Spanish**. Decision in [ADR-007](decisions/ADR-007-localization.md) (issue #74) and
[ADR-016](decisions/ADR-016-english-neutral-language.md) (English as the neutral language since 1.2.0, #130).

## Summary

- Nothing needs to be registered: `AddPh4Blazor()` already registers `IPh4Texts` (and even if it did not, the components
  would use `Ph4Texts.Default`).
- The language is decided by the application's **culture**: `es`, `es-ES`, `es-MX`… → Spanish; any other (including the
  invariant culture) → English.
- A text parameter (`CloseLabel`, `AriaLabel`, `Title`…) still takes precedence over the localized text on that instance.
  Without a value (`null`), the localized one is used; for optional texts, `""` removes it.
- The dates and numbers a component formats (`NotificationItem.Timestamp`, the "{0} of {1}" texts) use
  `CultureInfo.CurrentCulture`.
- To render **only part** of the page in another culture, wrap it in [`Ph4Culture`](#local-culture-ph4culture).

## Setting the culture in each render mode

| Mode | Who sets the culture |
|---|---|
| Static SSR, prerendering, Interactive Server | The server, per request: `UseRequestLocalization`. The Server circuit takes the one from the connection that opens it: it stores the culture in the `.AspNetCore.Culture` cookie so it matches the prerender. |
| WebAssembly (and the WebAssembly phase of Auto) | The client's `Program.cs`, **before** `RunAsync`: Blazor then loads the satellite assemblies (`es/Phydelta.Ph4Blazor.resources.dll`) for that culture. |

### Server

```csharp
// Program.cs (server), before MapRazorComponents.
app.UseRequestLocalization(o =>
{
    string[] culturas = ["es", "en"];
    o.SetDefaultCulture(culturas[0]).AddSupportedCultures(culturas).AddSupportedUICultures(culturas);
});
```

By default, `UseRequestLocalization` looks at `?culture=`, the `.AspNetCore.Culture` cookie and the `Accept-Language`
header (the **browser language**). For a selector, store the cookie and reload:

```csharp
app.MapGet("/idioma/{cultura}", (string cultura, string? volver, HttpContext ctx) =>
{
    ctx.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(cultura)));
    return Results.LocalRedirect(volver ?? "/");   // first check that the culture is supported and that volver is a local path
});
```

With Interactive Server (or Auto), the circuit's connection does not always carry `Accept-Language`: without the cookie,
the circuit would start with the default culture even though the prerender came out in the browser's language. If the
request does not carry the cookie, store it (as a session cookie, so the browser's language is followed the next time)
after `UseRequestLocalization`:

```csharp
app.Use((ctx, next) =>
{
    if (!ctx.Request.Cookies.ContainsKey(CookieRequestCultureProvider.DefaultCookieName))
    {
        ctx.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture)));
    }
    return next(ctx);
});
```

Write the language into the document, for the client and for screen readers:

```razor
@* App.razor *@
<html lang="@CultureInfo.CurrentUICulture.TwoLetterISOLanguageName">
```

### WebAssembly

The browser's culture is not applied to .NET on its own: set it before starting. With prerendering, the simplest option is
to read the one the server chose in `<html lang>` (so that prerendering and interactive match):

```csharp
// Program.cs (client)
var host = builder.Build();
var js = (IJSInProcessRuntime)host.Services.GetRequiredService<IJSRuntime>();
var cultura = CultureInfo.GetCultureInfo(js.Invoke<string?>("document.documentElement.getAttribute", "lang") ?? "es");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;
await host.RunAsync();
```

```xml
<!-- Client .csproj: globalization data for all cultures (the language is chosen at run time). -->
<BlazorWebAssemblyLoadAllGlobalizationData>true</BlazorWebAssemblyLoadAllGlobalizationData>
```

- Set **both** (`Culture` and `UICulture`): Blazor loads the satellites according to `CurrentCulture`.
- Changing the language requires **reloading** (the satellites are loaded at startup). With `InvariantGlobalization`
  only English is available.
- WebAssembly without a server: read the culture from `localStorage` or `navigator.language` with the same pattern.

The demo follows this pattern (#81): it starts in the browser's language (English if it is not one of its own), and the
language selector in the top bar stores another one in the cookie (`samples/Phydelta.Ph4Blazor.Demo/Idiomas/IdiomaEndpoints.cs`);
the client reads `<html lang>` in `Phydelta.Ph4Blazor.Demo.Client.lib.module.js` and `Program.cs`. It also shows both
languages at once on the `/localizacion` page, with [`Ph4Culture`](#local-culture-ph4culture) for the components and
[its own resources](#application-specific-texts) for the rest.

## Local culture (`Ph4Culture`)

`Ph4Culture` changes the culture of the Ph4Blazor components **from inside it**: internal texts, composite formats, dates
and numbers, and the validation messages of the authentication forms. It does not change the thread's culture or the
application's own content. Outside it, everything follows the current culture.

```razor
<Ph4Culture Culture="en">
    <Pagination TotalPages="10" @bind-CurrentPage="pagina" />   @* "Previous page", "Page 3"… *@
    <NotificationDropdown Items="avisos" />                      @* "Notifications", "Saturday, August 7, 2021" *@
    <SignInForm Model="Input" OnValidSubmit="Entrar" />          @* "Sign in", "Enter your email." *@
</Ph4Culture>
```

- `Culture` is the name (`"en"`, `"en-US"`…); `CultureInfo` accepts a `CultureInfo` and takes precedence. Without either,
  the inside follows the culture of the outside. They can be nested: the innermost one wins.
- A component's text parameter (`CloseLabel`…) still takes precedence over the localized text.
- **Render modes**: it works in all of them. It is a cascading value, so it has to be inside the `@rendermode` boundary
  (like any cascade). In Static SSR it chooses the culture from the request; for a switch without JS, use links with a URL
  parameter:

  ```razor
  <a href="@Navigation.GetUriWithQueryParameter("idioma", "en")">EN</a>
  <Ph4Culture Culture="@(Idioma == "en" ? "en" : "es")">…</Ph4Culture>

  @code {
      [SupplyParameterFromQuery(Name = "idioma")] public string? Idioma { get; set; }
  }
  ```

  With interactivity the link does not reload: the router re-renders the page with the new parameter. Validation messages
  that are already shown are updated at the next validation.
- **WebAssembly**: the runtime only loads, at startup, the satellite assemblies of the application's culture. If a
  `Ph4Culture` asks for another culture that has a satellite (`es` in an application in `en`, or the other way round if
  the application is in `es` and wants a third language of the library), load them all with a
  [JavaScript initializer](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/startup?view=aspnetcore-11.0#javascript-initializers)
  (`wwwroot/{Ensamblado}.lib.module.js` in the client project; it is a file, and it is valid under a strict [CSP](csp.md)):

  ```js
  export function beforeWebStart(options) {
    const webAssembly = options.webAssembly ?? (options.webAssembly = {});
    const anterior = webAssembly.configureRuntime;
    webAssembly.configureRuntime = builder => {
      anterior?.(builder);
      builder.withConfig({ loadAllSatelliteResources: true });
    };
  }
  ```

  Without it, inside the `Ph4Culture` the texts fall back to English in WebAssembly (the date formats do change, with
  `<BlazorWebAssemblyLoadAllGlobalizationData>`). Server and Static SSR need nothing.
- A custom implementation of `IPh4Texts` receives the culture in `Get(key, culture)`. If it only implements `Get(key)`, the
  interface's default implementation calls it with `CurrentUICulture` changed during the call (this works for those that
  read the current culture, such as an `IStringLocalizer`).
- In a custom component that inherits from `Ph4ComponentBase`, `Culture` and `UICulture` give the effective culture (that of
  the `Ph4Culture` or the current one) to format its own content.

The demo uses it on `/localizacion` (`samples/Phydelta.Ph4Blazor.Demo.Client/Pages/Localizacion.razor`): an ES/EN switch
with `?idioma=en` that changes that whole page (the application's own texts come from `Localizacion.resx`/`.es.resx` in
the same culture), and a side-by-side view, es | en. The initializer is in
`samples/Phydelta.Ph4Blazor.Demo.Client/wwwroot/Phydelta.Ph4Blazor.Demo.Client.lib.module.js`.

## Changing texts or adding a language

### From the application (without touching the library)

Inherit from `Ph4Texts`, return your texts and delegate the rest to `base`:

```csharp
public sealed class MisTextos : Ph4Texts
{
    private static readonly Dictionary<string, string> Frances = new()
    {
        [Ph4TextKeys.Close] = "Fermer",
        [Ph4TextKeys.Previous] = "Précédent",
        // …the rest of the Ph4TextKeys keys
    };

    public override string Get(string key, CultureInfo culture) =>
        culture.TwoLetterISOLanguageName == "fr" && Frances.TryGetValue(key, out var texto)
            ? texto
            : base.Get(key, culture);
}

builder.Services.AddPh4Blazor().UseTexts<MisTextos>();   // in both Program.cs files
```

With the texts in the application's resources, implement `IPh4Texts` on top of its `IStringLocalizer` (`localizer[key]`,
and if `ResourceNotFound`, `Ph4Texts.Default.Get(key)`). The implementation is registered as a singleton: stateless, and
without storing the culture (each circuit has its own).

The validation messages of the authentication models (`Ph4ValidationMessages`) always come from the library's resources:
for others, use a custom model.

### In the library

1. Copy `src/Phydelta.Ph4Blazor/Localization/Ph4Texts.resx` (English) as `Ph4Texts.{cultura}.resx` (`fr`, `pt-BR`…).
2. Translate each `<value>` without changing the `name` values or the `{0}`/`{1}` placeholders.
3. Add the culture to the tests in `tests/Phydelta.Ph4Blazor.Tests/Localization` (all the keys exist in every resource,
   with the same placeholders).

The package includes the new satellite (`{cultura}/Phydelta.Ph4Blazor.resources.dll`) with no further changes.

## Application-specific texts

The application's texts (titles, explanations, menus, sample data) do not belong to the library: they go in the
application's resources. The demo follows [ADR-018](decisions/ADR-018-application-texts.md) (#82), which also serves as a
guide for an application:

- **One `.resx` per page or component**, next to its `.razor`: `Pagina.resx` in English (neutral,
  `<NeutralLanguage>en</NeutralLanguage>`) and `Pagina.es.resx`. Shared texts go in a `.resx` with an empty marker class
  (`Layout/TextosDeLaBarraSuperior.cs`). `AddLocalization()` in both `Program.cs` files.
- **Keys** that identify the text (`Titulo`, `AlertaDescripcion`), not the text itself. No visible text literals in the
  `.razor`; proper names, language names ("Español", "English") and example code are not translated.
- **`TextosLocales`** (`samples/Phydelta.Ph4Blazor.Demo.Client/Textos/`) on top of `IStringLocalizer<T>`, named `T`:

  ```razor
  @inject IStringLocalizer<MiPagina> Localizador

  <h1>@T["Titulo"]</h1>
  <p>@T.Html("Introduccion", RendererInfo.Name)</p>   @* resource markup, encoded arguments *@
  <span>@T["Total", importe]</span>                    @* formats with the culture *@
  <span>@T.Plural("SinLeer", pendientes)</span>        @* keys SinLeer.One and SinLeer.Other *@

  @code {
      [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? CulturaLocal { get; set; }
      private TextosLocales T => new(Localizador, CulturaLocal);
  }
  ```

  Without a culture it uses the thread's; with that of a `Ph4Culture`, it sets it only during the call (`IStringLocalizer`
  does not know about the cascade). A page that contains its own `Ph4Culture` passes it the culture it chooses.
- **Markup**: only with `T.Html`, and only `code`, `strong`, `em`, `a` and `kbd`, balanced and the same in every language.
  User data always goes as an argument (it gets encoded), never in the resource.
- **Sample data** with the text's key, translated when rendered (`DemoBarraSuperior.Traducir`).
- **Tests**: `tests/Phydelta.Ph4Blazor.Demo.Tests/Texts/DemoResourcesTests.cs` checks that all the resources have the
  same keys, placeholders and markup in every language, and that the keys used by the `.razor` files exist.

## Components with internal texts

The keys (and their English and Spanish text) are in `Ph4TextKeys`.

| Family | Components and parameters |
|---|---|
| Close buttons | `CloseButton.AriaLabel`; `CloseLabel` of `Alert`, `ModalHeader`, `OffcanvasHeader`, `Toast`, `Lightbox` and `HotkeysHelp`; `SettingsPanel.CloseLabel` |
| Navigation | `Breadcrumb.AriaLabel`; `Pagination` (`AriaLabel`, `PreviousLabel`, `NextLabel`, `FirstLabel`, `LastLabel`, `PageLabel`); `DropdownToggle.SplitLabel` |
| Content | `Carousel` (`AriaLabel`, `PreviousLabel`, `NextLabel`, `PauseLabel`, `PlayLabel`, `IndicatorLabelFormat`, `SlideLabelFormat`, `aria-roledescription`); `Lightbox` (`Title`, `SlideLabelFormat`, `PreviousLabel`, `NextLabel`); `Spinner.Label`; `Avatar` (status); `AvatarGroup.MoreLabel`; `SplitPane.SeparatorLabel` |
| Shortcuts | `HotkeysHelp` (`Title`, `HotkeyDescription`, `EmptyText`, `DescriptionHeader`, `KeysHeader`) |
| Confirmation | `ConfirmOptions` (`Title`, `ConfirmText`, `CancelText`, `TypedTextLabel`, `CloseLabel`); `ConfirmOptions.Culture` opens the dialog in another culture (it is rendered in the `ModalHost`, outside the page's `Ph4Culture`s) |
| Theme | `ThemeToggle` (`Label`, `SlimLightText`, `SlimDarkText`); `InputColorScheme` (`Label`, `LightText`, `DarkText`, `AutoText`); `SettingsPanel` (`Title`, `Subtitle`, `CloseLabel`, `ToggleLabel` and the `*Text` of each block and option) |
| Layout and top bar | `NavbarVertical` (`AriaLabel`, `CollapseText`); `NavbarTop` (`AriaLabel`, `MoreText`); `NavbarTopMenu.MoreText`; `NavbarToggler.AriaLabel`; `NotificationDropdown` (`Title`, `AriaLabel`, `UnreadText`, `MarkAllText`, `MarkAsReadText`, `MarkAsUnreadText`, `ActionsLabel`, `EmptyText`, `HistoryText`; time and date of `NotificationItem.Timestamp`); `SearchBox` (`Placeholder`, `AriaLabel`, `ClearLabel`, `SearchingText`, `NoResultsText`, `CountText`); `UserDropdown` (`AriaLabel` with the name, `SignOutText`); `AppLauncher.AriaLabel` |
| Authentication | `Title`, `Subtitle` and `SubmitText` of each form; `DividerText`; labels and sample texts of `SignInForm`, `SignUpForm`, `ForgotPasswordForm`, `ResetPasswordForm`, `TwoFactorForm` (also the name of each checkbox) and `LockScreenForm` (`Greeting`); `SignOutForm`; `InputPassword.ToggleLabel`; validation messages of the models |
| Forms | `InputQuantity.DecreaseLabel`/`IncreaseLabel`; invalid-number message of `FormNumber`, `InputQuantity` and `FormRange` (`ParsingErrorMessage`, `{0}` = `DisplayName` or the field name); `Select`/`MultiSelect`: `SelectNoResults`, `SelectNoChoices`, `SelectSearching`, `SelectMinLength`, `SelectCreate`, `SelectMaxItems`, `SelectRemoveItem`, `SelectClear` and `ValidationSelect` (parameters `NoResultsText`, `NoChoicesText`, `SearchingText`, `ClearLabel`, `RemoveLabel`) |
| Wizard | `Wizard` (`PreviousText`, `NextText`, `FinishText`, `SkipText`, `OptionalText`, `AriaLabel`; accessible name of each step "Step {0} of {1}: {2}" with ", completed"/", optional"); `WizardResetButton` (default text) |
| Errors | `ErrorPage` (title and text per code, `HomeText`) |
| Diffs | `DiffView` (region name, default column titles, "Added"/"Deleted" hidden, summary, "No changes", collapsed spans, view buttons); `MergeView` (region name, Base/Left/Right titles, "Conflict {0} of {1}", "Use {0}", "Use both", conflict status, "Result"). `Diff*` and `Merge*` keys; the titles are changed with `DiffVersion.Title` and the region name with `aria-label` |
| Tables | `DataTable` (#31): `SearchLabel`, `SearchPlaceholder`, `SelectAllLabel`, `EmptyText`, `NoMatchesText`; summary "{0} to {1} of {2} items", "View all"/"View less", "Select row {0}" (with `ItemLabel`), "{0} selected", "Filter by {0}" and "Loading...". `ThemedQuickGrid`/`ThemedPaginator` (#88, `Integrations.QuickGrid`) reuse `DataTableEmpty` and `DataTableInfo` and add "Column options" and "{0} column options" (`QuickGridColumnOptions*`) |
| Code editor | `CodeEditor` (#68, `Integrations.CodeEditor`): the CodeMirror 6 phrases (search and replace, "Go to line", "Diagnostics"/"No diagnostics", "Completions", folding, "Selection deleted"…) with the `CodeEditor*` keys (in English, CodeMirror's originals); `Placeholder` and `AriaLabel` belong to the consumer |
| Command palette | `CommandPalette` (#105): `AriaLabel`, `Placeholder`, `SearchingText`, `NoResultsText`, `RecentTitle`, `HotkeyDescription` and the hidden total notice (`CountText`: "1 result", "{0} results"). `CommandPalette*` keys |
| Link preview | `LinkPreview` (#107): `LoadingText` (indicator with `ShowLoading`, key `LinkPreviewLoading`), `PanelLabel` (name of the panel with `Interactive`, key `LinkPreviewLabel`) |
| Zoomable viewer | `ZoomPanViewer` (#108): `Label`, `ToolbarLabel`, `ZoomInLabel`, `ZoomOutLabel`, `FitLabel`, `ActualSizeLabel`, `FullscreenLabel` and the hidden help with the keys (`ZoomPanViewerHint`, only through `IPh4Texts`); the zoom level ("50 %") with the culture's percentage format |
| Apps (#42) | `Kanban.AriaLabel` ("Board") and the hidden counter "Cards: {0}"; `ChatConversationList.AriaLabel`, `ChatThread.AriaLabel`, "Unread messages: {0}" of `ChatConversation`; `ChatComposer` (`Placeholder`, `AriaLabel`, `SendLabel`, `EmojiLabel`); `EmojiPicker` (`Label` and the titles of the eight categories of `EmojiCatalog`); `EmailList` (`AriaLabel`, `EmptyText`, `SelectAllLabel`, `StarLabel`, `UnreadText`, `AttachmentsText` and "Select the message from {0}: {1}"); `EmailView` (`ToText`, `AttachmentsText`); `FileManager` (`AriaLabel`, `ViewLabel`, `GridViewLabel`, `ListViewLabel`, `SelectAllLabel`, `EmptyText`, the headers Name/Size/Modified, "Folder" and "Select {0}"). `Kanban*`, `Chat*`, `EmojiPicker*`, `Email*` and `FileManager*` keys; times and dates follow the culture, and sizes show their numbers ("2.4 MB") |
| Gantt chart | `GanttChart` (#152, `Integrations.Gantt`): `AriaLabel` ("Gantt chart"), `ToolbarLabel`, `TodayText` ("Today"), the group "Time scale" and its buttons ("Days", "Weeks", "Months", "Quarters", "Years"), the headers `TaskNameText`, `StartText`, `DurationText` (and in Static SSR `EndText`, `ProgressText`, `StaticText` and "No tasks"). DHTMLX sets the month and unit names in the language of the texts' culture (or `Locale`): 32 languages, English if it does not have the one requested |

No internal texts: `Lightbox.CounterFormat` (`«{0} / {1}»`), `Pagination.EllipsisText` (`…`), the separators of
`KeyboardShortcut` and the key labels (`Ctrl`, `Esc`, `↑`), which are the same in every language.
