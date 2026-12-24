using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Base of the authentication forms (<see cref="SignInForm"/>, <see cref="SignUpForm"/>,
/// <see cref="ForgotPasswordForm"/>, <see cref="ResetPasswordForm"/>, <see cref="TwoFactorForm"/>, and
/// <see cref="LockScreenForm"/>): a named <see cref="EditForm"/> (<see cref="FormName"/>), validation with
/// DataAnnotations, and the <typeparamref name="TModel"/> model, which the application connects to its logic
/// (Identity, OIDC, an API...) through <see cref="OnValidSubmit"/>.
/// </summary>
/// <typeparam name="TModel">Form model (for example <see cref="SignInModel"/>, or a derived class).</typeparam>
/// <remarks>
/// <para><b>Static SSR</b> (the pattern of the account pages in the Identity template): the page declares the model
/// with <c>[SupplyParameterFromForm(FormName = "…")]</c>, using the same form name as <see cref="FormName"/> and a
/// property named like <see cref="ModelName"/> (by default <c>Input</c>), and passes it to the form in
/// <see cref="Model"/>. On submit, Blazor fills the model with the fields (<c>Input.Email</c>…), validates them, and
/// calls <see cref="OnValidSubmit"/> in the same POST request (with the antiforgery token that
/// <see cref="EditForm"/> adds):</para>
/// <code>
/// [SupplyParameterFromForm(FormName = "signin")]
/// private SignInModel? Input { get; set; }
///
/// protected override void OnInitialized() =&gt; Input ??= new();
///
/// &lt;SignInForm Model="Input" OnValidSubmit="SignInAsync" /&gt;
/// </code>
/// <para><b>Interactive</b>: the same works without changes (submission is handled by the circuit or WebAssembly); the
/// model can be omitted and the form uses its own, which arrives in <see cref="OnValidSubmit"/>. The forms add
/// enhancements that need interactivity (showing the password, moving between checkboxes in
/// <see cref="TwoFactorForm"/>), which in Static SSR are either not rendered or stay in their HTML version.</para>
/// <para>Errors are shown with <c>is-invalid</c>, <c>aria-invalid</c>, and a message linked with
/// <c>aria-describedby</c>; <see cref="Message"/> is for a general error (such as "Invalid credentials.").
/// <see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/>, and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;form&gt;</c>. Field ids are <c>{FormName}-{field}</c> (for example <c>signin-email</c>).</para>
/// </remarks>
public abstract partial class AuthFormBase<TModel>
{
    private EditContext? _editContext;
    private TModel? _ownModel;

    // DataAnnotationsValidator between two ValidationCultureScope: the messages in the culture of a Ph4Culture
    // (ADR-007). With the render constructor because ValidationCultureScope is internal. Without client-side validation
    // in Static SSR (.NET 11): its rules are written when rendering, outside the culture scope, and do not paint the
    // messages where FormField expects them; in Static SSR validation still happens on the server, on the POST.
    private protected static readonly RenderFragment Validator = builder =>
    {
        builder.OpenComponent<ValidationCultureScope>(0);
        builder.CloseComponent();
        builder.OpenComponent<DataAnnotationsValidator>(1);
#if NET11_0_OR_GREATER
        builder.AddComponentParameter(2, nameof(DataAnnotationsValidator.DisableClientValidation), true);
#endif
        builder.CloseComponent();
        builder.OpenComponent<ValidationCultureScope>(3);
        builder.AddComponentParameter(4, nameof(ValidationCultureScope.End), true);
        builder.CloseComponent();
    };

    /// <summary>
    /// Form model. In Static SSR, the page's model with <c>[SupplyParameterFromForm]</c>; if not given, the form
    /// uses its own (only useful with interactivity).
    /// </summary>
    [Parameter] public TModel? Model { get; set; }

    /// <summary>Called when the form is submitted with valid data, with the model.</summary>
    [Parameter] public EventCallback<TModel> OnValidSubmit { get; set; }

    /// <summary>
    /// Form name (<see cref="EditForm.FormName"/>): the one from <c>[SupplyParameterFromForm(FormName = …)]</c> in
    /// Static SSR. Each form has a default (<c>signin</c>, <c>signup</c>…); change it if there are two on the same page.
    /// </summary>
    [Parameter] public string FormName { get; set; } = "";

    /// <summary>
    /// Prefix of the submitted field names (<c>{ModelName}.Email</c>…): the name of the page's property with
    /// <c>[SupplyParameterFromForm]</c> (or its <c>Name</c>). Default <c>Input</c>, as in the Identity template.
    /// </summary>
    [Parameter] public string ModelName { get; set; } = "Input";

    /// <summary>Submission with Blazor's enhanced navigation (<see cref="EditForm.Enhance"/>) in Static SSR.</summary>
    [Parameter] public bool Enhance { get; set; }

    /// <summary>
    /// Form title (an <c>&lt;h1&gt;</c>). Without a value, the localized text of each form
    /// (<see cref="DefaultTitle"/>); an empty string removes it.
    /// </summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>
    /// Subtitle or explanation below the title. Without a value, the localized text of each form
    /// (<see cref="DefaultSubtitle"/>); an empty string removes it.
    /// </summary>
    [Parameter] public string? Subtitle { get; set; }

    /// <summary>Custom header instead of <see cref="Title"/> and <see cref="Subtitle"/>.</summary>
    [Parameter] public RenderFragment? HeaderContent { get; set; }

    /// <summary>General message (for example the sign-in error), in an alert above the fields.</summary>
    [Parameter] public string? Message { get; set; }

    /// <summary>Color of the <see cref="Message"/> alert. Default <see cref="Color.Danger"/>.</summary>
    [Parameter] public Color MessageColor { get; set; } = Color.Danger;

    /// <summary>
    /// External providers (buttons such as "Sign in with Google"; in Static SSR, buttons of a custom form or links to
    /// the application's endpoints), shown above the form with a divider. Only in the forms that support them
    /// (sign-in and sign-up).
    /// </summary>
    [Parameter] public RenderFragment? Providers { get; set; }

    /// <summary>Text of the divider between <see cref="Providers"/> and the form. Without a value, the localized text (<see cref="Ph4TextKeys.AuthDivider"/>); an empty string removes it.</summary>
    [Parameter] public string? DividerText { get; set; }

    /// <summary>Additional fields or content, just before the submit button (inside the form).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Custom footer instead of the one for each form (links to create an account, help, etc.).</summary>
    [Parameter] public RenderFragment? FooterContent { get; set; }

    /// <summary>
    /// Submit button text. Without a value, the localized text of each form (<see cref="DefaultSubmitText"/>).
    /// </summary>
    [Parameter] public string? SubmitText { get; set; }

    [CascadingParameter] private AuthLayoutContext? Layout { get; set; }

    /// <summary>Default title (localized with <see cref="Ph4ComponentBase.GetText(string)"/>).</summary>
    protected virtual string? DefaultTitle => null;

    /// <summary>Default subtitle (localized).</summary>
    protected virtual string? DefaultSubtitle => null;

    /// <summary>Default submit button text (localized).</summary>
    protected virtual string? DefaultSubmitText => null;

    /// <summary>The title in use: <see cref="Title"/> or <see cref="DefaultTitle"/>.</summary>
    protected string? CurrentTitle => Title ?? DefaultTitle;

    /// <summary>The subtitle in use: <see cref="Subtitle"/> or <see cref="DefaultSubtitle"/>.</summary>
    protected string? CurrentSubtitle => Subtitle ?? DefaultSubtitle;

    /// <summary>The submit button text in use: <see cref="SubmitText"/> or <see cref="DefaultSubmitText"/>.</summary>
    protected string? CurrentSubmitText => SubmitText ?? DefaultSubmitText;

    /// <summary><see langword="null"/> if <paramref name="value"/> is empty (so as not to emit an empty attribute).</summary>
    protected static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

    /// <summary>Edit context of the form (renewed if the model changes).</summary>
    protected EditContext EditContext => _editContext ?? throw new InvalidOperationException("The form has not been initialized yet.");

    /// <summary>The model in use: <see cref="Model"/> or the form's own.</summary>
    protected TModel CurrentModel => Model ?? (_ownModel ??= new TModel());

    /// <summary>Whether the form is inside an <see cref="AuthLayout"/> with the card variant.</summary>
    protected bool OnCard => Layout?.Variant == AuthLayoutVariant.Card;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_editContext is null || !ReferenceEquals(_editContext.Model, CurrentModel))
        {
            _editContext = new EditContext(CurrentModel);
            // The theme sets the validation classes (is-invalid), not Blazor's (valid/invalid/modified).
            _editContext.SetFieldCssClassProvider(SinClasesDeCampo.Instance);
        }
    }

    /// <summary>Attribute <c>name</c> of a field: <c>{ModelName}.{property}</c>.</summary>
    protected string FieldName(string property) => $"{ModelName}.{property}";

    /// <summary>Id of a field: <c>{FormName}-{property in lowercase}</c>.</summary>
    protected string FieldId(string property) => $"{FormName}-{property.ToLowerInvariant()}";

    /// <summary>Id of a field's error message.</summary>
    protected string ErrorId(string property) => $"{FieldId(property)}-error";

    /// <summary>Validation messages for a model property.</summary>
    protected IReadOnlyList<string> ValidationMessages(string property) =>
        _editContext is null ? [] : [.. _editContext.GetValidationMessages(new FieldIdentifier(CurrentModel, property))];

    /// <summary>Whether a model property has validation errors.</summary>
    protected bool IsInvalid(string property) => ValidationMessages(property).Count > 0;

    /// <summary>Value of <c>aria-describedby</c> for a field: the id of the error, if there is one.</summary>
    protected string? DescribedBy(string property) => IsInvalid(property) ? ErrorId(property) : null;

    /// <summary>Value of <c>aria-invalid</c> for a field.</summary>
    protected string? AriaInvalid(string property) => IsInvalid(property) ? "true" : null;

    /// <summary>Valid submission: notifies the application with the model.</summary>
    protected virtual Task HandleValidSubmitAsync() => OnValidSubmit.InvokeAsync(CurrentModel);

    private sealed class SinClasesDeCampo : FieldCssClassProvider
    {
        public static readonly SinClasesDeCampo Instance = new();

        public override string GetFieldCssClass(EditContext editContext, in FieldIdentifier fieldIdentifier) => "";
    }
}
