# How to add a component

Short guide to writing `Phydelta.Ph4Blazor` components that respect the class contract
([ADR-001](decisions/ADR-001-class-contract.md)) and the render modes
([ADR-002](decisions/ADR-002-render-modes.md)).

## 1. Inherit from `Ph4ComponentBase`

`Ph4ComponentBase` provides the common parameters and the class provider:

| Member | Use |
|---|---|
| `Id` | `id` of the root element. |
| `Class` | Consumer classes: they are **added** to the component's own. |
| `Style` | Consumer style: it is combined and **takes precedence** over the component's. |
| `AdditionalAttributes` | The rest of the attributes (`aria-*`, `data-*`, `title`…), `CaptureUnmatchedValues`. |
| `StyleProvider` | `IStyleProvider` of the theme, registered in DI. |
| `CombineClass(...)` / `CombineStyle(...)` | Combine what is generated with `Class` / `Style`. |

## 2. Request the classes from the `IStyleProvider`

No Bootstrap class literals or loose theme classes in the component: the theme decides.

```razor
@inherits Ph4ComponentBase

<button @attributes="AdditionalAttributes" type="button" id="@Id"
        class="@CombineClass(StyleProvider.Button(Variant, Color, Size))"
        style="@CombineStyle((string?)null)">
  @ChildContent
</button>

@code {
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public ButtonVariant Variant { get; set; }
    [Parameter] public Color Color { get; set; } = Color.Primary;
    [Parameter] public Size Size { get; set; }
}
```

- `@attributes="AdditionalAttributes"` goes **before** the component's own attributes: if the consumer passes
  `type`, the component's wins; `class` and `style` never reach `AdditionalAttributes` because the `Class` and
  `Style` parameters capture them.
- For conditional classes that belong to the component itself (state, not theme), use `CssBuilder`:

  ```csharp
  private string? Clases => CombineClass(new CssBuilder(StyleProvider.Button(Variant, Color, Size))
      .AddClass("active", Active)
      .AddClass("disabled", Disabled));
  ```

- Bootstrap **state** classes that do not depend on the theme (`active`, `disabled`, `fade`, `show`) are written in
  the component with `CssBuilder`; everything else (including utilities such as `visually-hidden`, `rounded-pill` or
  `me-1`) comes from the provider.
- If an own parameter emits an attribute that the consumer could also pass in `AdditionalAttributes` (`aria-label`,
  `tabindex`…), use `GetAdditionalAttribute(...)` as a fallback: an attribute with a `null` value written after
  `@attributes` **removes** the consumer's one.
- `StyleBuilder` does the same with the `style` attribute (`AddStyle("width", $"{Ancho}px", Ancho > 0)`).

## 3. If the component needs new classes, extend the provider

1. Add a **semantic** method to `IStyleProvider` (`Alert(variant, color, dismissible)`, not `AlertClass(string)`),
   with XML documentation. **Since 1.0, with a default implementation** (*default interface method*) that returns
   the same as `Bootstrap5StyleProvider` (or builds it with other members): this way providers that implement the
   interface directly do not break. Removing a member or changing its signature is only allowed in a major version.
   An optional package extends the contract with its own derived interface (like `IQuickGridStyleProvider` in
   `Integrations.QuickGrid`, which its components use if the registered provider implements it and, if not, their
   default values).
2. Implement it as `virtual` in `Bootstrap5StyleProvider`, using the Bootstrap 5.3 vocabulary.
3. If Bootstrap has no equivalent, decide its fallback or cover it in `ph4blazor-compat.css` with a neutral `p4b-*`
   class (such as `p4b-badge-soft`). The list of extensions is part of the contract: adding one is an
   API change (CHANGELOG).
