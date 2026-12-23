using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Sign-out screen: illustration, "Come back soon!" (es: "¡Vuelve pronto!"), a message, and the action. It serves both
/// halves of sign-out:
/// </summary>
/// <remarks>
/// <list type="bullet">
///   <item><b>Session already signed out</b>: without <see cref="Action"/>, the action is a link to
///   <see cref="SignInHref"/> ("Go to sign in" (es: "Ir a iniciar sesión")).</item>
///   <item><b>Confirm sign-out</b>: with <see cref="Action"/>, the action is an HTML <c>POST</c> form to that address
///   with the antiforgery token (<see cref="AntiforgeryToken"/>) and <c>ReturnUrl</c> if given. This is what the
///   <c>Account/Logout</c> endpoint of the Identity template expects, for example. It also changes
///   <see cref="Title"/>, <see cref="Text"/>, and <see cref="SubmitText"/>.</item>
/// </list>
/// <para>Template without logic: signing out is done by the application (in the endpoint of <see cref="Action"/>). The
/// library does not include images: <see cref="ImageSrc"/>/<see cref="DarkImageSrc"/> or <see cref="Illustration"/> are
/// provided by the application.</para>
/// <para><b>Render modes</b>: the same in all; the form is normal HTML (it does not use Blazor events), so it works in
/// Static SSR. In WebAssembly the antiforgery token needs the application to persist it (the Blazor Web App template
/// with authentication does this).</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/>, and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container.</para>
/// </remarks>
public partial class SignOutForm
{
    /// <summary>Title (an <c>&lt;h1&gt;</c>). Without a value, the localized text (<see cref="Ph4TextKeys.SignOutTitle"/>); an empty string removes it.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Message below the title. Without a value, the localized text (<see cref="Ph4TextKeys.SignOutText"/>).</summary>
    [Parameter] public string? Text { get; set; }

    /// <summary>Custom message (with links or formatting) instead of <see cref="Text"/>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Illustration above the title (light mode, or the only one if there is no <see cref="DarkImageSrc"/>).</summary>
    [Parameter] public string? ImageSrc { get; set; }

    /// <summary>Illustration for dark mode (with it, <see cref="ImageSrc"/> is only shown in light mode).</summary>
    [Parameter] public string? DarkImageSrc { get; set; }

    /// <summary>Custom illustration instead of <see cref="ImageSrc"/> and <see cref="DarkImageSrc"/>.</summary>
    [Parameter] public RenderFragment? Illustration { get; set; }

    /// <summary>Address of the "Go to sign in" (es: "Ir a iniciar sesión") link (if there is no <see cref="Action"/>).</summary>
    [Parameter] public string? SignInHref { get; set; }

    /// <summary>Text of the sign-in link. Without a value, the localized text (<see cref="Ph4TextKeys.SignOutSignIn"/>).</summary>
    [Parameter] public string? SignInText { get; set; }

    /// <summary>
    /// Address the sign-out form is submitted to (<c>POST</c>). With it, the action is the button
    /// <see cref="SubmitText"/> instead of the link to <see cref="SignInHref"/>.
    /// </summary>
    [Parameter] public string? Action { get; set; }

    /// <summary>Value of the hidden <c>ReturnUrl</c> field of the form (where to go back to after signing out).</summary>
    [Parameter] public string? ReturnUrl { get; set; }

    /// <summary>Text of the form's button. Without a value, the localized text (<see cref="Ph4TextKeys.SignOutSubmit"/>).</summary>
    [Parameter] public string? SubmitText { get; set; }

    /// <summary>Content at the end (help links, etc.).</summary>
    [Parameter] public RenderFragment? FooterContent { get; set; }

}
