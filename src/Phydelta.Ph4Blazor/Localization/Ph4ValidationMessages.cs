using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Phydelta.Ph4Blazor.Localization;

/// <summary>
/// Validation messages of the authentication models (<see cref="SignInModel"/>…), for
/// <see cref="ValidationAttribute.ErrorMessageResourceType"/>: each property reads the resource of
/// <see cref="Ph4Texts.Default"/> in <see cref="System.Globalization.CultureInfo.CurrentUICulture"/> when validating.
/// </summary>
/// <remarks>
/// DataAnnotations attributes do not go through dependency injection, so these messages always come from the library's
/// resources (English and Spanish), not from the registered <see cref="IPh4Texts"/>. For other texts, use your own model
/// with its own attributes.
/// <para>Inside a <see cref="Ph4Culture"/>, the authentication forms validate in that culture.</para>
/// </remarks>
public static class Ph4ValidationMessages
{
    /// <summary>"Enter your email." (es: "Escribe tu email.")</summary>
    public static string EmailRequired => Get(Ph4TextKeys.ValidationEmailRequired);

    /// <summary>"The email is not valid." (es: "El email no es válido.")</summary>
    public static string EmailInvalid => Get(Ph4TextKeys.ValidationEmailInvalid);

    /// <summary>"Enter your password." (es: "Escribe tu contraseña.")</summary>
    public static string PasswordRequired => Get(Ph4TextKeys.ValidationPasswordRequired);

    /// <summary>"Enter your name." (es: "Escribe tu nombre.")</summary>
    public static string NameRequired => Get(Ph4TextKeys.ValidationNameRequired);

    /// <summary>"Enter a password." (es: "Escribe una contraseña.")</summary>
    public static string NewPasswordRequired => Get(Ph4TextKeys.ValidationNewPasswordRequired);

    /// <summary>"Repeat the password." (es: "Repite la contraseña.")</summary>
    public static string ConfirmPasswordRequired => Get(Ph4TextKeys.ValidationConfirmPasswordRequired);

    /// <summary>"Enter the new password." (es: "Escribe la nueva contraseña.")</summary>
    public static string ResetPasswordRequired => Get(Ph4TextKeys.ValidationResetPasswordRequired);

    /// <summary>"Repeat the new password." (es: "Repite la nueva contraseña.")</summary>
    public static string ResetConfirmPasswordRequired => Get(Ph4TextKeys.ValidationResetConfirmPasswordRequired);

    /// <summary>"Enter the verification code." (es: "Escribe el código de verificación.")</summary>
    public static string CodeRequired => Get(Ph4TextKeys.ValidationCodeRequired);

    // Culture of a Ph4Culture while it validates an authentication form (ValidationCultureScope).
    private static readonly AsyncLocal<CultureInfo?> CultureOverride = new();

    internal static CultureInfo? Culture
    {
        get => CultureOverride.Value;
        set => CultureOverride.Value = value;
    }

    internal static string Get(string key) =>
        Ph4Texts.Default.Get(key, CultureOverride.Value ?? CultureInfo.CurrentUICulture);

    internal static string Format(string key, params object?[] args) =>
        CultureOverride.Value is { } culture
            ? Ph4Texts.Default.Format(culture, key, args)
            : Ph4Texts.Default.Format(key, args);
}
