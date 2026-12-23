using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Layout of the authentication pages in their three variants (<see cref="AuthLayoutVariant"/>): simple, card,
/// and split screen. It is a template: it has no authentication logic (the application provides it with
/// ASP.NET Core Identity, OIDC...); the forms (<see cref="SignInForm"/>, <see cref="SignUpForm"/>...) or the
/// application's own go inside.
/// </summary>
/// <remarks>
/// <para><b>Two ways to use it.</b> As a wrapping component on a page
/// (<c>&lt;AuthLayout Variant="AuthLayoutVariant.Card" BackgroundImage="…"&gt;&lt;SignInForm … /&gt;&lt;/AuthLayout&gt;</c>)
/// or as a Blazor layout. It accepts the <see cref="Body"/> parameter, so <c>@layout AuthLayout</c> works
/// directly (simple variant, no logo). To set the variant, the logo, or the images, create your own
/// three-line layout:</para>
/// <code>
/// @inherits LayoutComponentBase
/// &lt;AuthLayout Variant="AuthLayoutVariant.Split" BackgroundImage="img/auth.png" LogoHref=""&gt;
///   &lt;Logo&gt;&lt;img src="img/logo.png" alt="" width="58" /&gt;&lt;/Logo&gt;
///   &lt;ChildContent&gt;@Body&lt;/ChildContent&gt;
/// &lt;/AuthLayout&gt;
/// </code>
/// <para>It is the page root: it renders the <c>&lt;main&gt;</c> (without navbars) to which
/// <see cref="Ph4ComponentBase.Id"/> (default <c>top</c>),
/// <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/>, and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go. It passes an <see cref="AuthLayoutContext"/> down as a cascading value.</para>
/// <para>The library does not include images: <see cref="BackgroundImage"/>, <see cref="AsideBackgroundImage"/>, and the
/// content of the slots are provided by the application.</para>
/// <para><b>Render modes</b>: markup only, the same in Static SSR, prerendering, and interactive.</para>
/// <para><i>Content Security Policy</i>: <see cref="BackgroundImage"/> and <see cref="AsideBackgroundImage"/> go in a
/// <c>style</c> attribute (<c>background-image</c>), which requires <c>style-src-attr 'unsafe-inline'</c>; without them
/// none is generated (see <c>docs/csp.md</c>).</para>
/// </remarks>
public partial class AuthLayout
{
    private AuthLayoutContext _context = new(AuthLayoutVariant.Simple);

    /// <summary>Layout variant. Default <see cref="AuthLayoutVariant.Simple"/>.</summary>
    [Parameter] public AuthLayoutVariant Variant { get; set; }

    /// <summary>Content: the page's form or message.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Content when used as a Blazor layout (<c>@layout AuthLayout</c>): the router passes it with the name
    /// <c>Body</c>. If both are given, <see cref="ChildContent"/> wins.
    /// </summary>
    [Parameter] public RenderFragment? Body { get; set; }

    /// <summary>Logo above the form (for example the logo without text, 58 px). Without it nothing is rendered.</summary>
    [Parameter] public RenderFragment? Logo { get; set; }

    /// <summary>If given, the logo is a link to this address (for example, to the main dashboard).</summary>
    [Parameter] public string? LogoHref { get; set; }

    /// <summary>Accessible name of the logo link (useful if the logo is just an image without alternative text).</summary>
    [Parameter] public string? LogoLabel { get; set; }

    /// <summary>
    /// Background image: behind the card (blended with <c>mix-blend-mode: overlay</c>) in
    /// <see cref="AuthLayoutVariant.Card"/> and in the left half in <see cref="AuthLayoutVariant.Split"/>. It is not
    /// used in the simple variant.
    /// </summary>
    [Parameter] public string? BackgroundImage { get; set; }

    /// <summary>
    /// Aside content: the text of the title box on the card (for example, title, explanation, and list of
    /// benefits) or what goes on top of the image in the split screen. Not used in the simple variant.
    /// </summary>
    [Parameter] public RenderFragment? Aside { get; set; }

    /// <summary>Background image of the card's title box.</summary>
    [Parameter] public string? AsideBackgroundImage { get; set; }

    /// <summary>
    /// Illustration at the bottom of the card's title box, visible from <c>md</c> (with its dark version).
    /// </summary>
    [Parameter] public RenderFragment? AsideFooter { get; set; }

    /// <summary>
    /// Wider column in the simple variant (<c>col-xxl-4</c> instead of <c>col-xxl-3</c>), like the pages for
    /// two-step verification, "Forgot your password?" (es: "¿Has olvidado tu contraseña?"), and password reset.
    /// </summary>
    [Parameter] public bool Wide { get; set; }

    private RenderFragment? Content => ChildContent ?? Body;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_context.Variant != Variant)
        {
            _context = new AuthLayoutContext(Variant);
        }
    }

    // url('…') with single quotes and backslashes escaped so that the address cannot close the
    // declaration.
    internal static string BackgroundStyle(string url) =>
        $"background-image: url('{url.Replace("\\", "%5C", StringComparison.Ordinal).Replace("'", "%27", StringComparison.Ordinal)}')";
}
