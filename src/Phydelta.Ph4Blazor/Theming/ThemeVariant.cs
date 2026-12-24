using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Variant of one part of the theme: a color palette (<see cref="Ph4BlazorOptions.Palettes"/>) or a typography
/// (<see cref="Ph4BlazorOptions.Typographies"/>). The theme package brings some; the application can add its own.
/// </summary>
/// <example>
/// <code>
/// builder.Services.AddPh4Blazor(o =&gt; o.Palettes.Add(new ThemeVariant("corporate", "Corporate", "css/corporate.css")));
/// </code>
/// </example>
public sealed partial record ThemeVariant
{
    /// <summary>Name that stands for "none": the look of the theme without variants.</summary>
    internal const string DefaultName = "default";

    /// <summary>Creates a variant.</summary>
    /// <param name="name">Name: lowercase letters, digits and hyphens, except <c>default</c>.</param>
    /// <param name="displayName">Text shown in <see cref="SettingsPanel"/>.</param>
    /// <param name="stylesheet">
    /// Stylesheet with the variables of the variant, relative to the application root; <see langword="null"/> if the
    /// application links it by itself.
    /// </param>
    /// <exception cref="ArgumentException"><paramref name="name"/> is not valid.</exception>
    public ThemeVariant(string name, string displayName, string? stylesheet = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        if (name == DefaultName || !IsValidName(name))
        {
            throw new ArgumentException($"Invalid variant name: '{name}'. Use lowercase letters, digits and hyphens.", nameof(name));
        }

        Name = name;
        DisplayName = displayName;
        Stylesheet = stylesheet;
    }

    /// <summary>Name, as saved and as written in the attribute of <c>&lt;html&gt;</c>.</summary>
    public string Name { get; }

    /// <summary>Text shown in <see cref="SettingsPanel"/>.</summary>
    public string DisplayName { get; }

    /// <summary>Stylesheet of the variant, linked by the <c>&lt;ThemeHead /&gt;</c> of the theme.</summary>
    public string? Stylesheet { get; }

    /// <summary>Whether the name can be saved and written in an attribute as is.</summary>
    internal static bool IsValidName(string name) => ValidName().IsMatch(name);

    [GeneratedRegex(@"\A[a-z0-9][a-z0-9-]{0,49}\z", RegexOptions.CultureInvariant)]
    private static partial Regex ValidName();
}
