using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Locked-session form: avatar, a greeting ("Hello" (es: "Hola")) followed by <i>name</i>, an explanation, the password,
/// and the sign-in button. Data in <see cref="LockScreenModel"/>.
/// </summary>
/// <remarks>
/// <para>Template without logic: the application checks the current user's password in
/// <see cref="AuthFormBase{TModel}.OnValidSubmit"/>. Without <see cref="UserName"/>, the title is
/// <see cref="AuthFormBase{TModel}.Title"/>. Default form name: <c>lock-screen</c>.</para>
/// <para><b>Render modes</b>: like <see cref="SignInForm"/> (normal HTML form in Static SSR, without the button to show
/// the password).</para>
/// </remarks>
public partial class LockScreenForm
{
    /// <summary>Creates the form with its default texts.</summary>
    public LockScreenForm()
    {
        FormName = "lock-screen";
    }

    /// <inheritdoc />
    protected override string? DefaultTitle => GetText(Ph4TextKeys.LockScreenTitle);

    /// <inheritdoc />
    protected override string? DefaultSubtitle => GetText(Ph4TextKeys.LockScreenSubtitle);

    /// <inheritdoc />
    protected override string? DefaultSubmitText => GetText(Ph4TextKeys.LockScreenSubmit);

    /// <summary>User name, highlighted in the title and as the avatar's alternative text.</summary>
    [Parameter] public string? UserName { get; set; }

    /// <summary>Greeting before the name, not highlighted. Without a value, the localized text (<see cref="Ph4TextKeys.LockScreenGreeting"/>); an empty string removes it.</summary>
    [Parameter] public string? Greeting { get; set; }

    /// <summary>Avatar image (an <see cref="Phydelta.Ph4Blazor.Avatar"/> of 96 px). Without it, the initials of <see cref="UserName"/> are shown.</summary>
    [Parameter] public string? AvatarSrc { get; set; }

    /// <summary>Custom avatar instead of the one generated with <see cref="AvatarSrc"/> and <see cref="UserName"/>.</summary>
    [Parameter] public RenderFragment? Avatar { get; set; }

    /// <summary>Label (hidden) and example text of the password. Without a value, the localized text (<see cref="Ph4TextKeys.AuthPassword"/>).</summary>
    [Parameter] public string? PasswordLabel { get; set; }

    private string PasswordLabelOrDefault => PasswordLabel ?? GetText(Ph4TextKeys.AuthPassword);
}
