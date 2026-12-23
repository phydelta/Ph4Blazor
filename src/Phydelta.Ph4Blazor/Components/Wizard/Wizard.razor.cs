using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Step-by-step form (without JavaScript): an <see cref="EditForm"/> in a card
/// <c>theme-wizard</c> with the progress indicator (<c>nav-wizard</c>), the child <see cref="WizardStep"/>s and the
/// "Previous" (es: "Anterior"), "Skip" (es: "Saltar") and "Next" (es: "Siguiente") / "Finish" (es: "Finalizar") buttons. Each step is validated before moving on.
/// </summary>
/// <example>
/// <code>
/// &lt;Wizard Model="Input" FormName="signup" OnFinish="Save"&gt;
///   &lt;DataAnnotationsValidator /&gt;
///   &lt;WizardStep Title="Account"&gt;
///     &lt;FormField Label="Email"&gt;&lt;FormInput @bind-Value="Input.Email" /&gt;&lt;/FormField&gt;
///   &lt;/WizardStep&gt;
///   &lt;WizardStep Title="Profile" Optional="true"&gt;…&lt;/WizardStep&gt;
///   &lt;WizardStep Title="Done" Final="true"&gt;Ready!&lt;/WizardStep&gt;
/// &lt;/Wizard&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Validation per step.</b> A single <see cref="Microsoft.AspNetCore.Components.Forms.EditContext"/> (from
/// <see cref="Model"/> or <see cref="EditContext"/>) for the whole wizard; the validator (e.g.
/// <see cref="DataAnnotationsValidator"/>) goes in <see cref="ChildContent"/>. When pressing "Next" only the
/// fields of the current step are validated (with <see cref="EditContext.NotifyFieldChanged"/>, so the messages of the next steps
/// do not appear too early): those of the theme's controls it contains (<see cref="FormControlBase{TValue}"/>,
/// <see cref="Ph4InputBase{TValue}"/> and <see cref="FormField.For"/>, which register themselves) and those of
/// <see cref="WizardStep.Fields"/>. A step without known fields does not block. On finishing, the fields of all
/// the steps not skipped are validated; if any fails, the wizard goes back to that step. A validator that only responds to
/// <see cref="EditContext.Validate"/> (not <c>OnFieldChanged</c>) does not run per step: check it in
/// <see cref="OnStepChanging"/> or <see cref="OnFinish"/>.</para>
/// <para><b>Steps.</b> <see cref="WizardStep.Optional"/> adds "Skip" (without validating); <see cref="WizardStep.Final"/> is
/// the confirmation step shown after <see cref="OnFinish"/>, without footer or going back.
/// In the indicator you can go back to any step already visited; the following ones are disabled.</para>
/// <para><b>Events.</b> <see cref="OnStepChanging"/> (cancelable) before each step change, <see cref="OnFinish"/>
/// (cancelable) with the validated form, <see cref="ActiveIndexChanged"/> afterwards (<c>@bind-ActiveIndex</c>) and
/// <see cref="OnReset"/> when starting over.</para>
/// <para><b>Accessibility.</b> The indicator is an ordered list with a name (<see cref="AriaLabel"/>); each step is a
/// button with its position, title and status ("Step 2 of 4: Profile, completed" (es: "Paso 2 de 4: Perfil, completado")), <c>aria-current="step"</c> on the current one
/// and <c>aria-controls</c> to its panel (<c>role="group"</c>, named by the button). When changing step with interactivity,
/// focus moves to the new panel. Enter in a field is equivalent to "Next".</para>
/// <para><b>Render modes.</b> Works in <b>Static SSR</b> if it has <see cref="FormName"/>: one POST per step, with the
/// current step, the furthest one, the skipped ones and whether it has finished in hidden fields, and the buttons (also those of the
/// indicator) as submit buttons with their action. All steps are in the form (the inactive ones hidden), so
/// the data of the previous steps travels in each POST. The page receives the model with
/// <c>[SupplyParameterFromForm(FormName = …)]</c> like any <see cref="EditForm"/>. Without <see cref="FormName"/>, in
/// Static SSR it is not possible to change step. In prerendering the markup is the interactive one.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;form&gt;</c> (the card).</para>
/// </remarks>
public partial class Wizard
{
    /// <summary>Name of the hidden field with the <see cref="FormName"/> of the wizard that is submitted (Static SSR).</summary>
    public const string FormFieldName = "p4b-wizard";

