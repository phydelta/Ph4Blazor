using System.ComponentModel.DataAnnotations;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

// Models of the authentication forms (#30). They are plain classes with DataAnnotations: the application
// binds them with [SupplyParameterFromForm] in Static SSR (or creates them when interactive) and receives them in OnValidSubmit. They
// can inherit to add fields. The validation messages come from the library resources in the current
// culture (Ph4ValidationMessages, ADR-007). The property names are those of the form
// submitted: "{ModelName}.Email", "{ModelName}.Password"…

/// <summary>Data of <see cref="SignInForm"/>.</summary>
public class SignInModel
{
    /// <summary>Email address (or user name).</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.EmailRequired))]
    [EmailAddress(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.EmailInvalid))]
    public string? Email { get; set; }

    /// <summary>Password.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.PasswordRequired))]
    public string? Password { get; set; }

    /// <summary>"Remember me" (es: "Recordarme") (persistent session).</summary>
    public bool RememberMe { get; set; }
}

/// <summary>Data of <see cref="SignUpForm"/>.</summary>
public class SignUpModel
{
    /// <summary>Name.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.NameRequired))]
    public string? Name { get; set; }

    /// <summary>Email address.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.EmailRequired))]
    [EmailAddress(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.EmailInvalid))]
    public string? Email { get; set; }

    /// <summary>Password.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.NewPasswordRequired))]
    public string? Password { get; set; }

    /// <summary>Password confirmation.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.ConfirmPasswordRequired))]
    [CustomValidation(typeof(SignUpModel), nameof(ValidateConfirmPassword))]
    public string? ConfirmPassword { get; set; }

    /// <summary>Acceptance of the terms and the privacy policy.</summary>
    [CustomValidation(typeof(SignUpModel), nameof(ValidateAcceptTerms))]
    public bool AcceptTerms { get; set; }

    /// <summary>Validation of <see cref="ConfirmPassword"/>: the same as <see cref="Password"/>.</summary>
    public static ValidationResult? ValidateConfirmPassword(string? value, ValidationContext context) =>
        AuthValidation.SamePassword(value, (context?.ObjectInstance as SignUpModel)?.Password, nameof(ConfirmPassword));

    /// <summary>Validation of <see cref="AcceptTerms"/>: it must be checked.</summary>
    public static ValidationResult? ValidateAcceptTerms(bool value, ValidationContext context) => value
        ? ValidationResult.Success
        : new ValidationResult(Ph4ValidationMessages.Get(Ph4TextKeys.ValidationTermsRequired), [nameof(AcceptTerms)]);
}

/// <summary>Data of <see cref="ForgotPasswordForm"/>.</summary>
public class ForgotPasswordModel
{
    /// <summary>Email address the link is sent to.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.EmailRequired))]
    [EmailAddress(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.EmailInvalid))]
    public string? Email { get; set; }
}

/// <summary>Data of <see cref="ResetPasswordForm"/>.</summary>
public class ResetPasswordModel
{
    /// <summary>
    /// Email address. It is only requested if <see cref="ResetPasswordForm.ShowEmail"/> is <see langword="true"/> (as in
    /// the ASP.NET Core Identity template); otherwise it is not validated.
    /// </summary>
    [EmailAddress(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.EmailInvalid))]
    public string? Email { get; set; }

    /// <summary>New password.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.ResetPasswordRequired))]
    public string? Password { get; set; }

    /// <summary>Confirmation of the new password.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.ResetConfirmPasswordRequired))]
    [CustomValidation(typeof(ResetPasswordModel), nameof(ValidateConfirmPassword))]
    public string? ConfirmPassword { get; set; }

    /// <summary>Validation of <see cref="ConfirmPassword"/>: the same as <see cref="Password"/>.</summary>
    public static ValidationResult? ValidateConfirmPassword(string? value, ValidationContext context) =>
        AuthValidation.SamePassword(value, (context?.ObjectInstance as ResetPasswordModel)?.Password, nameof(ConfirmPassword));

    /// <summary>
    /// Reset code or token (the one from the email link). If it has a value, it goes in a hidden field of the
    /// form so that it comes back with the submission.
    /// </summary>
    public string? Code { get; set; }
}

/// <summary>Data of <see cref="TwoFactorForm"/>.</summary>
public class TwoFactorModel
{
    // A single public constructor: form binding in Static SSR ([SupplyParameterFromForm]) does not support
    // types with several.

    /// <summary>Creates the model with a 6-digit code.</summary>
    public TwoFactorModel()
    {
        Digits = new string?[6];
    }

    /// <summary>Creates the model with a code of <paramref name="length"/> digits.</summary>
    public static TwoFactorModel WithLength(int length)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);
        return new TwoFactorModel { Digits = new string?[length] };
    }

    /// <summary>
    /// Code digits, one per input box (in the submitted form, <c>{ModelName}.Digits[0]</c>...). Its length is the
    /// length of the code.
    /// </summary>
    public string?[] Digits { get; set; }

    /// <summary>Full code: the digits in a row. It is validated that all are present and that they are numbers.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.CodeRequired))]
    [CustomValidation(typeof(TwoFactorModel), nameof(ValidateCode))]
    public string? Code
    {
        get
        {
            var code = string.Concat(Digits ?? []);
            return code.Length == 0 ? null : code;
        }
    }

    /// <summary>"Don't ask again on this device" (es: "No volver a preguntar en este dispositivo").</summary>
    public bool RememberDevice { get; set; }

    /// <summary>Validation of <see cref="Code"/>: as many digits as input boxes, and numbers only.</summary>
    public static ValidationResult? ValidateCode(string? code, ValidationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var length = (context.ObjectInstance as TwoFactorModel)?.Digits?.Length ?? 0;
        return code is null || (code.Length == length && code.All(char.IsAsciiDigit))
            ? ValidationResult.Success
            : new ValidationResult(Ph4ValidationMessages.Format(Ph4TextKeys.ValidationCodeLength, length), [nameof(Code)]);
    }
}

/// <summary>Data of <see cref="LockScreenForm"/>.</summary>
public class LockScreenModel
{
    /// <summary>Password to unlock the session.</summary>
    [Required(ErrorMessageResourceType = typeof(Ph4ValidationMessages), ErrorMessageResourceName = nameof(Ph4ValidationMessages.PasswordRequired))]
    public string? Password { get; set; }
}

// Common validations without reflection (CompareAttribute is not safe with trimming).
internal static class AuthValidation
{
    public static ValidationResult? SamePassword(string? confirmation, string? password, string member) =>
        confirmation is null || string.Equals(confirmation, password, StringComparison.Ordinal)
            ? ValidationResult.Success
            : new ValidationResult(Ph4ValidationMessages.Get(Ph4TextKeys.ValidationPasswordMismatch), [member]);
}
