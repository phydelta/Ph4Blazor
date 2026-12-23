using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Sign-up form: optional external providers, name, email, password and confirmation (in two columns from
/// <c>sm</c>), acceptance of the terms, submit, and a link to sign in. Data in <see cref="SignUpModel"/>.
/// </summary>
/// <remarks>
/// <para>Template without logic: the application creates the account in
/// <see cref="AuthFormBase{TModel}.OnValidSubmit"/> (with Identity, <c>UserManager.CreateAsync</c>) and shows the
/// errors with <see cref="AuthFormBase{TModel}.Message"/>. Default form name: <c>signup</c>.</para>
/// <para><b>Render modes</b>: like <see cref="SignInForm"/> (normal HTML form in Static SSR, without the button to show
/// the password).</para>
/// </remarks>
public partial class SignUpForm
{
    /// <summary>Creates the form with its default texts.</summary>
    public SignUpForm()
    {
        FormName = "signup";
    }

    /// <inheritdoc />
    protected override string? DefaultTitle => GetText(Ph4TextKeys.SignUpTitle);

    /// <inheritdoc />
    protected override string? DefaultSubtitle => GetText(Ph4TextKeys.SignUpSubtitle);

    /// <inheritdoc />
    protected override string? DefaultSubmitText => GetText(Ph4TextKeys.SignUpSubmit);

    /// <summary>Label of the name. Without a value, the localized text (<see cref="Ph4TextKeys.SignUpName"/>).</summary>
    [Parameter] public string? NameLabel { get; set; }

    /// <summary>Example text of the name. Without a value, the localized text (<see cref="Ph4TextKeys.SignUpName"/>); an empty string removes it.</summary>
    [Parameter] public string? NamePlaceholder { get; set; }

    /// <summary>Label of the email. Without a value, the localized text (<see cref="Ph4TextKeys.AuthEmail"/>).</summary>
    [Parameter] public string? EmailLabel { get; set; }

    /// <summary>Example text of the email. Without a value, the localized text (<see cref="Ph4TextKeys.AuthEmailPlaceholder"/>); an empty string removes it.</summary>
    [Parameter] public string? EmailPlaceholder { get; set; }

    /// <summary>Label (and example text) of the password. Without a value, the localized text (<see cref="Ph4TextKeys.AuthPassword"/>).</summary>
    [Parameter] public string? PasswordLabel { get; set; }

    /// <summary>Label (and example text) of the confirmation. Without a value, the localized text (<see cref="Ph4TextKeys.SignUpConfirmPassword"/>).</summary>
    [Parameter] public string? ConfirmPasswordLabel { get; set; }

    private string PasswordLabelOrDefault => PasswordLabel ?? GetText(Ph4TextKeys.AuthPassword);

    private string ConfirmPasswordLabelOrDefault => ConfirmPasswordLabel ?? GetText(Ph4TextKeys.SignUpConfirmPassword);

    /// <summary>Whether the terms acceptance checkbox is rendered. Default <see langword="true"/>.</summary>
    [Parameter] public bool ShowTerms { get; set; } = true;

    /// <summary>Text of the terms checkbox (without links; to link them use <see cref="Terms"/>). Without a value, the localized text (<see cref="Ph4TextKeys.SignUpTerms"/>).</summary>
    [Parameter] public string? TermsText { get; set; }

    /// <summary>Custom content of the terms label, with links to the terms and to the privacy policy.</summary>
    [Parameter] public RenderFragment? Terms { get; set; }

    /// <summary>Address of "Sign in to an existing account" (es: "Iniciar sesión con una cuenta existente"). Without it (and without a custom footer) there is no footer.</summary>
    [Parameter] public string? SignInHref { get; set; }

    /// <summary>Text of the sign-in link. Without a value, the localized text (<see cref="Ph4TextKeys.SignUpSignIn"/>).</summary>
    [Parameter] public string? SignInText { get; set; }
}