    /// <summary>Name of the hidden field with the index of the current step (Static SSR).</summary>
    public const string StepFieldName = "p4b-wizard-step";

    /// <summary>Name of the hidden field with the index of the furthest step reached (Static SSR).</summary>
    public const string FurthestFieldName = "p4b-wizard-furthest";

    /// <summary>Name of the hidden field with the indexes of the skipped steps, separated by spaces (Static SSR).</summary>
    public const string SkippedFieldName = "p4b-wizard-skipped";

    /// <summary>Name of the hidden field that indicates whether the wizard has finished (Static SSR).</summary>
    public const string FinishedFieldName = "p4b-wizard-finished";

    /// <summary>
    /// Name of the submit buttons (Static SSR); their value is the action: <c>next</c>, <c>prev</c>, <c>skip</c>,
    /// <c>reset</c> or <c>step-N</c> (go to step N, from 0).
    /// </summary>
    public const string ActionFieldName = "p4b-wizard-action";

    internal const string ActionNext = "next";
    internal const string ActionPrevious = "prev";
    internal const string ActionSkip = "skip";
    internal const string ActionReset = "reset";
    internal const string ActionGoTo = "step-";

    private readonly List<WizardStep> _steps = [];
    private readonly HashSet<WizardStep> _skipped = [];
    private readonly object _placeholderModel = new();
    private EditContext? _ownEditContext;
    private object? _ownModel;
    private int _current;
    private int _furthest;
    private bool _finished;
    private bool _initialized;
    private int _lastActiveIndex;
    private bool _restored;
    private bool _focusPending;

    [CascadingParameter] private ThemeSettings? ThemeSettings { get; set; }

    // State submitted in Static SSR (null with interactivity or if another form was submitted).
    [SupplyParameterFromForm(Name = FormFieldName)] private string? PostedForm { get; set; }

    [SupplyParameterFromForm(Name = StepFieldName)] private int? PostedStep { get; set; }

    [SupplyParameterFromForm(Name = FurthestFieldName)] private int? PostedFurthest { get; set; }

    [SupplyParameterFromForm(Name = SkippedFieldName)] private string? PostedSkipped { get; set; }

    [SupplyParameterFromForm(Name = FinishedFieldName)] private bool? PostedFinished { get; set; }

    [SupplyParameterFromForm(Name = ActionFieldName)] private string? PostedAction { get; set; }

    /// <summary>The <see cref="WizardStep"/>s and the form validator (e.g. <see cref="DataAnnotationsValidator"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Form model. Use this or <see cref="EditContext"/>; without either, a form without a model.</summary>
    [Parameter] public object? Model { get; set; }

    /// <summary>The <see cref="Microsoft.AspNetCore.Components.Forms.EditContext"/> of the form (instead of <see cref="Model"/>).</summary>
    [Parameter] public EditContext? EditContext { get; set; }

    /// <summary>
    /// Name of the form (the <see cref="EditForm.FormName"/>). Essential in Static SSR: with it each step is a
    /// POST that arrives at this wizard.
    /// </summary>
    [Parameter] public string? FormName { get; set; }

    /// <summary>Enhanced submission in Static SSR (<see cref="EditForm.Enhance"/>): the page does not reload. Default <see langword="true"/>.</summary>
    [Parameter] public bool Enhance { get; set; } = true;

    /// <summary>Index (from 0) of the current step. Use <c>@bind-ActiveIndex</c>; changing it from outside goes to that step without validating.</summary>
    [Parameter] public int ActiveIndex { get; set; }

