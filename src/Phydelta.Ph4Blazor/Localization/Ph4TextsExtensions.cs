using System.Globalization;

namespace Phydelta.Ph4Blazor.Localization;

/// <summary>Helpers for using <see cref="IPh4Texts"/>.</summary>
public static class Ph4TextsExtensions
{
    /// <summary>
    /// Fills the composite format of <paramref name="key"/> (<c>"{0} of {1}"</c>, es: <c>"{0} de {1}"</c>) with
    /// <paramref name="args"/>, using <see cref="CultureInfo.CurrentCulture"/> for numbers and dates.
    /// </summary>
    public static string Format(this IPh4Texts texts, string key, params object?[] args)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return string.Format(CultureInfo.CurrentCulture, texts.Get(key), args);
    }

    /// <summary>
    /// Fills the composite format of <paramref name="key"/> in <paramref name="culture"/> (text, numbers and dates), as the
    /// components do inside a <see cref="Ph4Culture"/>.
    /// </summary>
    public static string Format(this IPh4Texts texts, CultureInfo culture, string key, params object?[] args)
    {
        ArgumentNullException.ThrowIfNull(texts);
        ArgumentNullException.ThrowIfNull(culture);
        return string.Format(culture, texts.Get(key, culture), args);
    }
}
