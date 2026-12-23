using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Reset password form: new password and confirmation, with the optional email (<see cref="ShowEmail"/>) and the
/// link's code in a hidden field. Data in <see cref="ResetPasswordModel"/>.
/// </summary>
/// <remarks>
/// <para>Template without logic: the application puts the link's code in <see cref="ResetPasswordModel.Code"/> and
/// changes the password in <see cref="AuthFormBase{TModel}.OnValidSubmit"/> (with Identity,
/// <c>UserManager.ResetPasswordAsync</c>). The labels are for screen readers only. Default form name:
/// <c>reset-password</c>.</para>
/// <para><b>Render modes</b>: like <see cref="SignInForm"/> (normal HTML form in Static SSR, without the button to show
/// the password).</para>
/// </remarks>
public partial class ResetPasswordForm
{
    /// <summary>Creates the form with its default texts.</summary>
    public ResetPasswordForm()
    {
        FormName = "reset-password";
    }

    /// <inheritdoc />
    protected override string? DefaultTitle => GetText(Ph4TextKeys.ResetPasswordTitle);

    /// <inheritdoc />
    protected override string? DefaultSubtitle => GetText(Ph4TextKeys.ResetPasswordSubtitle);

    /// <inheritdoc />
    protected override string? DefaultSubmitText => GetText(Ph4TextKeys.ResetPasswordSubmit);

    /// <summary>
    /// Whether the email is requested (as in the Identity template). Default <see langword="false"/>. The model
    /// only checks its format; whether it exists (and matches the code) is decided by the application when submitting.
    /// </summary>
    [Parameter] public bool ShowEmail { get; set; }

    /// <summary>Label (hidden) and example text of the email. Without a value, the localized text (<see cref="Ph4TextKeys.AuthEmail"/>).</summary>
    [Parameter] public string? EmailLabel { get; set; }

    /// <summary>Label (hidden) and example text of the password. Without a value, the localized text (<see cref="Ph4TextKeys.ResetPasswordPassword"/>).</summary>
    [Parameter] public string? PasswordLabel { get; set; }

    /// <summary>Label (hidden) and example text of the confirmation. Without a value, the localized text (<see cref="Ph4TextKeys.ResetPasswordConfirmPassword"/>).</summary>
    [Parameter] public string? ConfirmPasswordLabel { get; set; }

    private string EmailLabelOrDefault => EmailLabel ?? GetText(Ph4TextKeys.AuthEmail);

    private string PasswordLabelOrDefault => PasswordLabel ?? GetText(Ph4TextKeys.ResetPasswordPassword);

    private string ConfirmPasswordLabelOrDefault => ConfirmPasswordLabel ?? GetText(Ph4TextKeys.ResetPasswordConfirmPassword);
}