    /// <summary>Raised after changing step, with the new index.</summary>
    [Parameter] public EventCallback<int> ActiveIndexChanged { get; set; }

    /// <summary>Before changing step (after validating the current one if moving forward). Cancelable with <see cref="WizardStepChangingEventArgs.Cancel"/>.</summary>
    [Parameter] public EventCallback<WizardStepChangingEventArgs> OnStepChanging { get; set; }

    /// <summary>
    /// When "Finish" is pressed with all steps valid. Cancelable with <see cref="WizardFinishEventArgs.Cancel"/>; if not
    /// canceled, the wizard goes to the <see cref="WizardStep.Final"/> step (if there is one).
    /// </summary>
    [Parameter] public EventCallback<WizardFinishEventArgs> OnFinish { get; set; }

    /// <summary>When starting over (<see cref="ResetAsync"/> or <see cref="WizardResetButton"/>): the page may clear the model.</summary>
    [Parameter] public EventCallback OnReset { get; set; }

    /// <summary>Progress indicator in a column, next to the steps (<i>vertical wizard</i>).</summary>
    [Parameter] public bool Vertical { get; set; }

    /// <summary>
    /// Breakpoint from which the vertical indicator goes in a column and, horizontally, from which the step
    /// titles are visible. Default <c>md</c>.
    /// </summary>
    [Parameter] public Breakpoint Breakpoint { get; set; } = Breakpoint.Medium;

    /// <summary>
    /// Completed steps with the success color (<c>nav-wizard-success</c>) instead of the primary one. Default: in
    /// horizontal yes, in vertical no.
    /// </summary>
    [Parameter] public bool? Success { get; set; }

    /// <summary>
    /// Completed mark instead of the icon on the steps already done. Default: in vertical yes, in horizontal
    /// no.
    /// </summary>
    [Parameter] public bool? ShowCheck { get; set; }

    /// <summary>Text of the "Previous" button. Without a value, the localized one (<see cref="Ph4TextKeys.Previous"/>).</summary>
    [Parameter] public string? PreviousText { get; set; }

    /// <summary>Text of the "Next" button. Without a value, the localized one (<see cref="Ph4TextKeys.Next"/>).</summary>
    [Parameter] public string? NextText { get; set; }

    /// <summary>Text of the last step's button. Without a value, the localized one (<see cref="Ph4TextKeys.WizardFinish"/>).</summary>
    [Parameter] public string? FinishText { get; set; }

    /// <summary>Text of the "Skip" button of optional steps. Without a value, the localized one (<see cref="Ph4TextKeys.WizardSkip"/>).</summary>
    [Parameter] public string? SkipText { get; set; }

    /// <summary>Text under the title of an optional step. Without a value, the localized one (<see cref="Ph4TextKeys.WizardOptional"/>).</summary>
    [Parameter] public string? OptionalText { get; set; }

    /// <summary>Accessible name of the progress indicator. Without a value, the localized one (<see cref="Ph4TextKeys.WizardProgressLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>The steps, in order.</summary>
    public IReadOnlyList<WizardStep> Steps => _steps;

    /// <summary>Index (from 0) of the current step.</summary>
    public int CurrentIndex => _steps.Count == 0 ? 0 : Math.Clamp(_current, 0, _steps.Count - 1);

    /// <summary>The current step, or <see langword="null"/> if there are no steps.</summary>
    public WizardStep? Current => _steps.Count == 0 ? null : _steps[CurrentIndex];

    /// <summary>Whether it has finished ("Finish" was pressed and <see cref="OnFinish"/> did not cancel it).</summary>
    public bool IsFinished => _finished;

    /// <summary>The <see cref="Microsoft.AspNetCore.Components.Forms.EditContext"/> in use.</summary>
    public EditContext CurrentEditContext => EditContext ?? _ownEditContext!;

    private bool IsRtl => ThemeSettings?.IsRtl == true;

