# Forms

Theme controls over Blazor's `Input*` components (#19) and validation with the theme's classes (#20). Everything lives in
`src/Phydelta.Ph4Blazor/Components/Forms` (namespace `Phydelta.Ph4Blazor`) and works the same in Static SSR (POST with
`FormName`), in prerendering and with interactivity. Examples in the demo: **Forms** (`/formularios`, folder
`samples/Phydelta.Ph4Blazor.Demo.Client/Pages/Formularios`).

## Usage

```razor
<EditForm Model="Input" FormName="registro" OnValidSubmit="Guardar">
  <DataAnnotationsValidator />
  <FormValidationSummary Title="Review the form" />

  <FormField Label="Email" Help="We won't share it with anyone.">
    <FormInput Type="email" @bind-Value="Input.Email" />
  </FormField>
  <FormField Label="Plan" Group="true">
    <FormRadioGroup @bind-Value="Input.Plan">
      <FormRadio Value="@("personal")" Label="Personal" />
      <FormRadio Value="@("empresa")" Label="Company" />
    </FormRadioGroup>
  </FormField>
  <FormCheck @bind-Value="Input.Acepto" Label="I accept the terms" />

  <Button Type="ButtonType.Submit" Color="Color.Primary">Submit</Button>
</EditForm>

@code {
    [SupplyParameterFromForm(FormName = "registro")]
    private Registro? Input { get; set; }

    protected override void OnInitialized() => Input ??= new();
}
```

| Component | Markup | Notes |
| --- | --- | --- |
| `FormField` | `mb-3` › `form-label` + control + `form-text` + `invalid-feedback` | `Horizontal` (`row` + `col-form-label` + column), `Group` (`<fieldset>`/`<legend>`), `Icon` (`form-icon-container`), `ValidText`, `FeedbackTooltip`, `Size`, `BottomMargin` |
| `FloatingLabel` | `form-floating` | A `FormField` with the floating label (puts the control first and gives it `placeholder`) |
| `FormInput`, `FormTextArea` | `form-control` | Wrap `InputText`/`InputTextArea`; `Type`, `Plaintext` (`form-control-plaintext`) |
| `FormNumber<T>`, `FormDate<T>` | `form-control` | Wrap `InputNumber`/`InputDate` |
| `FormSelect<T>` | `form-select` | Wraps `InputSelect` |
| `FormCheck`, `FormSwitch` | `form-check` (`form-switch`, `form-check-inline`) | Wraps `InputCheckbox`; `Standalone` only renders the checkbox (`mt-0`) |
| `FormRadioGroup<T>`, `FormRadio<T>` | `form-check` + `form-check-input` | Wrap `InputRadioGroup`/`InputRadio`; `role="radiogroup"` |
| `FormFile` | `form-control` | Wraps `InputFile` (`OnChange` only with interactivity) |
| `InputGroup`, `InputGroupText` | `input-group`, `input-group-text` | `Size`, `Wrap`, `HasValidation` |
| `InputQuantity<T>` | `input-group` + buttons + `input-spin-none` | Replaces `quantity.js`; no buttons in Static SSR |
| `FormRange<T>` | `form-range` | `Min`/`Max`/`Step`, `Immediate` (updates while dragging) |
| `Select<TItem,TValue>`, `MultiSelect<TItem,TValue>` | `form-select` + `p4b-select-*` dropdown | Replace Choices.js; see [Select and MultiSelect](#select-and-multiselect-21) |
| `InputPassword` | `password-field` | Moved from `Components/Auth`; now with `Size` and inside `FormField` |
| `FieldValidationClasses` | — | Installs `ThemeFieldCssClassProvider` (`ShowValid`, `Provider`) |
| `FormValidationMessage<T>` | `invalid-feedback`/`invalid-tooltip` | For Blazor `Input*` outside a `FormField` |
| `FormValidationSummary` | `Alert` + `<ul>` | `Title`, `Model`, `Color`, `Variant` |
| `FileDropZone` | `dropzone` (`forms/advance/file-uploader`) | Replaces DropzoneJS ([see below](#filedropzone-rating-and-rangeslider-23)) |
| `Rating<T>` | `data-rater` (`forms/advance/rating`) | Replaces rater-js |
| `RangeSlider<T>` | `data-nouislider` (`forms/advance/range`) | Single or double; replaces noUiSlider |

`Class`, `Style`, `Id` and the other attributes: on the **controls** they go to the form element (as in Blazor) and are
added to the theme classes; on `FormField`, `FormCheck` (except `Standalone`) and `InputGroup`, they go to the container
(`FormCheck` has `InputClass` for the checkbox). On `FormCheck`/`FormRadio`, the attributes (`disabled`, `aria-*`) go to
the checkbox.

### Layout

- **Stacked** (default): each `FormField` has `mb-3`.
- **Grid**: `<div class="row g-3">` with `FormField Class="col-md-6" BottomMargin="false"`.
- **Horizontal**: `FormField Horizontal="true"` (`LabelColumns` = 2 and `Breakpoint` = `Small` by default). With `Group`,
  the legend is `col-form-label pt-0`. `Size` changes the label (`col-form-label-sm`/`-lg`) and the control.
- **Inline**: `row row-cols-lg-auto g-3 align-items-center` and controls without a label, with `aria-label`.

## Validation

- **Classes.** `ThemeFieldCssClassProvider` replaces Blazor's classes (`valid`, `invalid`, `modified`) with the theme's
  (`IStyleProvider.FieldValidation`: `is-invalid` and, with `ShowValid`, `is-valid` on modified fields or after validating
  the form, like `was-validated`). It installs itself: `FormField`, the theme controls and those inheriting from
  `Ph4InputBase` set it on the `EditContext` if it keeps Blazor's default provider. An app's own provider
  (`SetFieldCssClassProvider` or `FieldValidationClasses Provider="…"`) is not touched. For loose Blazor `Input*` or for
  `ShowValid`, use `<FieldValidationClasses />` inside the `EditForm`.
- **Messages.** `FormField` renders the messages of its control's field (or of `For`) in `{InputId}-error`, only while
  there are errors, and the control links it with `aria-describedby` (`aria-invalid` is set by Blazor). `ValidText`
  renders the valid-field text when the provider marks `is-valid`. `FormCheck` and `FormRadioGroup` outside a `FormField`
  render their own. With `FeedbackTooltip`, `invalid-tooltip` (the field becomes `position-relative`).
- **Validators.** Anything that writes to the `EditContext`: `DataAnnotationsValidator`, a custom component with a
  `ValidationMessageStore` (see `ValidadorDelRegistro` in the demo) or server messages after submit.
- **Static SSR.** The POST reaches the `EditForm` through its `FormName`; `[SupplyParameterFromForm]` fills the model, the
  form is validated on the server and the response carries the classes and messages. Each `EditForm` on the page has its
  own `FormName` and property. Models must have a single public constructor. The examples avoid `[Compare]` and `[Range]`
  in trimmable code (reflection, IL2026): use `CustomValidation` or a custom validator.

## Date picker (#22)

Replaces flatpickr with C# components (no JS dependencies except a minimal module for the keyboard). Demo:
**Forms › Date picker** (`/formularios/selector-de-fechas`).

| Component | Value | Use |
| --- | --- | --- |
| `DatePicker<TValue>` | `DateOnly`, `DateTime`, `DateTimeOffset`, `TimeOnly` (and their `Nullable`) | text field with a button and a pop-up calendar (`Inline` to render it on the page); `Mode` `Date`, `DateTime` (calendar and time) or `Time` |
| `DateRangePicker` | `DateRange?` (`Start`, `End` as `DateOnly?`) | range picked with two clicks; the value only changes when it is complete |
| `DateCalendar` | `DateOnly?` | the standalone calendar (`Value`, or `RangeStart`/`RangeEnd` to mark a range) |

```razor
<FormField Label="Start">
  <DatePicker @bind-Value="Modelo.Inicio" Format="dd/MM/yyyy" Min="hoy" DisabledDates="festivos" />
</FormField>
<DatePicker @bind-Value="Modelo.Hora" Mode="DatePickerMode.Time" MinuteStep="15" Hour24="true" />
<DateRangePicker @bind-Value="Modelo.Estancia" />
```

- **Common** (`DatePickerBase<TValue>`): `Min`, `Max`, `DisabledDates`, `ItemDisabled`, `FirstDayOfWeek` (by default, the
  one of `Culture`), `Inline`, `Placement`, `Format` (otherwise, the short date of `Culture`; ISO 8601 is also accepted
  when typing), `Clearable`, `ToggleContent`, texts (`ToggleLabel`, `PreviousMonthLabel`, `NextMonthLabel`, `ClearLabel`,
  `ParsingErrorMessage`, `UnavailableErrorMessage`), `OnOpenChanged`, `IsOpen`, `ShowAsync`/`HideAsync`.
- **Validation**: a text that cannot be understood gives `ValidationDate`/`ValidationTime`, and a date outside `Min`/`Max`
  or disabled gives `ValidationDateUnavailable`, in the `EditContext` like any theme control.
- **Accessibility**: the pop-up is a `role="dialog"` with `aria-modal`; the grid is `role="grid"` with `aria-selected`,
  `aria-current="date"` and `aria-disabled`, with roving focus. Escape closes it and returns focus to the button; Tab cycles
  inside the dialog without leaving it; a click outside or losing focus closes it.
- **Today**: `TimeProvider` is registered (`AddPh4Blazor` adds `TimeProvider.System` if there is none), in its local time
  zone; tests register a fixed one to be deterministic.
- **Look**: `p4b-datepicker*` and `p4b-calendar*` classes from the "DatePicker (#22)" block of `IStyleProvider`.
  The Phoenix theme defines them in `Styles/ph4blazor/_datepicker.scss` with its `--phoenix-flatpickr-*` variables, and
  the Bootstrap theme in the "DatePicker (#22)" section of `ph4blazor-compat.css`.
- **Limitations**: not yet integrated as a `FloatingLabel` control or inside an `InputGroup` (the button goes inside the
  field); no selection of several loose dates (flatpickr's `mode: "multiple"`).

## FileDropZone, Rating and RangeSlider (#23)

They replace the dropzone, rater-js and nouislider plugins without third-party JavaScript. Examples in the demo:
**Forms › File upload**, **Rating** and **Slider**.

```razor
<FileDropZone Multiple="true" Accept="image/*,.pdf" MaxFileSize="5_000_000" MaxFiles="5" OnUpload="SubirAsync" />
<FormField Label="Rating" Group="true"><Rating @bind-Value="opinion.Estrellas" AllowHalf="true" /></FormField>
<RangeSlider @bind-Lower="filtro.Desde" @bind-Upper="filtro.Hasta" Min="0" Max="250" MarkStep="50" />

@code {
    private async Task SubirAsync(FileUploadEventArgs e)
    {
        await using var destino = File.Create(ruta);
        await e.CopyToAsync(destino);   // in chunks, with progress and e.CancellationToken
        // or e.OpenReadStream() + HttpClient; e.Fail("reason") to mark it as failed
    }
}
```

**`FileDropZone`** (`FormControlBase<IReadOnlyList<IBrowserFile>?>`). A transparent `InputFile` over the box receives the
click and the dropped files (the browser handles the drag; the zone only changes its look with `dragenter`/`dragleave`).
Each selection adds a `FileDropZoneItem` to `Files` (state, progress, error, thumbnail and a free `Tag`) and notifies
with `OnFilesAdded`; those that do not meet `Accept`, `MaxFileSize` or `MaxFiles` are left as `Rejected`, with the reason.
With `AutoUpload` (the default), the accepted ones are uploaded in parallel by calling `OnUpload` once per file (without
blocking the `InputFile` event); otherwise, with `UploadAsync()`. Progress is reported with `ReportProgress` (or only with
`CopyToAsync`) and rendered with a native `<progress>`; the file's button cancels its `CancellationToken`. An exception in
the handler marks the file as `Failed` with a generic message (the exception's message is not shown); `Fail(mensaje)` sets
a custom one. With a single file (`MaxFiles="1"` or without `Multiple`) the new one replaces the previous. 
`Variant="FileDropZoneVariant.Image"`: the image fills the zone with "Change picture" and remove. Thumbnails with
`RequestImageFileAsync` (the browser shrinks them; `PreviewMaxSize`) as `data:` URLs (CSP: `img-src 'self' data:`, already in
the recommended policy). `@bind-Value` receives the accepted files that are neither cancelled nor failed, or `null` if
there are none (`[Required]` is enough). When released, it cancels the uploads in progress.

**`Rating<T>`** (`Ph4InputBase<T>`, numeric). Each value (1…`Max`, or in steps of 0.5 with `AllowHalf`) is a hidden radio
with an accessible name ("3.5 of 5") and a label covering the star or its half; the group is `role="radiogroup"`, so the
keyboard works as it does with radios. The half star is drawn by clipping the filled icon over the empty one (`Icon`,
`EmptyIcon`; by default, Feather stars in SVG). `ReadOnly`: `role="img"` with the summary. `Clearable`: clicking the
selected star clears the value. Without `@bind-Value` it serves to display a value. In a `FormField`, `Group="true"` (the
label becomes the group's legend).

**`RangeSlider<T>`** (`FormControlBase<T>`, numeric). Each handle is a native `<input type="range">` (an internal
`InputBase`: `name`, conversion, `aria-invalid` and validation like any `Input*`); in the double one, the two overlap on
the track. `Min`/`Max`/`Step` limits (0, 100 and 1, as in noUiSlider; the same names as in `FormRange`, `InputQuantity` or
`DatePicker`); `@bind-Lower`/`@bind-Upper` are the values of the double one and do not cross. `Tooltips`,
`MarkStep`/`MarkLabels` (marks evenly spread: use a divisor of the range), `Format`, `Color`, `Track` (`Slim`, `Medium`,
`Large`), `Handle` (`Circle`, `Square`), `SolidHandle`, `Immediate` (values while dragging; without it, the tooltip changes
while dragging and the value on release), `LowerLabel`/`UpperLabel`. The coloured span and the tooltips are positioned by
`RangeSlider.razor.js`, which sets `--p4b-range-start`/`--p4b-range-end` through the CSSOM (without `style` attributes) and
prevents the handles from crossing while dragging; it loads on the first interactive render and is released in
`DisposeAsync`.

**Styles.** `p4b-*` classes from the provider (block "FileDropZone, Rating and RangeSlider (#23)"), with the measurements
of the original plugins: in the Phoenix theme, `Styles/ph4blazor/_forms-advance.scss` (Phoenix theme variables, colours
with `$theme-colors`); in the Bootstrap theme, its section of `ph4blazor-compat.css`. The `RecursosDelTema*` tests check
that they exist.

## Bases for new components (#21–#24, #72)

Both bases have the `Disabled` and `ReadOnly` parameters (#124) and expose them as `IsDisabled`/`IsReadOnly`. Blazor matches
parameter names case-insensitively, so the consumer's `disabled`/`readonly` attribute also reaches those parameters and is
**not** in `AdditionalAttributes`. That is why each control must render `disabled="@IsDisabled"` (and
`readonly="@IsReadOnly"` if it has text) on its element, after `@attributes`.

There are two bases, depending on whether the component wraps a Blazor `Input*` or renders its own markup:

1. **`FormControlBase<TValue>`** (wrappers): a `Ph4ComponentBase` with `Value`/`ValueChanged`/`ValueExpression` that
   renders a Blazor `Input*` with the theme classes. It receives `EditContext`, `FormFieldContext` and `InputGroup` as
   cascading parameters, and provides `ControlId`, `DescribedBy`, `CurrentSize`, `Placeholder` (the label in a
   `FloatingLabel`), `IsInvalid` and `ControlClass`. Useful when Blazor already has the control (`FormInput`, `FormSelect`…).
2. **`Ph4InputBase<TValue>`** (own markup): a Blazor `InputBase<TValue>` (conversion, `name` for Static SSR,
   `NotifyFieldChanged`, `aria-invalid`) with `StyleProvider`, localized texts (`GetText`, `FormatText`, `Culture`),
   `InputId`, `DescribedBy`, `CurrentSize`, `IsInvalid`, `ControlClass(themeClasses)` and `IsStaticRendering`. In
   `OnParametersSet` it installs the class provider and registers the field in the `FormField`. Markup pattern:

   ```razor
   <input @attributes="AdditionalAttributes" id="@InputId" name="@NameAttributeValue"
          class="@ControlClass(StyleProvider.FormInput(CurrentSize))" aria-describedby="@DescribedBy"
          disabled="@IsDisabled" readonly="@IsReadOnly" @bind="CurrentValueAsString" />
   ```

Issue-by-issue guide:

- **#21 Select/MultiSelect**: done, see [Select and MultiSelect](#select-and-multiselect-21). `SelectBase` serves as an example
  of `Ph4InputBase` with a native control in Static SSR and its own markup with interactivity.
- **#22 DatePicker** (flatpickr): `Ph4InputBase<DateOnly?>`/`<DateTime?>`; in Static SSR, `<input type="date">` (like
  `FormDate`). Month and day names come from `Culture`; texts (today, clear) with new keys in `Ph4Texts`.
- **#23 FileDropZone, Rating, RangeSlider**: the *drop zone* can wrap `InputFile` with `FormControlBase` (it still needs
  interactivity to read files); `Rating` and `RangeSlider` on `Ph4InputBase` (native radios or `<input type="range">` in
  Static SSR, like `FormRange`). `InputQuantity` shows how to convert numbers without reflection (`NumericValue<T>`,
  AOT-compatible).
- **#24 Wizard**: done (one shared `EditContext` with partial validation per step), see
  [Multi-step form](#multi-step-form-wizard-24).
- **#72**: any new field inside a `FormField` gets its label, help, messages and id just by inheriting from one of the two
  bases.

## Select and MultiSelect (#21)

They replace Choices.js without third-party JavaScript. Both inherit from `SelectBase<TItem, TValue, TBound>` (over
`Ph4InputBase<TBound>`): `Select` binds to a `TValue` and `MultiSelect` to an `IReadOnlyList<TValue>`.

```razor
<FormField Label="Organizers">
    <MultiSelect Items="Organizadores" @bind-Value="Datos.Organizadores" Placeholder="Choose…" MaxItems="3" />
</FormField>

<FormField Label="City">
    <Select Items="Ciudades" ItemValue="c => (int?)c.Id" ItemText="c => c.Nombre"
            ItemGroup="c => c.Pais" @bind-Value="Datos.Ciudad" Clearable="true">
        <ItemTemplate>@context.Nombre <small class="text-body-tertiary">@context.Habitantes.ToString("N0")</small></ItemTemplate>
    </Select>
</FormField>
```

- **Items.** `Items` with `ItemValue` and `ItemText` (without them, the item is the value and its text is `ToString()`).
  `ItemGroup` groups them (`<optgroup>` in Static SSR) and `ItemDisabled` disables options. `ItemTemplate` renders the
  option and `SelectedItemTemplate` the chosen value (the tag in the multiple one).
- **Search.** `Searchable` (the default) filters ignoring case and accents, or with `Filter`. `Search(texto, token)` searches
  outside (server, API) with a `Debounce` wait (300 ms), `MinSearchLength` and cancellation of the previous search; chosen
  items are remembered even when they do not come back in the results.
- **New tags.** `AllowCreate` with `CreateItem(texto)` (returns the item, or `null` to reject it) and `OnItemCreated` to save
  it.
- **Multiple.** `HideSelected` (removes the chosen items from the list), `RemoveButtons` (a × on each tag), `MaxItems` and
  `RemoveLabel`. **Single:** `Clearable` and `ClearLabel`.
- **Long lists.** `Virtualize` with `ItemSize` (height of an option in px; 28 with both themes).
- **Keyboard** (ARIA *combobox* pattern with `aria-activedescendant`): arrows, PageUp/PageDown, Home/End (without search),
  Enter picks (or creates) without submitting the form, Escape closes, Tab leaves, and Backspace with an empty search
  removes the last tag. `OpenAsync`/`CloseAsync` and `IsOpen` from code.
- **Forms.** Inside a `FormField`/`FloatingLabel` it takes the id, label, help and messages; validation sets `is-invalid` on
  the box. With interactivity each chosen value goes in an `<input type="hidden">` with the field's `name`, so the form
  submits just as in Static SSR. `[Required]` does not fail with an empty list: for the multiple one, a custom attribute is
  needed (`AlMenosUno` in the demo).
- **Texts** (`Ph4Texts`): `SelectNoResults`, `SelectNoChoices`, `SelectSearching`, `SelectMinLength`, `SelectCreate`,
  `SelectMaxItems`, `SelectRemoveItem`, `SelectClear` and `ValidationSelect`.
- **Styles.** "Select and MultiSelect (#21)" block of `IStyleProvider` (`Select`, `SelectControl`, `SelectSearch`,
  `SelectTag`, `SelectTagRemove`, `SelectClear`, `SelectMenu`, `SelectList`, `SelectGroup`, `SelectGroupHeader`,
  `SelectOption`, `SelectStatus`): classes `p4b-select-*` in `Styles/ph4blazor/_select.scss` (Phoenix theme) and in the
  "Select (#21)" section of `ph4blazor-compat.css` (Bootstrap).

When adding classes to `IStyleProvider`, add a block of its own at the end of the interface (see
[components.md](components.md)) and check that they exist in the CSS of both themes (`RecursosDelTema*` tests).

## Multi-step form (Wizard, #24)

It replaces the template's `wizard.js`. It lives in `src/Phydelta.Ph4Blazor/Components/Wizard`; examples in
**Forms › Wizard** (`/formularios/asistente`).

```razor
<Wizard Model="Input" FormName="alta" OnFinish="Guardar" OnReset="() => Input = new()">
  <DataAnnotationsValidator />
  <WizardStep Title="Account" Icon="@IconoCuenta">
    <FormField Label="Email"><FormInput Type="email" @bind-Value="Input.Email" /></FormField>
  </WizardStep>
  <WizardStep Title="Profile" Optional="true">
    <InputText id="telefono" class="form-control" @bind-Value="Input.Telefono" />
  </WizardStep>
  <WizardStep Title="Payment" Fields="@(["Tarjeta"])">…</WizardStep>
  <WizardStep Title="Done" Final="true">Done! <WizardResetButton /></WizardStep>
</Wizard>

@code {
    [SupplyParameterFromForm(FormName = "alta")]
    private Alta? Input { get; set; }

    protected override void OnInitialized() => Input ??= new();
}
```

| Part | Markup | Notes |
| --- | --- | --- |
| `Wizard` | `form.card.theme-wizard` › `card-header` (`ul.nav.nav-wizard`) + `card-body` (`tab-content`) + `card-footer` (pager) | An `EditForm` (`Model` or `EditContext`, `FormName`, `Enhance`). `Vertical` (`nav-wizard-vertical-md` in a `col-md-3 order-md-1` column), `Breakpoint`, `Success` (`nav-wizard-success`), `ShowCheck` (mark on the completed steps) |
| `WizardStep` | `tab-pane` | `Title`, `Icon` (without it, the number), `Optional` ("Skip"), `Final` (confirmation after finishing, with no footer or going back), `Fields` |
| `WizardResetButton` | `btn btn-primary` | "Start over": `Wizard.ResetAsync()` + `OnReset` |

- **One `EditContext` for everything, and partial validation.** The validator goes in the content of the `Wizard`. "Next"
  calls `EditContext.NotifyFieldChanged` with each field of the step (not `Validate()`), so the validator only checks those
  fields and the messages of later steps do not appear early. Step fields: those of the theme controls it contains
  (`FormControlBase`, `Ph4InputBase` and `FormField For`, which register themselves in the `WizardStep` that reaches them
  through the cascade) and the names in `Fields` (model properties, for Blazor `Input*`). A step with no known fields does
  not block. A custom validator must handle `OnFieldChanged` (like `ValidadorDelAlta` in the demo); one that only handles
  `OnValidationRequested` does not run per step.
- **Finishing** validates the fields of all the steps that are not skipped (if one fails, it goes back to it), fires
  `OnFinish` (cancellable with `Cancel`) and moves to the `Final` step if there is one. Skipped steps are not validated.
- **Events.** `OnStepChanging` (`CurrentStep`, `NewStep`, `Navigation`: `Next`, `Previous`, `Skip`, `Jump`; cancellable)
  before each change, `ActiveIndexChanged` after it (`@bind-ActiveIndex`; changing it from outside goes to the step without
  validating) and `OnReset`. Public methods: `NextAsync`, `PreviousAsync`, `SkipAsync`, `GoToAsync`, `FinishAsync`,
  `ResetAsync`.
- **Indicator.** Ordered list with a name (`AriaLabel`); each step is a button with "Paso 2 de 4: Perfil, completado"
  (localizable texts), `aria-current="step"` on the current one and `aria-controls` pointing to its panel (`role="group"`).
  You can go back to any visited step; the following ones are disabled. Classes `done`/`complete`, as in `wizard.js`.
- **Focus and keyboard.** With interactivity, focus moves to the new panel; "Next" is the only submit button, so Enter
  in a field advances.
- **Static SSR.** With `FormName`, one POST per step: the current step, the furthest one, the skipped ones and whether it has
  finished go in hidden fields (`p4b-wizard-*`), and the buttons (also those of the indicator and `WizardResetButton`) are
  submit buttons with the action in `p4b-wizard-action` (`next`, `prev`, `skip`, `step-N`, `reset`); a hidden default
  button makes Enter mean "Next". The wizard reads that state with `[SupplyParameterFromForm]` and checks that the POST
  is its own (`p4b-wizard` = `FormName`): several wizards can coexist on the same page. All the steps are in the form (the
  inactive ones hidden), so the data from earlier steps travels in every POST. Skipped steps only count if the step is
  optional, and on finish everything is validated, so a tampered POST cannot skip validation. If the fields are in a custom
  component (like `PasosDelAlta` in the demo), their `name` comes from that expression (`Modelo.Email`): use
  `[SupplyParameterFromForm(FormName = …, Name = "Modelo")]`. An unchecked checkbox is not sent: do not give it `true` as a
  default value in the model.

## Render modes

| Component | Static SSR | Prerendering | Interactive |
| --- | --- | --- | --- |
| `FormField`, `FloatingLabel`, `InputGroup*`, `Form*` controls | ✔ (sent with the form; messages in the response to the POST) | ✔ | ✔ (validation on change) |
| `FormFile` | ✔ the file goes in the POST if the form is `multipart/form-data`; `OnChange` does not fire | ✔ | ✔ `OnChange` |
| `InputQuantity` | degrades: **no buttons** (the numeric field keeps the browser's arrows) | ✔ with buttons | ✔ |
| `FormRange` `Immediate` | ✔ (no update while dragging) | ✔ | ✔ |
| `InputPassword` | degrades: no show button | ✔ | ✔ |
| `DatePicker`, `DateRangePicker` | degrades: native `<input type="date">`/`datetime-local`/`time` with `name` (the range, `{nombre}.Start` and `{nombre}.End`) | ✔ | ✔ pop-up or inline calendar |
| `DateCalendar` | degrades: read-only month | ✔ | ✔ |
| `Select`, `MultiSelect` | degrades: native `<select>` (`multiple`, `<optgroup>`) with `name`; no search or templates | ✔ interactive markup with the values in hidden fields (sent the same way) | ✔ (search, tags, keyboard; click outside with the support JS module) |
| `ThemeFieldCssClassProvider`, `FieldValidationClasses`, `FormValidationMessage`, `FormValidationSummary` | ✔ | ✔ | ✔ |
| `Wizard`, `WizardStep`, `WizardResetButton` | ✔ with `FormName` (one POST per step); without it the step cannot change | ✔ | ✔ (focus moves to the new panel) |
| `FileDropZone` | degrades: `<input type="file" class="form-control">` with `Name`, `Multiple` and `Accept` (sent with a `multipart/form-data` form); **requires interactivity** for dragging, thumbnails, limits, progress and events | ✔ zone (a file chosen before interactivity is not processed) | ✔ |
| `Rating` | degrades: **native radios** with the number (`form-check-inline`) sent with the form; `ReadOnly` is the same for all | ✔ (hidden radios with keyboard; the stars update with interactivity) | ✔ |
| `RangeSlider` | degrades: native `form-range` (two, with their label in the double one) and marks in a `<datalist>`; no coloured span or tooltips | ✔ (interactive markup; the JS arrives with interactivity) | ✔ (`RangeSlider.razor.js`) |
