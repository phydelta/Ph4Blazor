using System.Globalization;
using System.Resources;

namespace Phydelta.Ph4Blazor.Localization;

/// <summary>
/// Default internal texts (ADR-007): the resources <c>Localization/Ph4Texts.resx</c> (English, the assembly's neutral
/// culture) and <c>Localization/Ph4Texts.es.resx</c> (Spanish), chosen by <see cref="CultureInfo.CurrentUICulture"/>. A
/// culture without its own resources uses those of its parent culture and, at the end, English.
/// </summary>
/// <remarks>
/// <para>It works without registering anything: it is what the components use if there is no <see cref="IPh4Texts"/> in DI.</para>
/// <para>To add a language or change texts, inherit and override <see cref="Get(string, CultureInfo)"/>, returning
/// <c>base.Get(...)</c> for what you do not change, and register it with <c>AddPh4Blazor().UseTexts&lt;MyTexts&gt;()</c>
/// (see <c>docs/localization.md</c>):</para>
/// <code>
/// public sealed class FrenchTexts : Ph4Texts
/// {
///     public override string Get(string key, CultureInfo culture) =&gt;
///         culture.TwoLetterISOLanguageName == "fr" &amp;&amp; key == Ph4TextKeys.Close ? "Fermer" : base.Get(key, culture);
/// }
/// </code>
/// </remarks>
public class Ph4Texts : IPh4Texts
{
    private static readonly ResourceManager Resources =
        new("Phydelta.Ph4Blazor.Localization.Ph4Texts", typeof(Ph4Texts).Assembly);

    /// <summary>Shared instance (stateless).</summary>
    public static Ph4Texts Default { get; } = new();

    /// <inheritdoc />
    public string Get(string key) => Get(key, CultureInfo.CurrentUICulture);

    /// <summary>
    /// Text of <paramref name="key"/> in <paramref name="culture"/>; if the key does not exist, the key itself.
    /// </summary>
    /// <param name="key">A key of <see cref="Ph4TextKeys"/>.</param>
    /// <param name="culture">Interface culture.</param>
    public virtual string Get(string key, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Resources.GetString(key, culture) ?? key;
    }
}
