using System.Globalization;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Error page (403, 404, 500…): an illustration on one side and, on the other, the code (as an image or as text),
/// the title, the message and the action ("Go to home"). Reusable for any code: with <see cref="StatusCode"/> 403,
/// 404 or 500 it sets the default title and message.
/// </summary>
/// <remarks>
/// <para>It is content only: it does not set the HTTP status code of the response (in Static SSR the application does it,
/// for example with <c>UseStatusCodePagesWithReExecute</c> or <c>HttpContext.Response.StatusCode</c>). It can go in the
/// main layout (the router's <c>NotFound</c> page, with <see cref="FullHeight"/> set to <see langword="false"/>) or full
/// screen in an empty layout.</para>
/// <para>The library includes no images: <see cref="ImageSrc"/>, <see cref="DarkImageSrc"/>,
/// <see cref="CodeImageSrc"/> and <see cref="CodeImageDarkSrc"/> are provided by the application. Without a code image,
/// the code is written in large text.</para>
/// <para><b>Render modes</b>: markup only (the default action is a link), the same in Static SSR, prerendering and
/// interactive mode.</para>
/// <para>Accessibility: the title is the page's <c>&lt;h1&gt;</c>; the code image has the alternative text
/// "Error {code}", and the illustration is decorative. <see cref="Ph4ComponentBase.Id"/>,
/// <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container.</para>
/// </remarks>
public partial class ErrorPage
{
    /// <summary>HTTP status code (403, 404, 500…). It decides the default title and message.</summary>
    [Parameter] public int? StatusCode { get; set; }

    /// <summary>Title (an <c>&lt;h1&gt;</c>). Default: the one for the code ("Page not found!"…) or "Something went wrong!".</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Message below the title. Default: the one for the code.</summary>
    [Parameter] public string? Message { get; set; }

    /// <summary>Custom message (with links or formatting) instead of <see cref="Message"/>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Illustration (light mode, or the only one if there is no <see cref="DarkImageSrc"/>).</summary>
    [Parameter] public string? ImageSrc { get; set; }

    /// <summary>Illustration for dark mode.</summary>
    [Parameter] public string? DarkImageSrc { get; set; }

    /// <summary>Custom illustration instead of <see cref="ImageSrc"/> and <see cref="DarkImageSrc"/>.</summary>
    [Parameter] public RenderFragment? Illustration { get; set; }

    /// <summary>Code image (for example, drawn numbers). Without it, the code is written as text.</summary>
    [Parameter] public string? CodeImageSrc { get; set; }

    /// <summary>Code image for dark mode (when set, <see cref="CodeImageSrc"/> is only shown in light mode).</summary>
    [Parameter] public string? CodeImageDarkSrc { get; set; }

    /// <summary>URL of the "Go to home" button. Default: the application root (<c>""</c>, relative to the base); <see langword="null"/> to not show it.</summary>
    [Parameter] public string? HomeHref { get; set; } = "";

    /// <summary>Text of the home button. If not set, the localized text (<see cref="Ph4TextKeys.ErrorPageHome"/>).</summary>
    [Parameter] public string? HomeText { get; set; }

    /// <summary>Custom actions instead of the home button (go back, retry, contact…).</summary>
    [Parameter] public RenderFragment? Actions { get; set; }

    /// <summary>
    /// Whether it takes at least the height of the window (<c>min-vh-100</c>). Default
    /// <see langword="true"/>; set it to <see langword="false"/> inside the main layout.
    /// </summary>
    [Parameter] public bool FullHeight { get; set; } = true;

    private string? CodeText => StatusCode is { } codigo
        ? string.Create(CultureInfo.InvariantCulture, $"Error {codigo}")
        : "Error";

    private string EffectiveTitle => Title ?? StatusCode switch
    {
        403 => GetText(Ph4TextKeys.ErrorPageTitle403),
        404 => GetText(Ph4TextKeys.ErrorPageTitle404),
        500 => GetText(Ph4TextKeys.ErrorPageTitle500),
        _ => GetText(Ph4TextKeys.ErrorPageTitle),
    };

    private string EffectiveMessage => Message ?? StatusCode switch
    {
        403 => GetText(Ph4TextKeys.ErrorPageText403),
        404 => GetText(Ph4TextKeys.ErrorPageText404),
        500 => GetText(Ph4TextKeys.ErrorPageText500),
        _ => GetText(Ph4TextKeys.ErrorPageText),
    };
}
