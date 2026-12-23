namespace Phydelta.Ph4Blazor.Styling;

/// <summary>
/// Combines conditional inline CSS declarations (the <c>style</c> attribute). If a property is declared twice,
/// the last one wins, as in the browser; null or empty values are ignored.
/// </summary>
/// <example>
/// <code>
/// var estilo = new StyleBuilder()
///     .AddStyle("width", $"{Width}px", when: Width &gt; 0)
///     .AddStyle(Style)          // the consumer's goes last and takes precedence
///     .Build();                 // "width: 120px; color: red"
/// </code>
/// </example>
public sealed class StyleBuilder
{
    // The order of the first appearance of each property is kept.
    private readonly List<KeyValuePair<string, string>> _declarations = [];

    /// <summary>Creates an empty builder.</summary>
    public StyleBuilder()
    {
    }

    /// <summary>Creates a builder with an initial style (<c>"prop: value; prop2: value2"</c>).</summary>
    public StyleBuilder(string? style) => AddStyle(style);

    /// <summary>Adds a declaration <c>property: value</c>. If the value is null or empty it is ignored.</summary>
    public StyleBuilder AddStyle(string property, string? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(property);
        if (string.IsNullOrWhiteSpace(value))
        {
            return this;
        }

        var propiedad = property.Trim();
        var indice = _declarations.FindIndex(d => string.Equals(d.Key, propiedad, StringComparison.OrdinalIgnoreCase));
        var declaracion = new KeyValuePair<string, string>(propiedad, value.Trim());
        if (indice >= 0)
        {
            _declarations[indice] = declaracion;
        }
        else
        {
            _declarations.Add(declaracion);
        }

        return this;
    }

    /// <summary>Adds the declaration if the condition is met.</summary>
    public StyleBuilder AddStyle(string property, string? value, bool when) =>
        when ? AddStyle(property, value) : this;

    /// <summary>
    /// Adds the declaration with the value returned by <paramref name="factory"/> if the condition is met;
    /// the function is only evaluated in that case.
    /// </summary>
    public StyleBuilder AddStyle(string property, Func<string?> factory, bool when = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return when ? AddStyle(property, factory()) : this;
    }

    /// <summary>
    /// Adds a complete style (<c>"prop: value; prop2: value2"</c>), for example the consumer's <c>Style</c> parameter.
    /// Declarations without <c>:</c> are ignored.
    /// </summary>
    public StyleBuilder AddStyle(string? style)
    {
        if (string.IsNullOrWhiteSpace(style))
        {
            return this;
        }

        foreach (var declaracion in style.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var separador = declaracion.IndexOf(':', StringComparison.Ordinal);
            if (separador > 0)
            {
                AddStyle(declaracion[..separador], declaracion[(separador + 1)..]);
            }
        }

        return this;
    }

    /// <summary>
    /// Returns the declarations separated by <c>"; "</c>, or <see langword="null"/> if there are none.
    /// </summary>
    public string? Build() =>
        _declarations.Count == 0 ? null : string.Join("; ", _declarations.Select(d => $"{d.Key}: {d.Value}"));

    /// <inheritdoc cref="Build"/>
    public override string ToString() => Build() ?? string.Empty;
}
