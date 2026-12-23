using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Form "Forgot your password?" (es: "¿Has olvidado tu contraseña?"): the email and the submit button on one line,
/// and a help link. Data in <see cref="ForgotPasswordModel"/>.
/// </summary>
/// <remarks>
/// <para>Template without logic: the application sends the reset link in
/// <see cref="AuthFormBase{TModel}.OnValidSubmit"/> (with Identity, <c>UserManager.GeneratePasswordResetTokenAsync</c>)
/// and can confirm the submission with <see cref="AuthFormBase{TModel}.Message"/> and
/// <see cref="AuthFormBase{TModel}.MessageColor"/>. The email label is for screen readers only.
/// Default form name: <c>forgot-password</c>.</para>
/// <para><b>Render modes</b>: the same in all (normal HTML form in Static SSR).</para>
/// </remarks>
public partial class ForgotPasswordForm
{
    /// <summary>Creates the form with its default texts.</summary>
    public ForgotPasswordForm()
    {
        FormName = "forgot-password";
    }

    /// <inheritdoc />
    protected override string? DefaultTitle => GetText(Ph4TextKeys.ForgotPasswordTitle);

    /// <inheritdoc />
    protected override string? DefaultSubtitle => GetText(Ph4TextKeys.ForgotPasswordSubtitle);

    /// <inheritdoc />
    protected override string? DefaultSubmitText => GetText(Ph4TextKeys.ForgotPasswordSubmit);

    /// <summary>Label (hidden) and example text of the email. Without a value, the localized text (<see cref="Ph4TextKeys.AuthEmail"/>).</summary>
    [Parameter] public string? EmailLabel { get; set; }

    private string EmailLabelOrDefault => EmailLabel ?? GetText(Ph4TextKeys.AuthEmail);

    /// <summary>Address of the help link. Without it (and without a custom footer) there is no footer.</summary>
    [Parameter] public string? HelpHref { get; set; }

    /// <summary>Text of the help link. Without a value, the localized text (<see cref="Ph4TextKeys.ForgotPasswordHelp"/>).</summary>
    [Parameter] public string? HelpText { get; set; }
}