    private bool IsOnFinal => _finished && Current is { Final: true };

    // Last step with data: the next one does not exist or is the final one.
    private bool IsLastStep => CurrentIndex + 1 >= _steps.Count || _steps[CurrentIndex + 1].Final;

    private bool ShowFooter => _steps.Count > 0 && Current is { Final: false };

    private bool CanGoBack => CurrentIndex > 0 && !IsOnFinal;

    private string SkippedValue => string.Join(' ', _skipped.Select(p => _steps.IndexOf(p))
        .Where(i => i >= 0).Order().Select(i => i.ToString(CultureInfo.InvariantCulture)));

    private Dictionary<string, object> FormAttributes
    {
        get
        {
            var atributos = AdditionalAttributes is null ? new Dictionary<string, object>() : new Dictionary<string, object>(AdditionalAttributes);
            atributos["class"] = CombineClass(StyleProvider.Wizard())!;
            if (Id is not null)
            {
                atributos["id"] = Id;
            }

            if (CombineStyle((string?)null) is { } estilo)
            {
                atributos["style"] = estilo;
            }

            return atributos;
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (EditContext is not null && Model is not null)
        {
            throw new InvalidOperationException($"{nameof(Wizard)} requires {nameof(Model)} or {nameof(EditContext)}, not both.");
        }

        if (EditContext is null)
        {
            var modelo = Model ?? _placeholderModel;
            if (_ownEditContext is null || !ReferenceEquals(modelo, _ownModel))
            {
                _ownModel = modelo;
                _ownEditContext = new EditContext(modelo);
            }
        }

        if (!_initialized || ActiveIndex != _lastActiveIndex)
        {
            _initialized = true;
            _lastActiveIndex = ActiveIndex;
            SetCurrent(ActiveIndex);
        }

        RestorePostedState();
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_focusPending && RendererInfo.IsInteractive && Current is { } paso)
        {
            _focusPending = false;
            await paso.FocusAsync();
        }
    }

    /// <summary>
    /// Validates the current step and moves to the next one (on the last one, it finishes: see <see cref="FinishAsync"/>). Returns whether
    /// the step changed or it finished.
    /// </summary>
    public async Task<bool> NextAsync()
    {
        if (Current is null || IsOnFinal)
        {
            return false;
        }

        if (!ValidateStep(CurrentIndex))
        {
            return false;
        }

        _skipped.Remove(Current);
        return IsLastStep ? await FinishCoreAsync() : await MoveToAsync(CurrentIndex + 1, WizardNavigation.Next);
    }

    /// <summary>Goes back to the previous step without validating. Returns whether the step changed.</summary>
    public Task<bool> PreviousAsync() =>
        CanGoBack ? MoveToAsync(CurrentIndex - 1, WizardNavigation.Previous) : Task.FromResult(false);

    /// <summary>
    /// Skips the current step if it is <see cref="WizardStep.Optional"/> (without validating it; not validated on finish). Returns
    /// whether the step changed or it finished.
    /// </summary>
    public async Task<bool> SkipAsync()
    {
        if (Current is not { Optional: true } paso || IsOnFinal)
        {
            return false;
        }

        _skipped.Add(paso);
        if (IsLastStep)
        {
            return await FinishCoreAsync();
        }

        if (await MoveToAsync(CurrentIndex + 1, WizardNavigation.Skip))
        {
            return true;
        }

        _skipped.Remove(paso);
        return false;
    }

    /// <summary>
    /// Goes to step <paramref name="index"/> if it has already been visited (like a click on the indicator). If it is further on,
    /// first validates the intermediate non-skipped steps. Returns whether the step changed.
    /// </summary>
    public async Task<bool> GoToAsync(int index)
    {
        if (!CanGoTo(index) || index == CurrentIndex)
        {
            return false;
        }

        for (var i = CurrentIndex; i < index; i++)
        {
            if (!_skipped.Contains(_steps[i]) && !ValidateStep(i))
            {
                if (i != CurrentIndex)
                {
                    await MoveToAsync(i, WizardNavigation.Jump);
                }

                return false;
            }
        }

        return await MoveToAsync(index, WizardNavigation.Jump);
    }