4. Tests for the method in `Bootstrap5StyleProviderTests` (and in the theme's tests if it overrides it).
5. **No own `style` attributes** (strict CSP, [csp.md](csp.md)): a fixed value or one from a small set is a provider
   class; what the browser calculates is done with CSSOM from the component's JS.
6. **The core has no CSS** (no `.razor.css` either; ADR-001). If a component needs rules that are not in
   Bootstrap or in the theme's sheet (for example, the fallback of the accordion to `<details>`), create an own class
   with the `p4b-` prefix, which comes from a provider method (`AccordionSummary()` →
   `accordion-header p4b-accordion-summary`), and write the rules in
   `ph4blazor-compat.css` (Bootstrap theme, `--bs-*` variables), with logical properties. The tests
   `BootstrapThemeResourcesTests` check that they are defined.
7. **Theme variables outside the themes.** If the CSS of a package that is not a theme (charts, integrations) or of
   the demo needs a theme variable, use `var(--p4b-theme-x, var(--bs-x))`, never the theme's own variable by its name (see [theme.md](theme.md#css-variables)).

Providers are registered as **singletons**: stateless and thread-safe.

## 4. API names (#124)

Conventions so that the same concept has the same name in all components:

- **Visibility.** Dialogs (`Modal`, `Offcanvas`, `Toast`, `CommandPalette`, `Lightbox`…): `Visible`/`VisibleChanged`,
  `IsVisible`, `ShowAsync`/`HideAsync`. Popups (`Dropdown`, `Tooltip`, `Select`, `DatePicker`, `LinkPreview`…):
  `Open`/`OpenChanged`, `IsOpen`, `OpenAsync`/`CloseAsync`. `ToggleAsync` in both.
- **Slots.** `X` is text and `XContent` is the `RenderFragment` that replaces it (`Title`/`TitleContent`,
  `HeaderContent`, `FooterContent`). Exception: `Icon` is always a `RenderFragment`. The regions of a layout
  (`Ph4Layout.TopNav`/`Footer`, `NavbarTop.Search`) have no suffix.
- **Items of a list.** `ItemText`, `ItemValue`, `ItemDisabled`, `ItemGroup`, `ItemChildren`; remote search `Search`,
  local filter `Filter`; paged sources `ItemsProvider`.
- **Accessible name** in `AriaLabel`; `Label` is the visible label.
- **Others.** `Animated` (bool), `Dismissible` (close button), `Clearable` (button that clears the value) with its
  `ClearLabel`, `Debounce` (`TimeSpan`), `Alignment`, events with the `On` prefix (`OnHidden`, `OnDateSelected`),
  registration with `Use*` (`UseNavMenu`, `UseThemeCookie`).

A rename in a minor version keeps the old name as an alias
`[Obsolete("Use X. This alias will be removed in N.0.")]` (N, the next major version) with `[EditorBrowsable(Never)]`,
which forwards to the new one (`ObsoleteAliasesTests` checks the format of the message and that none from an
already published major version remains). Version 2.0 removed those of 1.x (#131). It cannot be used for changes
that only affect capitalization (`Autohide` → `AutoHide`): Blazor does not allow two parameters with the same name
that differ only in case. The package validation (`EnablePackageValidation` in `src/Directory.Build.props`) fails when
packing if something public is removed or changed with respect to the baseline (`PackageValidationBaselineVersion`;
there is none while a major version is being prepared).

## 4b. Common enums

`Color`, `Size`, `ButtonVariant`, `BadgeVariant`, `AlertVariant`, `SpinnerType`, `PlaceholderSize`,
`PlaceholderAnimation`, `Breakpoint` and `Placement` (namespace `Phydelta.Ph4Blazor`). Their translation into classes
is in `StyleTokens` (`Color.Primary.ToCssName()` → `primary`, `Breakpoint.Large.ToInfix()` → `-lg`), without
reflection so that it is safe with trimming/AOT. Use component-specific enums of your own (for example `ButtonType`
or avatar sizes) when the common ones do not fit.

For a dropdown whose trigger is not a Bootstrap button (the icons of the top bar, the "…" of a card), use
`DropdownToggle.Appearance` (`DropdownToggleAppearance.Button`, `NavLink` or `Bare`) instead of removing classes with
`Class`: the provider gives the base class with `DropdownToggleButton(appearance, …)`.

### Top bar widgets

A widget designed for the top bar icons (`NotificationDropdown`, `UserDropdown`, `AppLauncher`, `ThemeToggle`)
receives the `NavbarIcons` that contains it through cascading: with it, it wraps itself in its
`<li class="nav-item">` and adopts the narrow variant (`NavbarIcons.IsSlim`, which follows the shape of the bar in
`ThemeSettings`); outside it, it is rendered on its own. Also expose `bool? Slim` to force it. If it is a dropdown,
offer an `Href` for Static SSR (the trigger becomes a link to a page with the same content) and, if the content can
grow, use `NavbarDropdownScroll()` (maximum height and its own scrolling).

## 5. Render modes

Rule: **every component works in Static SSR, Server, WebAssembly and Auto, with and without prerendering, and in
Static SSR it does not leave controls that look usable but do nothing.** Details, the compatibility table and the
pattern for boundaries are in [render-modes.md](render-modes.md).

- Do not set `@rendermode` in the library: the app decides it.
- If an `EventCallback`/`@onclick` has no alternative without events (link, form, `<details>`), in Static SSR disable
  or hide the control with **`IsStaticRendering`** (from `Ph4ComponentBase`). Do not degrade by
  `RendererInfo.IsInteractive`: during prerendering it is `false` and the markup would change when the app starts
  (flicker). `IsPrerendering` exists for rare cases; JS always goes in `OnAfterRenderAsync(firstRender)`.

  ```csharp
  // In Static SSR an OnClick would never fire.
  private bool IsDisabled => Disabled || (OnClick.HasDelegate && IsStaticRendering);
  ```

- JS only when it is essential (ADR-003), with co-located `.razor.js` modules and release in `DisposeAsync` (catching
  `JSDisconnectedException`); for popups, the shared support module (section 7).
- Browser events that Blazor does not declare (`@ontransitionend`) are added with `[EventHandler]` in
  `Phydelta.Ph4Blazor.Events.EventHandlers`. The Razor compiler only recognizes them in a class named
  `EventHandlers` and with its namespace imported; with another name it compiles without a warning but the event is
  not bound. That is why it lives in `Phydelta.Ph4Blazor.Events` (imported only in the library's `_Imports.razor`)
  and does not clash with `Microsoft.AspNetCore.Components.Web.EventHandlers` in apps.
- No `HttpContext` nor server-only services: the library runs in WebAssembly.
- Document in `<remarks>` what it does in Static SSR and add the row to the table in `render-modes.md` and to the
  demo's table (`Pages/Guia/Compatibilidad.cs`).
- Full checklist for the PR: [render-modes.md › Checklist](render-modes.md#checklist-for-new-components).

## 6. Tests and demo

- A file `<Componente>Tests.cs` inheriting from `Ph4BlazorTestContext`, with at least: combination of `Class`
  (`ShouldHaveClasses` + `ShouldHaveNoDuplicateClasses`), `AdditionalAttributes` and accessibility (`ShouldHaveAria`,
  `ShouldHaveRole`). See [workflow](workflow.md#tests).
- If the component degrades in Static SSR: tests with `UsarStaticSsr()` and with `UsarPrerender()` +
  `ps.SetAssignedRenderMode(RenderMode.InteractiveServer)` (the context renders as interactive by default).
- Example page in the demo **without `@rendermode`** (the mode is chosen by the selector above the page); the tests in
  `tests/Phydelta.Ph4Blazor.Demo.Tests` walk through it on their own in all modes.
- All the texts of that page in resources, in English (`Pagina.resx`) and Spanish (`Pagina.es.resx`), with
  `TextosLocales` (ADR-018, [localization](localization.md#application-specific-texts)): no visible literal in the
  `.razor`. The tests in `Demo.Tests/Texts` and `Http/UntranslatedTextsHttpTests` check it in both languages.
- Living documentation (#38, `samples/Phydelta.Ph4Blazor.Demo.Client/Documentacion`):
  - Each `<Ejemplo>` carries its code in `Codigo`, which is shown with a copy button. The code is a **constant
    `Codigo*`** of the page (`private const string CodigoX = """…""";`, in English and not translated): the test
    `Documentation/DemoSnippetsTests` reads the markup of all of them and fails if it cites a component that does
    not exist or a PascalCase attribute that is not a parameter (the directives `@ref`, `@key`… and the lowercase HTML
    attributes of a component with `CaptureUnmatchedValues` are allowed). For loose code, `<BloqueDeCodigo Codigo="@CodigoX" />`.
  - The snippet is copied as is: it reproduces what the example renders, compiles (the `@` in the text as `@@`, without
    field initializers that read other instance fields, everything used is declared) and is in English, including the
    data and the identifiers (it does not copy the Spanish names from the demo). If it joins several files, it separates
    them with comments (`// Program.cs`, `@* MyPage.razor *@`). It is checked by `Documentation/CopyableSnippetsTests`,
    and `DocumentationCoverageTests` checks that every `<Ejemplo>` has its constant, that there is no hand-written
    `<pre><code>` in the markup and that every public component has its table.
  - At the end of the page, `<TablaDeParametros Tipo="typeof(MiComponente)" />` for each public component (a generic,
    open one: `typeof(DataTable<>)`): parameters by reflection with their type, default value and the `<summary>` of the
    XML documentation, which the demo carries embedded (target `IncrustarDocumentacionXml` of the `.csproj`). The
    common ones of `Ph4ComponentBase` go in a note. `DocumentacionXmlTests` checks that all the library's parameters
    have a description (also those of `<inheritdoc/>`).

## 7. JS support module (popups)

The popups (Dropdown and, later, Tooltip, Popover, Modal, Offcanvas) share an ES module,
`src/Phydelta.Ph4Blazor/wwwroot/js/overlay.js` (`_content/Phydelta.Ph4Blazor/js/overlay.js`), which does what the
browser requires (ADR-003): positioning with **Floating UI** (a versioned copy in `wwwroot/vendor/floating-ui/`, updated
with `node scripts/actualizar-floating-ui.mjs`; licenses in `THIRD-PARTY-NOTICES.md`), closing with Escape/click
outside/focus outside, navigation with arrow keys, opening on pointer hover, *focus trap*, scroll locking and
`ResizeObserver`. It does not create or remove nodes: only position styles and event listeners.

From C# it is used with the internal classes of `Phydelta.Ph4Blazor.Interop`:

| Type | Use |
|---|---|
| `OverlayJsModule` | One instance per component (`new OverlayJsModule(JS)`); it imports the module the first time it is needed. `PositionAsync`, `DismissAsync`, `NavigateAsync`, `HoverAsync`, `TrapFocusAsync`, `LockScrollAsync`, `ObserveResizeAsync`; `AnnotateAsync` (ARIA attributes on the element that opens a tooltip/popover, #16). `PositionAsync` accepts the arrow (`arrow` middleware). |
| `OverlayJsHandle` | What each method returns: `DisposeAsync()` removes the behavior (`UpdateAsync` in the positioning one). |
| `FloatingOptions` | Side (`Placement`, logical: respects RTL), alignment, `AlignmentProperty` (`--bs-position`), `Offset`, `Flip`, `Shift`, `Padding`, `Fixed`. |
| `OverlayCallbacks` | `[JSInvokable]` target of the notifications (`Dismissed`, `Hovered`, `Resized`), in a `DotNetObjectReference` per component. |

Rules (see `Dropdown.razor.cs` as an example; render modes in [render-modes.md](render-modes.md)):

- **Only with interactivity**: call the methods from `OnAfterRenderAsync` or from events, **never** during prerendering
  or in Static SSR. Guard `OnAfterRenderAsync` with `RendererInfo.IsInteractive` (the server does not call it without
  interactivity, but bUnit does). If there is still no JS or the circuit has closed, the methods return `null` instead
  of throwing: no `try/catch` is needed.
- **Deferred loading**: do not import the module until the popup opens (a closed component loads no JS and its tests
  do not need to declare anything).
- **WebAssembly**: `OverlayJsModule.ModulePath` (`./_content/Phydelta.Ph4Blazor/js/overlay.js`) is relative to the
  `<base href>` and the package serves it as a static resource, so it resolves the same way in Server and in
  WebAssembly, with and without prerendering (the Dropdown E2E tests check it).
- **Static SSR without dead controls**: the popup cannot open; the control that opens it is rendered **disabled** with
  `IsStaticRendering`, unless it has an alternative without events (in the Dropdown, `DropdownToggle Href` is a normal
  link). No `aria-haspopup`/`aria-expanded` if there is nothing to expand.
- **Prerender = interactive**: do not change the markup based on `IsPrerendering`; while the JS arrives, the popup
  should already look well placed with CSS (in the Dropdown, `data-bs-popper="static"`).
- Notifications come from JS: enter with `InvokeAsync(...)` before touching the state.
- **`[JSInvokable]` members are not public API**: the `DotNetObjectReference` is created over a non-public target
  object (`OverlayCallbacks`, or a nested `internal sealed class JsCallbacks(Componente owner)` whose public
  `[JSInvokable]` methods forward to `internal` methods of the component), never over the component or service itself.
  The tests call the `internal` methods directly.
- **Release**: release the handles when closing and, in `DisposeAsync`, the handles, the `OverlayJsModule` and the
  `DotNetObjectReference`. Everything tolerates `JSDisconnectedException` and `TaskCanceledException` (circuit closed or
  closing). If the component is disposed while waiting for the browser, also release the handle that arrives late
  (`KeepAsync` in the Dropdown).
- Tests: `JSInterop.SetupModule(OverlayJsModule.ModulePath)`, `SetupModule("<function>", _ => true)` for each handle
  with its `SetupVoid("dispose")`, and the callbacks are invoked with the `DotNetObjectReference` that JS received
  (`modulo.Invocations["dismiss"][0].Arguments[2]`). In addition, `UsarStaticSsr()` and `UsarPrerender()` +
  `SetAssignedRenderMode` checking `Assert.Empty(JSInterop.Invocations)`, and an E2E case in Server and WebAssembly.
  See `DropdownTests`.

**Overlays (Modal, Offcanvas, Toast, #17).** In addition to the above, `OverlayJsModule` has: `LayerAsync` (function
`layer`: Escape only for the top layer, click on the backdrop and, with `hideFrom`, a notice when the window reaches a
width: reason `OverlayDismissReason.Breakpoint`), `TrapDialogFocusAsync` (*focus trap* that focuses the `[autofocus]`
or the dialog itself and returns focus when closing; with several traps only the last one acts), `ReflowAsync` and
`WaitForTransitionAsync` (they return `false` without JS). The common state machine is
`Components/Overlay/OverlayTransition` (hidden → entering → visible → leaving: `reflow`, `show` class and waiting for
`transitionend`), and `ModalStack` (scoped) gives the `z-index` of stacked modals. Tests:
`Infrastructure/SuperposicionJs` configures all those calls and `TiempoDePrueba` is a controllable `TimeProvider`
(auto-close of `Toast`). See `ModalTests`, `OffcanvasTests` and `ToastTests`.

**Carousel, Scrollspy and Lightbox (#18).** `OverlayJsModule.CarouselAsync` (function `carousel`: keyboard arrows with
RTL, touch gesture with *pointer events* and notices of pointer/focus/`prefers-reduced-motion` to pause the autoplay;
it notifies `OnCarouselNavigate` and `OnCarouselInteraction`) and `ScrollSpyAsync` (function `scrollSpy`:
`IntersectionObserver` over the window or a container, with `offset` and `scroll-margin-top`, optional smooth scrolling;
it notifies `OnScrollspyActivate`; `OverlayJsHandle.UpdateAsync` changes sections and options without reconnecting).
The DOM and the classes (`active`, `carousel-item-next`/`start`…) are still set by the component; the animation reuses
`ReflowAsync` and `WaitForTransitionAsync`. Unlike the popups, the `Carousel` connects its handle on the first
interactive render (keyboard and pointer pause must be ready before it is used), except with `Keyboard`, `Touch` and
autoplay disabled. Tests: `Infrastructure/CarruselJs` configures the two functions (on top of `SuperposicionJs` in
the `Lightbox`) and gives the callbacks and options that JS received. See `CarouselTests`, `ScrollspyTests`,
`LightboxTests` and [ADR-006](decisions/ADR-006-carousels-and-galleries.md).

**Dialogs from code (`ConfirmService`, #72).** A dialog requested from code that returns a result is built on
`ModalService`, not with its own host: the service opens a content component (`ConfirmDialog`:
`ModalHeader`/`ModalBody`/`ModalFooter`) with `ModalService.Show<T>` and translates the `ModalResult`
(`ConfirmAsync` → `bool`). This way it inherits the layout's `ModalHost`, stacking, Escape, the backdrop, the
*focus trap* and cancellation without a host (Static SSR). The initial focus is chosen with `autofocus` in the content
(the modal's *focus trap* looks for it). If a field confirms with Enter, use a `<form @onsubmit>` (implicit submission)
instead of `@onkeydown`: in WebAssembly the dialog closes during the `keydown` and the keystroke would end up on the
button that recovers focus, which would open it again. Tests: `ConfirmServiceTests` (with `SuperposicionJs`).

## 8. SplitPane, keyboard shortcuts and prose (#70, #71, #73)

Three pieces of M3 with their own rules, which serve as a model for similar components:

- **Sizes through CSSOM, never with a generated `style`** (`SplitPane`): the component calculates the state in C#
  (`SplitPaneLayout`: percentages, minimums/maximums in px or %, collapsed panes) and the co-located module
  `SplitPane.razor.js` applies it with `element.style.flexGrow`. This way it works with a strict CSP (`style-src`
  without `'unsafe-inline'`, #75, [csp.md](csp.md)). The module only does what the browser requires: dragging with
  *pointer events* (it tells .NET when released with `OnSeparatorMoved`), `ResizeObserver` (`OnResized`),
  `preventDefault` for the keys of the separator and `localStorage`. The keyboard is handled by C# (`@onkeydown`), so
  it is tested with bUnit. The panes register in the parent through cascading (as `TabPanel` does) and each one, except
  the first, renders the separator that precedes it. Stacking below a breakpoint is CSS only
  (`p4b-split-pane-stack-{bp}` with `!important` to win over the inline `flex-grow`).
- **Service with a shared JS listener** (`HotkeyService`, scoped): a single `keydown` on the document
  (`Hotkey.razor.js`) decides in the browser whether the keystroke is a shortcut (so that the browser's action can be
  canceled right away) and tells .NET with the id. The service imports the module when it registers the first shortcut
  and sends it the full list on every change (`update`). The components (`Hotkey`) register in `OnAfterRenderAsync` with
  `RendererInfo.IsInteractive` and unregister in `DisposeAsync`. Combinations are in `HotkeyCombination` (`Mod` =
  Cmd/Ctrl, labels per system). Tests: `Infrastructure/AtajosJs` configures the module and returns the entries of the
  last `update`.
- **CSS only** (`Prose`): a provider method (`Prose(size, fullWidth)`) and rules with `:where()` in the theme, so that
  the specificity is that of the container class and the content's classes (highlighters, utilities) take precedence.

Internal texts (ARIA labels, help titles, empty text) as `string?` parameters with the localized text used when they are
not passed ([section 10](#10-internal-texts-and-localization)).

## 9. Forms (authentication, #30)

The forms in `Components/Auth` (`SignInForm`, `SignUpForm`…) inherit from `AuthFormBase<TModel>` and are **templates
without authentication logic**: they validate the model (DataAnnotations) and deliver `OnValidSubmit`; signing in,
creating the account or checking the code is done by the app (Identity, OIDC…). For them to work in Static SSR as well:

- `EditForm` with `FormName` (by default `signin`, `signup`…) and `Enhance`; the fields are named `{ModelName}.{Prop}`
  (`ModelName` = `"Input"`, as in the Identity template) and the page receives the model with
  `[SupplyParameterFromForm(FormName = "signin")] private SignInModel? Input { get; set; }` + `Input ??= new()` in
  `OnInitialized` (BL0008: do not initialize the property).
- Models have **a single public constructor**: form binding in Static SSR fails with
  `No converter registered for type …` if there are several (that is why `TwoFactorModel.WithLength(n)` is a method).
- `CustomValidation` instead of `[Compare]`/`[Range]`: these use reflection that trimming (IL2026) does not support.
- IDs `{FormName}-{prop}`, errors in `{id}-error` bound with `aria-describedby` and `aria-invalid`; the `EditContext`
  uses an empty `FieldCssClassProvider` and the `is-invalid`
  class is requested from `IStyleProvider.FormControl(invalid)`.
- Validation checks format only: it does not replace the server-side check (for example, a tampered POST may send
  fewer checkboxes from `TwoFactorForm`).

Full example in `samples/Phydelta.Ph4Blazor.Demo.Client/Pages/Autenticacion` (routes
`/autenticacion/{simple|tarjeta|dividido}/{login|registro|olvido|restablecer|verificacion|bloqueo|cerrar-sesion}`).

**Form controls and validation (#19, #20).** The fields and reusable controls (`FormField`, `FormInput`, `FormSelect`,
`FormCheck`, `InputQuantity`…) and the validation with the theme's classes are in `Components/Forms`; the guide, bases
for new controls (`FormControlBase<TValue>` to wrap an `Input*` from Blazor and `Ph4InputBase<TValue>` for those with
their own markup, such as those of #21–#24) and render modes are in [forms.md](forms.md). The step-by-step form
(`Wizard`, #24) is in `Components/Wizard` and is described in the same guide.

## 10. Internal texts and localization

Every text that the component renders on its own (accessible name, hidden text, default title or button, format, empty
message) comes from the library's resources according to `CultureInfo.CurrentUICulture` or the culture of a
`Ph4Culture` that contains it ([ADR-007](decisions/ADR-007-localization.md), [localization.md](localization.md)).
Never a literal in Spanish.

1. Add the key to `src/Phydelta.Ph4Blazor/Localization/Ph4Texts.resx` (English, neutral language) **and** to
   `Ph4Texts.es.resx` (Spanish), with the same `{0}`/`{1}` placeholders, and the constant to `Ph4TextKeys` (with both
   texts in the `<summary>`), in the block of its family. Reuse the common ones (`Close`, `Previous`, `Next`, `Loading`,
   `More`…).
2. Expose the text as a **`string?` parameter without a default value** and document the key:

   ```csharp
   /// <summary>Accessible name of the close button. Without a value, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
   [Parameter] public string? CloseLabel { get; set; }
   ```

3. Resolve it **at render time** (not in `OnInitialized` nor in the constructor: services are not available there yet)
   with the helpers of `Ph4ComponentBase`:

   ```razor
   <button aria-label="@(CloseLabel ?? GetText(Ph4TextKeys.Close))">…</button>
   <span>@FormatText(Ph4TextKeys.SlideLabel, indice + 1, total)</span>
   ```

   If it is used in several places, a private property (`private string TitleOrDefault => Title ?? GetText(…);`). If the
   text is optional, `""` removes it (`is { Length: > 0 }`). For a `Func<int, string>`, assign the localized delegate in
   the constructor (`PageLabel = p => FormatText(Ph4TextKeys.PaginationPage, p);`): it is evaluated when rendering.
   A component that does not inherit from `Ph4ComponentBase` resolves `IPh4Texts` with `IServiceProvider.GetService`
   and, if there is none, `Ph4Texts.Default`, and receives the culture of `Ph4Culture` with
   `[CascadingParameter(Name = Ph4Culture.CascadingValueName)] CultureInfo?` (see `InputPassword`).
4. Dates and numbers that the component formats: with the `Culture` property of `Ph4ComponentBase` (that of a
   `Ph4Culture` or `CultureInfo.CurrentCulture`): `ToString("D", Culture)`, `string.Format(Culture, …)`. Never
   `CultureInfo.CurrentCulture` directly (it would not respect `Ph4Culture`). Identifiers, `data-*` attributes and CSS:
   with `CultureInfo.InvariantCulture`.
5. Tests: those of the component's class still expect Spanish (the tests' UI culture is `es`); add a case in
   `tests/Phydelta.Ph4Blazor.Tests/Localization/ComponentTextsTests.cs` with `es-ES` and `en-US`
   (`using var _ = new CulturaDePrueba("en-US");`). `Ph4TextsTests` checks that each key is in both resources and
   `Ph4CultureTests` checks that the components respect `Ph4Culture`.

The messages of the exceptions (for the developer) are not localized.

## 11. Visualization (#32)

`Timeline`/`TimelineItem`, `TreeView<TItem>`, `StatCard`, `SectionTitle`, `EmptyState`, `CountUp` and `TypedText`
(folders `Components/Timeline`, `Components/TreeView`, `Components/Widgets` and `Components/Effects`). `IStyleProvider`
methods in the block "Visualization (#32)"; the enumerations `TreeViewSelectionMode` and `StatCardLayout`.

- **Markup only** (`Timeline`, `StatCard`, `SectionTitle`, `EmptyState`): the same in all modes. What depends on position
  (the bar of the last element of the timeline) is resolved by CSS (`.p4b-timeline > :last-child`), not by the
  component, so that it works in Static SSR without the children registering in the parent.
- **Tree with two markups** (`TreeView`): with interactivity, the ARIA *tree* pattern with roving focus and the keyboard
  in C# (`@onkeydown`, tested with bUnit); the co-located module `TreeView.razor.js` only cancels the scrolling of the
  navigation keys. In Static SSR, nested `<details>`/`<summary>` (the browser expands them without JS). The collapsed
  children are not rendered with interactivity. Nodes are identified with `EqualityComparer<TItem>.Default`.
- **Animations in .NET** (`CountUp`, `TypedText`): no JS libraries; an `ITimer` of `TimeProvider` (injected: the tests
  use `TiempoDePrueba`) that is re-armed on each step and released in `DisposeAsync`. Static SSR, prerendering and the
  first interactive render paint the final value (or the first phrase), so there is no flicker; after the first render
  `prefers-reduced-motion` is checked (`js/motion.js`) and only then is it animated. While it runs, the animated text is
  `aria-hidden` and the final value goes in a `visually-hidden` element. Numbers are formatted with `Culture`.
- **CSS**: rules `p4b-timeline*`, `p4b-treeview*`, `p4b-typed-*`… in `ph4blazor-compat.css` (`--bs-*` variables), with logical properties, the tree arrow mirrored in RTL and
  `prefers-reduced-motion` for the cursor.

Texts: `TreeViewLabel` (default accessible name of the tree) and `EmptyStateTitle`.

## Registration and themes

```csharp
builder.Services.AddPh4Blazor()      // Bootstrap5StyleProvider by default
    .AddBootstrapTheme();                 // or .UseStyleProvider<MyProvider>()
```

`AddPh4Blazor()` uses `TryAdd`: calling it after registering a theme does not undo it.

## Differences: DiffView and MergeView (#69)

Components that serve as a model for other "calculation" components:

- **The calculation is public API without an interface** (`Phydelta.Ph4Blazor.Diffing`): `TextDiff.Compare` (Myers in
  linear space by lines and, within each pair of changed lines, by words; `GetHunks`, `ToUnifiedDiff`) and
  `TextMerge.Compute` (three-way merge like *diff3*: changes from one side, identical changes and conflicts; `GetText`
  with choices or with `<<<<<<<` markers). Own algorithm (no DiffPlex): no dependencies, safe with trimming/AOT and with
  control over performance (5000 lines in milliseconds; the tests measure it). The components receive the texts or the
  already calculated result (`Diff`/`Merge`).
- **Thousands of rows without a component per cell**: the rows are written with `RenderTreeBuilder` (`DiffMarkup`), the
  context is collapsed (`Context`, 3 by default) and, to see a whole file, Blazor's `Virtualize` inside a body with a
  maximum height (`--p4b-diff-max-height`).
- **Static SSR without JS**: the collapsed spans are native `<details>`; with interactivity, a button with
  `aria-expanded` (prerendering already paints the button). What has no alternative without events (view buttons,
  `MergeView` choices) is hidden or disabled with `IsStaticRendering`.
- **Not only color**: each changed line carries a visible mark (`+`, `-`, `!`, `×`) with `aria-hidden` and a localized
  hidden text ("Added:", "In conflict:"…); the changed words go in `<ins>`/`<del>` (and in high-contrast mode they are
  underlined or struck through).
- **Styles**: `Diff*`/`Merge*` methods of the provider (state of each cell with `DiffCellKind`) and an own layer in
  `ph4blazor-compat.css` with the theme variables (`--bs-*`), customizable with `--p4b-diff-*`. Each row is a CSS grid, so long lines wrap without
  misaligning the columns.

## Tables (#31)

`Table` (markup only) and `DataTable<TItem>` (`Components/Table`). The columns of `DataTable` are child components
(`PropertyColumn`, `TemplateColumn`, base `DataTableColumn<TItem>`) that register with the table through cascading when
they are initialized; the table collects them on a first render and paints the rows on the next one
(`DataTableColumnsCollected`). The state (sort, page, search, filters) lives in the table and, with `UseQueryString`, in
the URL, which is what allows it to work in Static SSR with links and a GET form. Classes in the block "Tables (#31)" of
the provider. The guide, render modes and the decision about QuickGrid are in [tables.md](tables.md).

**QuickGrid (#88).** Optional integration in the package `Phydelta.Ph4Blazor.Integrations.QuickGrid` (the core does not
depend on QuickGrid): `ThemedQuickGrid<TGridItem>` wraps `QuickGrid` (it passes it its own `ItemsProvider` that delegates
to `Items`/`ItemsProvider` to know the total and paint the empty state), `ThemedPropertyColumn`/`ThemedTemplateColumn`
inherit from QuickGrid's columns and change only the header (link with the sort in the URL, as in QuickGrid 11), and
`ThemedPaginator` uses the core's `Pagination` in link mode. Classes in the block "QuickGrid (#88)" of the provider; CSS in
the theme (see [tables.md](tables.md#quickgrid)).

## Drag and drop (Sortable, #33)

`SortableList<TItem>` replaces SortableJS ([ADR-008](decisions/ADR-008-drag-and-drop.md)). Rules that apply to any
component that drags elements:

- **Controlled list**: the component does not change `Items`; it paints the provisional position and notifies on drop
  (`OnUpdate` in the same list, `OnRemove` in the source list and `OnAdd` in the target list, `OnEnd` always) with
  `SortableEventArgs<TItem>` (`OldIndex`, `NewIndex`, `FromData`/`ToData`, `ApplyTo(lista)`). With lambdas in the events,
  specify `TItem` (Razor cannot infer it from `Items` in that case).
- **The JS module does not touch Blazor's DOM**: the copy that follows the pointer goes in the `body` (class
  `IStyleProvider.SortableMirror()`, position through CSSOM) and the gap is painted by C# (`SortableItem(SortableItemState, …)`).
  JS notifies .NET only when the list or the position under the pointer changes, not on every `pointermove`.
- **Keyboard in C#** with the same state as the pointer; the module only filters the keys of the focused element (not
  those of the controls it contains) and prevents their default action. Notices go in an `aria-live` region with texts
  from `Ph4TextKeys.Sortable*`.
- Lists that receive elements: same `Group`; they are found by the internal scoped service `SortableRegistry`.
- Tests: `SortableDePrueba.razor` (two lists of one group) and the `[JSInvokable]` `OnDragStart`/`OnDragMove`/`OnDragEnd`/
  `OnItemKeyDown` from bUnit (`SortableListTests`); the real gesture, in `SortableE2ETests` (mouse and touch through CDP).

## Rich text editor (TinyMCE, #35)

`TinyMceEditor` (optional package `Phydelta.Ph4Blazor.Integrations.Editor`, decision in
[ADR-010](decisions/ADR-010-tinymce-editor.md)) is the pattern for wrapping a heavy third-party JS library that is **not
included in the package**:

- **The app provides the library**: configurable path (`TinyMceEditorOptions.ScriptPath`), no CDN by default, and a
  license declared by the app (`LicenseKey`, with no default value). The module loads it only once, with a
  `<script src>` from the same origin. `scripts/actualizar-tinymce.mjs` copies the necessary files (for the demo, or with
  `--destino` for any application).
- **Form control**: inherits from `Ph4InputBase<string?>` (validation, `name`, `FormField`, `aria-*`). The markup that
  Blazor renders is a `<textarea>` inside a container (`IStyleProvider.RichTextEditor()`); TinyMCE is created on it
  (`target`) and adds its own box inside the container, without touching Blazor's nodes. It is the same markup in Static
  SSR, in prerendering and if the library does not load.
- **No echo**: the JS notifies .NET (`OnChangeAsync`) only when the content changes in the editor, and .NET calls
  `setContent` only when the value changes from outside (`_syncedValue`).
- **Options that the library reads only at startup** (toolbar, plugins, language, dark, RTL) form a signature: if it
  changes, the editor is destroyed and created again. Those that allow live changes (`ReadOnly`, `Disabled`, validation)
  are applied with individual calls.
- **Styles in the package**, not in the themes: a sheet with `--p4b-theme-*` variables with a fallback to `--bs-*` (works
  for any theme and dark mode), which the module links, and, for the content iframe, `--p4b-editor-*` properties set
  through CSSOM instead of `<style>` (CSP, see [csp.md](csp.md#editor-tinymce)).
- Tests: `IntegrationEditor/TinyMceEditorTests.razor` simulates the module with bUnit's strict JSInterop (configuration,
  callbacks with the captured `DotNetObjectReference`, recreation, `ThemeState`, validation and dispose).

## Code editor (CodeMirror 6, #68)

`CodeEditor`, in the optional package `Phydelta.Ph4Blazor.Integrations.CodeEditor` (the core does not depend on it;
decision in [ADR-013](decisions/ADR-013-code-editor.md)). Guidelines that serve other integrations with large JS
libraries:

- **Bundled library, no npm in the build**: `scripts/actualizar-codemirror.mjs` downloads the packages with
  `npm --ignore-scripts` into a temporary directory and uses esbuild to generate **one** minified ESM module
  (`wwwroot/vendor/codemirror/codemirror.js`) that re-exports only what the component uses, with the license of each
  package in `LICENSE.txt`. The result is versioned; the script checks that no imports or `eval` remain.
- **Blazor does not touch the library's DOM**: the component paints a container **without children** (`@ref`) and the
  module mounts CodeMirror inside it. The container's classes and attributes (validation) are updated by Blazor.
- **Value with waiting and no echo**: the module sends the text to .NET after `Debounce` and when focus is lost; the
  component only pushes a `Value` back to the editor when it changes **from outside** (it compares with the last
  parameter, not with the editor's text), so a parent without `@bind` does not undo what was typed. Changes from .NET
  carry an annotation so that the module does not send them back.
- **Forms**: inherits from `FormControlBase<string?>`; as it does not wrap a Blazor `Input*`, it adds
  `EditContext.FieldCssClass` to the container itself and calls `NotifyFieldChanged`. In Static SSR it renders an
  `InputTextArea` (with `name`), so the form is submitted in the same way.
- **Options as differences**: on each render it compares a `record` with the options sent and only calls `setOptions`,
  `setDiagnostics` (by content) or `setDark` (`ThemeState.IsDark`) if something changes.
- **Autocomplete from C#**: `[JSInvokable] OnCompletionRequested` with a `CancellationTokenSource` per request (the new
  one cancels the previous); the module computes the query from `CompletionTriggers`. When accepting, the module does not
  duplicate the closing that CodeMirror has already written (`[[|]]`). `CodeCompletionItem.CursorOffset` (#24) leaves the
  cursor inside the inserted text, before its closer: what is typed next is still part of the query of the trigger, unless
  it opens a nearer one (with `#` also in `CompletionTriggers`, `[[note#` requests the suggestions of `#`).
- **Styles**: the container carries the provider's classes (`CodeEditor()`, `CodeEditorFallback()`); what is inside, in
  the package's isolated CSS with `::deep`, uses the `--p4b-theme-*` variables with a `--bs-*` fallback, and the
  highlighting uses `tok-*` classes (no theme styles injected by JS). CodeMirror injects its base styles with a
  `<style>`: it needs the CSP nonce ([csp.md](csp.md#code-editor-codemirror-6-68)).
- **Texts**: the CodeMirror phrases (`EditorState.phrases`) come from `Ph4TextKeys.CodeEditor*`.
- Tests: bUnit with the simulated module (`IntegrationCodeEditor/CodeEditorTests`: options, value, validation,
  diagnostics, commands, autocomplete, SSR, prerendering and release); the real editor, in `E2E/CodeEditorE2ETests`
  (autocomplete of `[[enlaces]]`, preview, diagnostics and strict CSP in Server, WebAssembly and Auto; form in Static SSR).

## Maps (Leaflet, #37)

`LeafletMap` lives in the optional package `Phydelta.Ph4Blazor.Integrations.Maps` (see its
[README](../src/Phydelta.Ph4Blazor.Integrations.Maps/README.md) and [ADR-012](decisions/ADR-012-leaflet.md)). Patterns that
serve other integrations with third-party JS libraries:

- **Library copied, not downloaded at build time**: `scripts/actualizar-leaflet.mjs` (like `actualizar-floating-ui.mjs`)
  copies the builds to `wwwroot/vendor/<lib>/` with their `LICENSE.txt`; they are listed in the package's
  `THIRD-PARTY-NOTICES.md`.
- **UMD libraries** (which define or extend a global): the co-located module injects their `<script>`/`<link>` from the
  library's own origin only once (marked with `data-p4b-*` and a shared promise), with paths relative to `import.meta.url`.
- **The element that the library manages is an inner `<div>`** with no attributes that change: Blazor does not remove
  its classes or the children that the library adds. `Class`, `Style` and the consumer's attributes go to the outer
  container.
- **`RenderFragment` inside a foreign DOM**: render it into a hidden store, into a dedicated slot with a single child
  (`@key`), and have the JS move that child and return it to its slot when finished. Never copy HTML (it loses the events).
- **Parameter changes**: send to the JS only what changes after each render (collection reference, options compared by
  value) and do not send back the view that the map itself has just reported.
- **Library styles in isolated CSS** with `::deep` and the `--p4b-theme-*` variables with a `--bs-*` fallback, instead of
  in the theme sheets: it follows the theme and dark mode without touching them.
- Tests: `LeafletJs` configures the module and the object returned by `create` in strict mode; the `[JSInvokable]`
  (`On…FromJs`) are called from bUnit. What Leaflet does (clusters, popups with Blazor events, keyboard) is tested in
  `MapsE2ETests` (Playwright, with the tiles served locally).

## Calendar (FullCalendar, #36)

`EventCalendar` (optional package `Phydelta.Ph4Blazor.Integrations.Calendar`) wraps FullCalendar 6
([ADR-011](decisions/ADR-011-fullcalendar-calendar.md)); usage, dates and language are in the package's README. Rules:

- **FullCalendar is copied into the package** as an ES module (`wwwroot/vendor/fullcalendar`), generated by
  `scripts/actualizar-fullcalendar.mjs` (branch 6 only). It is not edited by hand: the script is run again.
- **The toolbar is Blazor's** (`headerToolbar: false`): `IStyleProvider.Calendar*` classes (block "Calendar (#36)"),
  `Ph4TextKeys.Calendar*` texts, `role="toolbar"`, an `aria-live` title and `aria-pressed` on the views. The rest is painted
  by FullCalendar (`fc-*`) with the package's `css/calendar.css` sheet, which uses the variables of the theme.
- **JS only keeps keys**: events travel as DTOs with an internal `id`, and the handlers receive the `CalendarEvent`
  instance that the app passed. Dragging and resizing wait for .NET's response to call `revert()` if canceled; otherwise,
  the component copies the new dates into the event.
- **Dates**: all-day with exclusive end (`yyyy-MM-dd`); `Unspecified`/`Local` as wall-clock time and `Utc` as an instant
  (`Z`). Conversion in `CalendarDates` (internal, with its own tests).
- Tests: `IntegrationCalendar/EventCalendarTests` (bUnit, simulated JS; the `[JSInvokable]` are called directly) and
  `E2E/CalendarE2ETests` (Playwright, including the strict CSP).

## Gantt chart (DHTMLX Gantt, #152)

`GanttChart` (optional package `Phydelta.Ph4Blazor.Integrations.Gantt`) wraps DHTMLX Gantt Community Edition 10 (MIT,
[ADR-020](decisions/ADR-020-gantt-chart.md)); usage, dates and language are in the package's README. Rules:

- **DHTMLX is copied into the package** as an ES module (`wwwroot/vendor/dhtmlx-gantt`), generated by
  `scripts/actualizar-dhtmlx-gantt.mjs` (branch 10 only, and only if the package is still MIT, with the SHA-512
  fingerprint noted in the script). It is not edited by hand: the script is run again. Community Edition only: nothing
  from the PRO features (automatic scheduling, critical path, resources, work calendars, baselines).
- **A separate instance per component** (`Gantt.getGanttInstance()`), never the global `gantt`: several charts per page.
- **No DHTMLX lightbox or dialogs**: double-click or Enter on a task raises `OnTaskOpen` (also in read-only mode, with
  `onTaskDblClick` and an own shortcut for Enter); double-click on a link raises `OnLinkDoubleClick`. The app provides its
  own form.
- **Data only changes from .NET**: `onBeforeTaskDelete`/`Add`/`Move` and `onBeforeLinkDelete` return `false` except during
  loading, and the `keyboard_navigation` shortcuts that delete, create or move tasks are removed. Summaries carry
  `auto_scheduling: false` so that DHTMLX respects their dates. On reload, the open branches and the scroll position are
  kept; a `ResizeObserver` recalculates the size when the container's width changes.
- **The toolbar is Blazor's**: classes from `IGanttStyleProvider` (package interface with default values, like
  `IMermaidStyleProvider`), `Ph4TextKeys.Gantt*` texts, `role="toolbar"` and `aria-pressed` on the scales. The rest is
  painted by DHTMLX with the package's `css/gantt.css` sheet, which redefines its `--dhx-gantt-*` variables (the base ones
  and the derived ones, which DHTMLX resolves in `:root`) with those of the theme.
- **JS only keeps keys**: tasks travel as DTOs with their `Id`, and the handlers receive the `GanttTask`/`GanttLink`
  instance that the app passed. Dragging and linking wait for .NET's response to undo the change if it is canceled;
  otherwise, the component copies the new dates and progress into the task.
- **Dates**: days with exclusive end (`yyyy-MM-dd`, like DHTMLX's `duration_unit: 'day'`); the `Kind` is preserved.
- **Task texts are always escaped** (`escapeHTML` in the templates of the bar and of the tree column).
- **CSP**: needs `style-src-attr 'unsafe-inline'` ([csp.md](csp.md#gantt-chart-dhtmlx-gantt)).
- Tests: `IntegrationGantt/` (bUnit, simulated JS; the `[JSInvokable]` are called directly).

## Charts (ECharts, #34)

`EChart` (optional package `Phydelta.Ph4Blazor.Charts`) wraps Apache ECharts 6
([ADR-009](decisions/ADR-009-echarts-charts.md)). A model for any integration of a JS library that draws into an element
of its own:

- **An element that Blazor does not touch**: the component paints a container (`IStyleProvider.Chart()`) and, inside it,
  an empty `<div>` (`ChartCanvas()`, `role="img"`) that receives ECharts. Blazor never renders children into it; the
  alternative content (`ChildContent`) goes in a sibling `visually-hidden` element.
- **Library copied into the package** (`wwwroot/vendor/echarts`, `node scripts/actualizar-echarts.mjs`, licenses in
  `THIRD-PARTY-NOTICES.md`) and imported by the co-located module `EChart.razor.js` with a relative path, on the first
  interactive render.
- **Options as JSON text** generated with `EChartsJsonContext` (without the reflection-based serialization of the
  interop): a minimal typed model (`EChartOptions`…) with `Extra` (`JsonObject`) on each object for what is not typed.
  Careful: the `System.Text.Json` generator does not flatten a `JsonObject` marked with `[JsonExtensionData]`; that is why
  `Extra` carries `[JsonIgnore]` and is serialized through an internal dictionary of `JsonElement`.
- **What does not fit in JSON is resolved in the browser**: `var(--…)` colors (`ChartColors`, with a hidden probe and
  `getComputedStyle`) and `p4b:nombre` functions (`ChartFunctions`, a module registry that can be extended with
  `registerFunction`).
- **Incremental**: the component keeps the instance of `Options` it sent and only calls `setOption` if it changes (or with
  `SetOptionAsync`); what was requested before the chart was created is applied when it is created. Events use a single
  `[JSInvokable]` (`OnChartEvent(nombre, json)`), and only those that have a handler are subscribed.
- **Theme**: subscription to `ThemeState.Changed` (only when `IsDark` changes) and, in JS, a `MutationObserver` over
  `data-bs-theme`; the module redoes the theme (`chart.setTheme`) and resolves the colors of the options again.
- **Styles in the package** (CSS *isolation*, `EChart.razor.css`, with `::deep` for the HTML of the tooltips): the classes
  come from the provider, but the rules do not go in the theme sheets.
- Tests: `tests/Phydelta.Ph4Blazor.Tests/Charts` (`EChartTests` simulates the module with `SetupModule` and calls
  `OnChartEvent` as JS would; `EChartOptionsTests` checks the JSON).

Texts: `ChartLabel` (default accessible name) and `ChartLoading`.

When porting examples from ECharts 5: in ECharts 6 the legend goes **at the bottom** by
default; set `Top = "0"` to keep it at the top, as in those examples. The functions of the examples are replaced by
`ChartFunctions` (`Tooltip`, `TooltipPosition`, `Abbreviate3`, `Thousands`…), ECharts templates (`"{b}: {c}"`) or values
calculated in C#.

## Mermaid diagrams (MermaidDiagram, #126)

`MermaidDiagram`, in the optional package `Phydelta.Ph4Blazor.Integrations.Diagrams`, draws Mermaid diagrams from their
text. It follows the model of `EChart` (an element that Blazor does not touch, the library copied into the package and
loaded by the co-located module), with these particularities:

- **Library copied into the package** (`node scripts/actualizar-mermaid.mjs`): the minified ESM of Mermaid and its
  fragments (`wwwroot/vendor/mermaid/mermaid.js` and `chunks/*.js`, renamed from `.mjs` to `.js` with the imports
  rewritten), which Mermaid loads on demand depending on the diagram type. **No ELK** (elkjs is EPL-2.0): the script
  replaces it with a module that throws an error, and the component sets `layout: 'dagre'`, because Mermaid 12 lays
  out by default with ELK. Licenses of the dependencies in `vendor/mermaid/licenses/`.
- **Global options** (`AddMermaidDiagrams`, `MermaidDiagramOptions`, ADR-017), read with `IOptions<MermaidDiagramOptions>`
  if they are registered; they reach the module in `options.config` (`MermaidJsConfig`).
- **ELK hosted by the app** (#132): `LayoutLoaders` are ES modules whose default export is a list of *layout loaders*
  (`@mermaid-js/layout-elk`, copied with `node scripts/actualizar-mermaid-elk.mjs`). The module imports them once per URL
  (resolved against `document.baseURI`) and registers them with `mermaid.registerLayoutLoaders`, which replaces the ELK
  fragment that throws the error; a failure is reported in the console and the diagram continues with what was
  registered. `Layout` (global or per component) chooses the layout; the demo registers ELK in
  `wwwroot/lib/mermaid-layout-elk`.
- **Configuration written in the diagram** (#137): Mermaid passes the `%%{init}%%` directives and the frontmatter
  `config` through its `sanitize`, which removes at any depth the keys of `secure`; the component extends that list
  (`DefaultSecureKeys` and `SecureKeys`), sets `htmlLabels: false` and, with `AllowDiagramConfiguration = false`, removes
  from the text the directives and the frontmatter except `title`/`displayMode` (`withoutDiagramConfiguration`, with the
  same expressions as Mermaid and without changing the number of lines).
- **Renders in a queue**: Mermaid keeps global state (`initialize`, the temporary container of `render`), so the module
  chains all the renders of the page. It validates with `mermaid.parse` before drawing: on an error, the previous diagram
  stays and the component shows the message with its line (`OnError`). Same text and same configuration as what was
  drawn: it does not draw again (this avoids the double render from `ThemeState` and from the `data-bs-theme` observer).
- **Strict CSP without a nonce**: Mermaid inserts a `<style>` into the SVG **before drawing** (it measures the texts with
  those styles). While the render lasts, the module diverts its CSS to an adopted style sheet (`adoptedStyleSheets`) and
  does not let those `<style>` elements connect. See [csp.md](csp.md#mermaid-diagrams-126). This depends on how Mermaid
  creates its `<style>` elements: when updating Mermaid, `E2E/MermaidE2ETests` must pass (it fails if violations or
  styles not applied come back).
- **Theme**: with `MermaidTheme.Auto`, Mermaid's `base` theme with `themeVariables` resolved from the theme variables
  (`--p4b-mermaid-<variable>` → `--p4b-theme-*` → `--bs-*` → a fixed color), with a probe that detects undefined
  variables. The font is the container's. It is recalculated with `ThemeState.Changed` and with a `MutationObserver` over
  `data-bs-theme`.
- **Nodes**: with `OnNodeClick`, `securityLevel: 'strict'` is kept (Mermaid's `click` handlers stay disabled) and the
  module listens for clicks and Enter/Space on the container; each node is `role="button"` with `tabindex="0"`. The node
  id in the text is derived from the element id (`flowchart-A-0` → `A`).
- **Styles**: `IMermaidStyleProvider` (in the package, derived from `IStyleProvider`, with default implementations and the
  extensions of `MermaidStyleProviderExtensions`, like `IQuickGridStyleProvider`); the `p4b-mermaid*` rules in
  `MermaidDiagram.razor.css` with `::deep`.
- **Export**: the SVG is exported with its CSS inside (outside the page there is no CSP); the PNG is drawn on a `<canvas>`
  from a `data:` URL (the policy allows `img-src data:`, not `blob:`).
- **Texts**: `Ph4TextKeys.MermaidDiagram*`.
- Tests: bUnit with the simulated module (`IntegrationDiagrams/MermaidDiagramTests` and `MermaidStyleProviderTests`); the
  real drawing, in `E2E/MermaidE2ETests` (eight diagram types with the strict CSP in Server, WebAssembly and Auto, clicks
  and keyboard, errors in the live editor, dark mode, export, zoom, ELK registered by the demo, protected keys and
  Static SSR), and the page in `CspE2ETests`. The E2E tests are skipped in the CI container (there is no browser): run
  them locally.

## Table of contents (TableOfContents, #106)

`TableOfContents` renders the heading index of a document (a `Prose`, a documentation page) and marks the visible
section. A model for a component that **composes another one with JS behavior** without JS of its own:

- **Reuses `Scrollspy`**: the `<nav>` wraps a `Scrollspy` (with `ContainerId`, `Offset`, `Smooth` and
  `ActiveSection`/`ActiveSectionChanged` passed as they are), and each link is an internal component (`TocLink`) that
  registers with it through `ScrollspyLink`, like `NavItem` and `ListGroupItem`. The `href` comes from
  `ResolveAnchorHref` (an anchor relative to the current page, so that `<base href="/">` does not lead to the home page),
  and the id is escaped (`Uri.EscapeDataString`); `ScrollspyLink` unescapes it to follow the section.
- **Internal component in C#**: Razor does not find an `internal` component as a tag; it is opened with
  `builder.OpenComponent<TocLink>` from a `RenderFragment` of the public component.
- **Entries** (`TocEntry(Id, Text, Level)`): they are filtered by `MinLevel`/`MaxLevel` (2–3 by default) and nested with a
  stack (each one hangs from the last previous one of a lower level; a jump from `h2` to `h4` nests a single step). With
  fewer than `MinEntries` (2), nothing is rendered.
- **`TocEntries.FromHtml`**: an own HTML reader, with no dependencies and no execution: it walks through the tags
  (attributes with and without quotes), skips comments, `script`, `style`, `textarea` and `template`, removes from the
  text the tags and the anchor links added by generators (`.anchor`, `.header-anchor`, `.heading-anchor`, `.anchor-link`,
  `aria-hidden="true"`) and decodes the entities with `WebUtility.HtmlDecode`. With broken markup it does not fail: it
  skips the heading.
- **Styles**: `IStyleProvider.TableOfContents(sticky)`, `TableOfContentsTitle()`, `TableOfContentsList(depth)`,
  `TableOfContentsItem()` and `TableOfContentsLink(active)` (classes `p4b-toc*`); rules in `ph4blazor-compat.css`
  (Bootstrap theme), with logical properties. The fixed variant (`Sticky`) is placed at
  `--p4b-toc-sticky-top` from the top edge (by default, `--p4b-navbar-top-height` + 1rem) and scrolls on its own if it
  does not fit. No generated `style`: compatible with a strict CSP.
- Text: `TableOfContentsLabel` (accessible name of the `<nav>`, replaceable with `AriaLabel`).
- Tests: `Components/TableOfContentsTests` (simulated JS with `CarruselJs`, like `ScrollspyTests`) and
  `Components/TocEntriesTests`. Demo: `componentes/indice-de-contenidos`.

## Command palette (CommandPalette, #105)

`CommandPalette<TItem>` is the "quick switcher" (Ctrl+K) of note-taking and documentation apps: a modal with a search
field and a list of pages and commands grouped together. Rules that serve as a model for other components that compose
existing ones:

- **Composes, does not reimplement**: the modal is a `Modal` (backdrop, Escape, stacking, *focus trap* with the initial
  focus on the `autofocus` field and returned on close), the shortcut is a `Hotkey` (`Mod+K` by default, `Global` and
  `AllowInInputs`, so the same key closes it from the field) and the result of each item is a `KeyboardShortcut`.
- **Search as in `SearchBox`**: provider `Func<string, CancellationToken, Task<IEnumerable<CommandGroup<TItem>>>>`,
  `Debounce` with the injected `TimeProvider` (the tests replace it with `TiempoDePrueba`) and cancellation of the previous
  search (its late results are discarded). With an empty query, `RecentItems` appear in a "Recent" group.
- **ARIA combobox + listbox pattern**: the field is `role="combobox"` with `aria-controls`, `aria-expanded` and
  `aria-activedescendant`; the list is `role="listbox"` with `role="group"` (title `role="presentation"` linked with
  `aria-labelledby`) and `role="option"` (`aria-selected`, `tabindex="-1"`). C# handles the keyboard (`@onkeydown`); the
  co-located module `CommandPalette.razor.js` only prevents the default effect of the arrows, Home, End and Enter and
  scrolls the list to the active item (`MutationObserver` over `aria-activedescendant`), without a call per keystroke.
- **Highlighting**: `CommandHighlight` (`Text`, `Query`; without `Query` it takes the palette's through a named cascading
  value) splits the text with `CompareInfo.IndexOf`, ignoring the culture's case and accents, word by word, and marks the
  matches with `<mark>` (`IStyleProvider.CommandPaletteMark()`).
- Styles: `CommandPalette*` methods of the provider and `p4b-command-palette*` rules in `ph4blazor-compat.css` (width with the `modal-width` variable of each theme, maximum height of the list, active item
  with `primary-bg-subtle`). Texts: `CommandPalette*` keys.
- Render modes: interactive only; in Static SSR nothing is rendered (not even the shortcut).
- Tests: `CommandPaletteTests` configures `SuperposicionJs`, `AtajosJs` and its own module; it opens the palette with
  `HotkeyService.OnHotkey` or `OpenAsync` and walks the list with `KeyDown`.

## Link preview (LinkPreview, #107)

`LinkPreview` shows a preview of the links in content that cannot be wrapped link by link (HTML generated with
`MarkupString`, typically inside `Prose`). Demo: `componentes/vista-previa-de-enlaces`.

```razor
<LinkPreview ContentProvider="VistaPreviaAsync" CacheContent="true">
  <Prose Html="@html" />   @* <a class="wikilink" href="notas/tareas" data-p4b-preview="tareas">Tareas</a> *@
</LinkPreview>

@code {
    private async Task<RenderFragment?> VistaPreviaAsync(string clave, CancellationToken ct)
    {
        var pagina = await Notas.BuscarAsync(clave, ct);
        return pagina is null ? null : @<div><strong>@pagina.Titulo</strong><p class="mb-0">@pagina.Resumen</p></div>;
    }
}
```

- **Event delegation in a co-located module** (`LinkPreview.razor.js`, like `SplitPane.razor.js`): it listens on the
  container for `pointerenter`/`pointerleave` in the capture phase (they do not bubble) and `focusin`/`focusout`, and
  filters with `Selector` (by default `a[data-p4b-preview]`). The delays (`OpenDelay`, `CloseDelay`), the active link,
  Escape and `aria-describedby` are handled in the browser; .NET only requests and paints the content. Each opening
  carries a sequence number: `OnLinkPreviewRequested(valor, seq)` and `OnLinkPreviewClosed(seq)` (`[JSInvokable]`); the
  component calls `show(seq, panel)` when it has painted the panel and `hide(seq, nothingToShow)` if there is nothing to
  show or the application closes it.
  Responses to requests that have already been replaced are discarded.
- **Content**: `ContentProvider` (`Func<string, CancellationToken, Task<RenderFragment?>>`) receives the value of
  `ValueAttribute` (by default `data-p4b-preview`; if it is missing, the `href`). The token is canceled when leaving the
  link, when requesting another one, or when the component is released; `null` = nothing is shown. `CacheContent` also
  stores the `null` results; `ClearCache()` empties it. `ShowLoading` opens the panel while it loads (`LoadingContent`, or a
  loading indicator with `LoadingText`, key `LinkPreviewLoading`).
- **Position**: the module imports `position()` from `js/overlay.js` (Floating UI, `strategy: fixed`, `flip` and `shift`)
  and places the panel through CSSOM (strict CSP). The panel is a sibling of the container (its links do not open another
  preview) and stays open while the pointer or the focus is in it.
- **Classes**: `IStyleProvider.LinkPreview()` (container, `p4b-link-preview-host`), `LinkPreviewPanel()`
  (`p4b-link-preview popover`), `LinkPreviewBody()` (`popover-body`) and `LinkPreviewLoading()`; the component adds
  `FloatingInitial()`, `fade` and `show`. Rules in `ph4blazor-compat.css` (wider than the popover,
  no transition with `prefers-reduced-motion`).
- **Touch** (#27): by default the tap follows the link (it does not open with a `pointerenter` of type `touch`). The links
  that match `TapSelector` (for example, `.citation`) open the preview with the first tap; tapping outside closes it and
  tapping the link again, also while it loads, follows it. If there is nothing to show (`null` or an error), the module
  follows the link; with `target="_blank"` and a slow provider the browser may block that new tab. Mouse and keyboard do not change: a click or Enter follows it.
- **Panel with controls** (`Interactive`, #27): `role="dialog"` (non-modal) named by `PanelLabel` (key `LinkPreviewLabel`)
  instead of `role="tooltip"`; the link gets `aria-haspopup`, `aria-expanded` and `aria-controls` instead of
  `aria-describedby`. Keyboard, with the preview open:

  | Key | Focus |
  |---|---|
  | Tab on the link | First control of the panel (without controls, it goes on as usual) |
  | Tab on the last control | What follows the link in the page |
  | Shift+Tab on the first control | The link |
  | Escape | Closes the panel and returns to the link; a modal that contains the link stays open |

  `CloseAsync()` from a button of the panel also returns the focus to the link. When it opens with a tap, the focus goes to
  the panel, so that screen readers announce it.
- **Render modes**: in Static SSR and in prerendering only the container is rendered; the links work without preview.
- Tests: `tests/Phydelta.Ph4Blazor.Tests/Components/LinkPreviewTests.cs` simulates the module with `SetupModule` and calls
  the `[JSInvokable]` methods as the browser would.

## Zoomable viewer (ZoomPanViewer, #108)

`ZoomPanViewer` wraps an inline SVG (Mermaid diagrams, org charts, floor plans) or an `<img>`, and lets you zoom and pan
it (use case: the diagrams of the S-Brain pages). It follows the `SplitPane` model
([section 8](#8-splitpane-keyboard-shortcuts-and-prose-70-71-73)), with a different distribution of the state:

- **The state lives in the browser** (`ZoomPanViewer.razor.js`): scale and position change at the pointer's rate (wheel,
  drag, pinch), so the module stores them and applies `style.transform` through CSSOM (strict CSP, ADR-008 for dragging
  with *pointer events*). .NET sends commands (`zoom(factor)`, `fit()`, `actualSize()`, `pan(dx, dy)`, `fullscreen(on)`,
  `update(opciones)`) and receives the scale they return; what originates in the browser (wheel, gesture, double click,
  readjustment on resize) arrives grouped by `OnScaleChanged`.
- **The keyboard is handled by C#** (`@onkeydown` on the container, also with focus on the buttons: `+`/`-`, `0` to fit,
  `1` actual size, arrows, Escape) and is tested with bUnit; the module only calls `preventDefault` on those keys.
- **Wheel only with Ctrl/Cmd** (also the pinch on touch panels, which arrives as a wheel event with `ctrlKey`): without a
  modifier it scrolls the page. In full screen, the wheel zooms without a modifier.
- **Live fit**: while the user does not move or zoom, the "fit" view is recalculated with `ResizeObserver` (viewer and
  content: an image that finishes loading, full screen). An SVG with a `viewBox` and no `width` (or one in %, like those
  of Mermaid) receives the size of the `viewBox` through CSSOM. The content cannot leave the viewer: if it fits, it is
  centered.
- **Full screen**: the browser's (`requestFullscreen` on the container; `fullscreenchange` notifies .NET with
  `OnFullscreenExited`) plus the class `p4b-zoom-pan-fullscreen` (a fixed layer), which also serves as a fallback where the
  API does not exist or is rejected. It does not use `Modal`: the content is not duplicated (an SVG with internal `id`s,
  such as the arrow markers, cannot be present twice on the page).
- **Classes** of the provider (`ZoomPanViewer(interactive, fullscreen)`, `ZoomPanViewerToolbar`, `ZoomPanViewerButton`,
  `ZoomPanViewerLevel`, `ZoomPanViewerViewport`, `ZoomPanViewerContent`) with rules in `ph4blazor-compat.css`; default height 24rem with the variable `--p4b-zoom-pan-height` (`Height` sets it through CSSOM).
  Command animation with `[data-p4b-animate]`, removed with `prefers-reduced-motion`.
- Tests: `Components/ZoomPanViewerTests` (module simulated with `SetupModule`; the `[JSInvokable]` are called directly)
  and those of the theme sheets.

Texts: `ZoomPanViewerLabel`, `ZoomPanViewerToolbar`, `ZoomPanViewerZoomIn`, `ZoomPanViewerZoomOut`, `ZoomPanViewerFit`,
`ZoomPanViewerActualSize`, `ZoomPanViewerFullscreen` and `ZoomPanViewerHint` (hidden help with the keys, in the viewer's
`aria-describedby`).

## Apps: Kanban, Chat, Email and FileManager (#42)

Higher-level components for application screens (`Components/Apps/`), in the core because they only compose the existing
ones and bring no dependencies (ADR-005 left them for after 1.0). Common rules:

- **Controlled and with accessors.** The data arrives as collections from the consumer and `Item*` accessors (`ItemSender`,
  `ItemName`, `ItemUnread`…; section 4); the components do not change the collections. The selection is
  `@bind-SelectedItems` (compared by `ItemKey`), and the star, moving a card or opening an item are events
  (`OnStarredChanged`, `OnItemMoved`, `OnItemOpen`, `OnItemClick`).
- **Compose, do not reimplement.** `Kanban<TColumn, TItem>` is a `SortableList` per column in its own group, with `Data` =
  column; from its `OnEnd` it derives a single `OnItemMoved` (it does not fire if the card returns to its place), and
  `KanbanItemMovedEventArgs.ApplyTo(origen, destino)` applies the change. `EmojiPicker` is a `Dropdown` with a grid of
  buttons (no JS of its own; it replaces picmo). The avatars are `Avatar`; the table of the `FileManager` uses the classes
  of `Table`.
- **No JS whenever possible.** The `ChatThread` stays at the bottom when messages arrive, using an inverted column
  (`flex-direction: column-reverse`); the `ChatComposer` is a `<form>` with a single-line field (Enter submits it without
  intercepting keys). The icons are Feather in SVG (`AppIcons`, internal).
- **Static SSR.** The links (`Href`, `ItemHref`) work; the controls that only have events are rendered disabled
  (checkboxes, stars, view switch, sorting, composer, emoji picker). The Kanban degrades like a `SortableList`. Rows in
  [render-modes.md](render-modes.md).
- **Dates and sizes** with the component's culture (`Culture`, that of a `Ph4Culture` or the current one): `EmailList`
  shows the time if the message is from today (according to the registered `TimeProvider`) and the short date if not
  (`DateFormatter` replaces it); `FileManager` and `EmailAttachment` format the bytes in binary B/KB/MB/GB ("2.4 MB").
- Styles: `Kanban*`, `Chat*`, `EmojiPicker*`, `Email*` and `FileManager*` methods of the provider; the rules
  `p4b-kanban*`, `p4b-chat*`, `p4b-emoji-picker*`, `p4b-email*` and `p4b-file*` are in the shared layer
  `ph4blazor-compat.css`. Variables to adjust sizes:
  `--p4b-kanban-column-width`, `--p4b-kanban-height`, `--p4b-chat-height`, `--p4b-chat-sidebar-width`,
  `--p4b-email-sender-width` and `--p4b-file-tile-width`.
- Demo: `/apps/kanban`, `/apps/chat`, `/apps/correo` and `/apps/archivos`. The Gantt chart assessment is in
  [ADR-020](decisions/ADR-020-gantt-chart.md).
