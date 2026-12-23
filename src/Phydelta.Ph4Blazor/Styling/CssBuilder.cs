namespace Phydelta.Ph4Blazor.Styling;

/// <summary>
/// Combines conditional CSS classes without concatenating strings by hand. Ignores null or empty values, splits
/// strings with several classes and does not repeat any (ordinal comparison), keeping the order of
/// first appearance.
/// </summary>
/// <example>
/// <code>
/// var clases = new CssBuilder("btn")
///     .AddClass("btn-primary")
///     .AddClass("active", when: IsActive)
///     .AddClass(Class)          // the consumer's are added, they never replace them
///     .Build();                 // "btn btn-primary active mt-2"
/// </code>
/// </example>
public sealed class CssBuilder
{
    private readonly List<string> _classes = [];

    /// <summary>Creates an empty builder.</summary>
    public CssBuilder()
    {
    }

    /// <summary>Creates a builder with one or more initial classes (separated by spaces).</summary>
    /// <param name="value">Initial classes; ignored if null or empty.</param>
    public CssBuilder(string? value) => AddClass(value);

    /// <summary>Adds one or more classes (separated by spaces). Null and empty values are ignored.</summary>
    public CssBuilder AddClass(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return this;
        }

        foreach (var clase in value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!_classes.Contains(clase, StringComparer.Ordinal))
            {
                _classes.Add(clase);
            }
        }

        return this;
    }

    /// <summary>Adds the classes if the condition is met.</summary>
    public CssBuilder AddClass(string? value, bool when) => when ? AddClass(value) : this;

    /// <summary>
    /// Adds the classes returned by <paramref name="factory"/> if the condition is met; the function is only
    /// evaluated in that case.
    /// </summary>
    public CssBuilder AddClass(Func<string?> factory, bool when = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return when ? AddClass(factory()) : this;
    }

    /// <summary>Adds the classes of another builder.</summary>
    public CssBuilder AddClass(CssBuilder? other) => other is null ? this : AddClass(other.Build());

    /// <summary>
    /// Returns the classes separated by one space, or <see langword="null"/> if there are none (so Blazor
    /// does not emit an empty <c>class</c> attribute).
    /// </summary>
    public string? Build() => _classes.Count == 0 ? null : string.Join(' ', _classes);

    /// <inheritdoc cref="Build"/>
    public override string ToString() => Build() ?? string.Empty;
}