    /// <summary>
    /// Finishes from the current step: validates all non-skipped steps (if any fails, goes to it), raises
    /// <see cref="OnFinish"/> and, if not canceled, goes to the <see cref="WizardStep.Final"/> step. Returns whether it finished.
    /// </summary>
    public Task<bool> FinishAsync() => Current is null || IsOnFinal ? Task.FromResult(false) : FinishCoreAsync();

    /// <summary>
    /// Starts over: first step, without completed or skipped steps, and raises <see cref="OnReset"/> (the model is not
    /// touched: clear it in <see cref="OnReset"/> if needed).
    /// </summary>
    public async Task ResetAsync()
    {
        _skipped.Clear();
        _finished = false;
        _furthest = 0;
        SetCurrent(0);
        _focusPending = RendererInfo.IsInteractive;
        StateHasChanged();
        await OnReset.InvokeAsync();
        await ActiveIndexChanged.InvokeAsync(0);
    }

    internal bool IsActive(WizardStep step) => _steps.Count > 0 && _steps[CurrentIndex] == step;

    internal bool IsSkipped(WizardStep step) => _skipped.Contains(step);

    internal int IndexOf(WizardStep step) => _steps.IndexOf(step);

    internal void Register(WizardStep step)
    {
        // As with TabPanel: the steps register when created, during the render of ChildContent.
        var anterior = Current;
        _steps.Add(step);
        RestorePostedState();
        RefreshIfChanged(anterior);
        StateHasChanged();
    }

    internal void Unregister(WizardStep step)
    {
        var anterior = Current;
        if (_steps.Remove(step))
        {
            _skipped.Remove(step);
            RefreshIfChanged(anterior);
            StateHasChanged();
        }
    }

    // A step can be clicked in the indicator if it has already been visited, is not the final one, and the wizard has not finished with a final step.
    internal bool CanGoTo(int index) =>
        index >= 0 && index < _steps.Count && index <= _furthest && !_steps[index].Final && !IsOnFinal;

    // "done" for the steps before the current one and "complete" for those before those (the line that joins them).
    // If it finishes without a final step, the last one is also done.
    private bool FinishedWithoutFinal => _finished && Current is { Final: false };

    private bool IsDone(int index) =>
        !_skipped.Contains(_steps[index]) && (index < CurrentIndex || (FinishedWithoutFinal && index == CurrentIndex));

    private string NavLinkClass(int index) => new CssBuilder(StyleProvider.WizardNavLink(Vertical, Breakpoint,
            done: IsDone(index), complete: index + 1 < CurrentIndex || (FinishedWithoutFinal && index < CurrentIndex)))
        .AddClass("active", index == CurrentIndex)
        .Build()!;

    private string StepLabel(int index)
    {
        var paso = _steps[index];
        var texto = FormatText(Ph4TextKeys.WizardStepLabel, index + 1, _steps.Count, paso.Title);
        if (IsDone(index))
        {
            texto = FormatText(Ph4TextKeys.WizardStepCompleted, texto);
        }
        else if (paso.Optional)
        {
            texto = FormatText(Ph4TextKeys.WizardStepOptional, texto);
        }

        return texto;
    }

