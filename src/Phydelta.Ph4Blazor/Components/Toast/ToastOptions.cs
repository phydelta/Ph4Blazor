
namespace Phydelta.Ph4Blazor;

/// <summary>Options of a notification launched with <see cref="ToastService"/>: the parameters of <see cref="Toast"/>.</summary>
public sealed class ToastOptions
{
    /// <inheritdoc cref="Toast.Title"/>
    public string? Title { get; init; }

    /// <inheritdoc cref="Toast.Subtitle"/>
    public string? Subtitle { get; init; }

    /// <inheritdoc cref="Toast.Color"/>
    public Color? Color { get; init; }

    /// <inheritdoc cref="Toast.AutoHide"/>
    public bool AutoHide { get; init; } = true;

    /// <inheritdoc cref="Toast.Delay"/>
    public TimeSpan Delay { get; init; } = TimeSpan.FromSeconds(5);

    /// <inheritdoc cref="Toast.Animated"/>
    public bool Animated { get; init; } = true;

    /// <inheritdoc cref="Toast.Assertive"/>
    public bool Assertive { get; init; }

    /// <inheritdoc cref="Toast.Dismissible"/>
    public bool Dismissible { get; init; } = true;

    ///     <summary>Additional classes of the <c>toast</c> element.</summary>
    public string? Class { get; init; }
}
