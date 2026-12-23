using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Sign-in form: optional external providers, email with icon, password with a show button, "Remember me"
/// (es: "Recordarme"), "Forgot password?" (es: "¿Has olvidado tu contraseña?"), submit, and a link to create
/// an account. Data in <see cref="SignInModel"/>.
/// </summary>
/// <remarks>
/// <para>Template without logic: the application checks the credentials in
/// <see cref="AuthFormBase{TModel}.OnValidSubmit"/> (with Identity, <c>SignInManager.PasswordSignInAsync</c> on a page
/// in Static SSR) and shows the error with <see cref="AuthFormBase{TModel}.Message"/>. Default form name:
/// <c>signin</c>.</para>
/// <para><b>Render modes</b>: in Static SSR it is a normal HTML form (POST with antiforgery, validation on the server)
/// and the button to show the password is not rendered; in prerendering and in interactive modes, the form behaves
/// as in interactive mode. See <see cref="AuthFormBase{TModel}"/>.</para>
/// </remarks>
public partial class SignInForm
{
    /// <summary>Creates the form with its default texts.</summary>
    public SignInForm()
    {
        FormName = "signin";
    }

    /// <inheritdoc />
    protected override string? DefaultTitle => GetText(Ph4TextKeys.SignInTitle);

    /// <inheritdoc />
    protected override string? DefaultSubtitle => GetText(Ph4TextKeys.SignInSubtitle);

    /// <inheritdoc />
    protected override string? DefaultSubmitText => GetText(Ph4TextKeys.SignInSubmit);

    /// <summary>Label of the email. Without a value, the localized text (<see cref="Ph4TextKeys.AuthEmail"/>).</summary>
    [Parameter] public string? EmailLabel { get; set; }

    /// <summary>Example text of the email. Without a value, the localized text (<see cref="Ph4TextKeys.AuthEmailPlaceholder"/>); an empty string removes it.</summary>
    [Parameter] public string? EmailPlaceholder { get; set; }

    /// <summary>Label of the password. Without a value, the localized text (<see cref="Ph4TextKeys.AuthPassword"/>).</summary>
    [Parameter] public string? PasswordLabel { get; set; }

    /// <summary>Example text of the password. Without a value, the localized text (<see cref="Ph4TextKeys.AuthPassword"/>); an empty string removes it.</summary>
    [Parameter] public string? PasswordPlaceholder { get; set; }

    /// <summary>Whether the "Remember me" (es: "Recordarme") checkbox is rendered. Default <see langword="true"/>.</summary>
    [Parameter] public bool ShowRememberMe { get; set; } = true;

    /// <summary>Text of the "Remember me" (es: "Recordarme") checkbox. Without a value, the localized text (<see cref="Ph4TextKeys.SignInRememberMe"/>).</summary>
    [Parameter] public string? RememberMeLabel { get; set; }

    /// <summary>Address of "Forgot password?" (es: "¿Has olvidado tu contraseña?"). Without it the link is not rendered.</summary>
    [Parameter] public string? ForgotPasswordHref { get; set; }

    /// <summary>Text of the link to recover the password. Without a value, the localized text (<see cref="Ph4TextKeys.SignInForgotPassword"/>).</summary>
    [Parameter] public string? ForgotPasswordText { get; set; }

    /// <summary>Address of "Create an account" (es: "Crear una cuenta"). Without it (and without <see cref="AuthFormBase{TModel}.FooterContent"/>) there is no footer.</summary>
    [Parameter] public string? SignUpHref { get; set; }

    /// <summary>Text of the link to create an account. Without a value, the localized text (<see cref="Ph4TextKeys.SignInSignUp"/>).</summary>
    [Parameter] public string? SignUpText { get; set; }
}