    private async Task HandleSubmitAsync(EditContext context)
    {
        // With interactivity the submission is always "Next" (Enter or the button); in Static SSR, the button action.
        var accion = PostedAction ?? ActionNext;
        PostedAction = null;
        _restored = true;
        switch (accion)
        {
            case ActionPrevious:
                await PreviousAsync();
                break;
            case ActionSkip:
                await SkipAsync();
                break;
            case ActionReset:
                await ResetAsync();
                break;
            case { } paso when paso.StartsWith(ActionGoTo, StringComparison.Ordinal)
                && int.TryParse(paso.AsSpan(ActionGoTo.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var indice):
                await GoToAsync(indice);
                break;
            default:
                await NextAsync();
                break;
        }
    }

    private Task OnStepClickAsync(int index) => GoToAsync(index);

    private Task OnPreviousClickAsync() => PreviousAsync();

    private Task OnSkipClickAsync() => SkipAsync();

    private async Task<bool> FinishCoreAsync()
    {
        for (var i = 0; i < _steps.Count; i++)
        {
            var paso = _steps[i];
            if (paso.Final || _skipped.Contains(paso) || ValidateStep(i))
            {
                continue;
            }

            if (i != CurrentIndex)
            {
                await MoveToAsync(i, WizardNavigation.Jump);
            }

            return false;
        }

        var args = new WizardFinishEventArgs(CurrentEditContext);
        await OnFinish.InvokeAsync(args);
        if (args.Cancel)
        {
            return false;
        }

        _finished = true;
        var final = _steps.FindIndex(CurrentIndex, p => p.Final);
        if (final < 0)
        {
            StateHasChanged();
            return true;
        }

        var anterior = CurrentIndex;
        SetCurrent(final);
        _focusPending = RendererInfo.IsInteractive;
        StateHasChanged();
        if (final != anterior)
        {
            await ActiveIndexChanged.InvokeAsync(final);
        }

        return true;
    }

    private async Task<bool> MoveToAsync(int index, WizardNavigation navigation)
    {
        var args = new WizardStepChangingEventArgs(CurrentIndex, index, navigation, CurrentEditContext);
        await OnStepChanging.InvokeAsync(args);
        if (args.Cancel)
        {
            StateHasChanged();
            return false;
        }

        SetCurrent(index);
        _focusPending = RendererInfo.IsInteractive;
        StateHasChanged();
        await ActiveIndexChanged.InvokeAsync(index);
        return true;
    }

    private void SetCurrent(int index)
    {
        var anterior = Current;
        _current = Math.Max(0, index);
        _furthest = Math.Max(_furthest, _current);
        RefreshIfChanged(anterior);
    }

    private void RefreshIfChanged(WizardStep? anterior)
    {
        var actual = Current;
        if (anterior != actual)
        {
            anterior?.Refresh();
            actual?.Refresh();
        }
    }

    // Validates only the fields of the step: NotifyFieldChanged makes the validator (DataAnnotationsValidator or a custom one
    // that handles OnFieldChanged) check each field without touching those of the other steps.
    private bool ValidateStep(int index)
    {
        var contexto = CurrentEditContext;
        var campos = _steps[index].GetFields(contexto);
        foreach (var campo in campos)
        {
            contexto.NotifyFieldChanged(campo);
        }

        return campos.All(campo => !contexto.GetValidationMessages(campo).Any());
    }

    // Static SSR: restores the state of the hidden fields if the POST belongs to this wizard. The steps register
    // after the first OnParametersSet, so it also applies when registering each one (limited to those present).
    private void RestorePostedState()
    {
        if (_restored || FormName is null || !string.Equals(PostedForm, FormName, StringComparison.Ordinal) || PostedStep is null)
        {
            return;
        }

        var anterior = Current;
        _furthest = Math.Max(0, PostedFurthest ?? 0);
        _current = Math.Clamp(PostedStep.Value, 0, _furthest);
        _finished = PostedFinished == true;
        _skipped.Clear();
        foreach (var texto in (PostedSkipped ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            // Optional steps only: a tampered POST cannot skip a required one.
            if (int.TryParse(texto, NumberStyles.None, CultureInfo.InvariantCulture, out var i) && i < _steps.Count && _steps[i].Optional)
            {
                _skipped.Add(_steps[i]);
            }
        }

        // It is considered restored once all the steps up to the most advanced one are there.
        _restored = _steps.Count > _furthest;
        RefreshIfChanged(anterior);
    }
}
