using System.Globalization;

namespace Phydelta.Ph4Blazor.Localization;

/// <summary>
/// Source of the component's internal texts (<c>aria-*</c> labels, "Close", "Previous", default titles…), by key of
/// <see cref="Ph4TextKeys"/> (ADR-007).
/// </summary>
/// <remarks>
/// <para>The default implementation is <see cref="Ph4Texts"/>: the library's <c>.resx</c> resources in English (neutral
/// culture) and Spanish, chosen by <see cref="CultureInfo.CurrentUICulture"/>. For another language, or to change texts
/// across the whole application, register your own with <c>AddPh4Blazor().UseTexts&lt;MyTexts&gt;()</c> (usually
/// inheriting from <see cref="Ph4Texts"/>). A component parameter (<c>CloseLabel</c>, <c>AriaLabel</c>…) still takes
/// priority over this service.</para>
/// <para>It is resolved on each render: it must be thread-safe and must not store the culture (in Interactive Server
/// each circuit may have its own). It is registered as a singleton.</para>
/// </remarks>
public interface IPh4Texts
{
    /// <summary>
    /// Text of <paramref name="key"/> in <see cref="CultureInfo.CurrentUICulture"/>. Never returns
    /// <see langword="null"/>: if the key does not exist, it returns the key itself.
    /// </summary>
    /// <param name="key">A key of <see cref="Ph4TextKeys"/>.</param>
    string Get(string key);

    /// <summary>
    /// Text of <paramref name="key"/> in <paramref name="culture"/>: used by the components inside a
    /// <see cref="Ph4Culture"/>. Never returns <see langword="null"/>.
    /// </summary>
    /// <remarks>
    /// The default implementation (for implementations prior to this member) calls <see cref="Get(string)"/> with
    /// <see cref="CultureInfo.CurrentUICulture"/> changed to <paramref name="culture"/> only during the call; it serves those
    /// that read the current culture (such as an <c>IStringLocalizer</c>). <see cref="Ph4Texts"/> replaces it with
    /// <see cref="Ph4Texts.Get(string, CultureInfo)"/>.
    /// </remarks>
    /// <param name="key">A key of <see cref="Ph4TextKeys"/>.</param>
    /// <param name="culture">Interface culture.</param>
    string Get(string key, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var current = CultureInfo.CurrentUICulture;
        if (culture.Equals(current))
        {
            return Get(key);
        }

        try
        {
            CultureInfo.CurrentUICulture = culture;
            return Get(key);
        }
        finally
        {
            CultureInfo.CurrentUICulture = current;
        }
    }
}
