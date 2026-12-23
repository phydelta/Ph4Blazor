using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>An application of <see cref="AppLauncher"/>.</summary>
public sealed record AppLauncherItem
{
    /// <summary>Name of the application.</summary>
    public required string Title { get; init; }

    /// <summary>Destination of the link.</summary>
    public string? Href { get; init; }

    /// <summary>The <c>target</c> attribute of the link (<c>_blank</c>…).</summary>
    public string? Target { get; init; }

    /// <summary>Logo (image). Takes precedence over <see cref="Icon"/>.</summary>
    public string? ImageSrc { get; init; }

    /// <summary>Width in pixels of the logo (default 30).</summary>
    public int ImageWidth { get; init; } = 30;

    /// <summary>Icon, if there is no <see cref="ImageSrc"/>.</summary>
    public RenderFragment? Icon { get; init; }
}
