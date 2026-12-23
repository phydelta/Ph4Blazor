using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace Phydelta.Ph4Blazor.Demo.Client.Textos;

/// <summary>
/// Texts of a page or component of the demo (ADR-018): the keys of its <c>.resx</c> resources, read with
/// its <see cref="IStringLocalizer"/> in a given culture (that of a <see cref="Ph4Culture"/>) or, if there is none,
/// in the current one.
/// </summary>
/// <remarks>
/// <para><see cref="IStringLocalizer"/> only reads <see cref="CultureInfo.CurrentUICulture"/>. With another culture, it sets it
/// during the (synchronous) call and restores it afterwards, like the default implementation of
/// <c>IPh4Texts.Get(key, culture)</c>: it never changes the thread culture outside the call.</para>
/// <para>Usage in a component:</para>
/// <code>
/// @inject IStringLocalizer&lt;MiPagina&gt; Localizador
/// &lt;h1&gt;@T["Titulo"]&lt;/h1&gt;
/// &lt;p&gt;@T.Html("Introduccion", RendererInfo.Name)&lt;/p&gt;   @* resource markup, encoded arguments *@
/// &lt;span&gt;@T.Plural("SinLeer", pendientes)&lt;/span&gt;      @* SinLeer.One / SinLeer.Other keys *@
/// @code {
///     [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? CulturaLocal { get; set; }
///     private TextosLocales T =&gt; new(Localizador, CulturaLocal);
/// }
/// </code>
/// <para>A key that does not exist returns the key itself (what <see cref="IStringLocalizer"/> does); the tests of
/// <c>Demo.Tests/Texts</c> check that all of them exist in all languages.</para>
/// </remarks>
/// <param name="localizador">Resource localizer of the component (<c>IStringLocalizer&lt;T&gt;</c>).</param>
/// <param name="cultura">Culture of the texts and of the formats; <see langword="null"/>: the current one.</param>
public readonly struct TextosLocales(IStringLocalizer localizador, CultureInfo? cultura = null)
{
    /// <summary>Key suffix for the singular (<c>one</c> category of CLDR).</summary>
    public const string SufijoSingular = ".One";

    /// <summary>Key suffix for the plural (<c>other</c> category of CLDR).</summary>
    public const string SufijoPlural = ".Other";

    /// <summary>Culture of the texts: the given one or <see cref="CultureInfo.CurrentUICulture"/>.</summary>
    public CultureInfo CulturaDeLosTextos => cultura ?? CultureInfo.CurrentUICulture;

    /// <summary>Culture of numbers and dates: the given one or <see cref="CultureInfo.CurrentCulture"/>.</summary>
    public CultureInfo CulturaDeLosFormatos => cultura ?? CultureInfo.CurrentCulture;

    /// <summary>Text of <paramref name="clave"/>.</summary>
    public string this[string clave] => Buscar(clave);

    /// <summary>Composite format of <paramref name="clave"/> (<c>"{0} de {1}"</c>) with <paramref name="argumentos"/>.</summary>
    public string this[string clave, params object?[] argumentos] =>
        string.Format(CulturaDeLosFormatos, Buscar(clave), argumentos);

    /// <summary>
    /// Text of <paramref name="clave"/> with inline markup (<c>&lt;code&gt;</c>, <c>&lt;strong&gt;</c>,
    /// <c>&lt;a href="{0}"&gt;</c>…): the resource belongs to the application and is painted as is; each argument is formatted with
    /// the culture (<c>{0:N1}</c>) and then HTML-encoded. A test checks the allowed tags.
    /// </summary>
    /// <remarks>
    /// Encoding does not validate a URL: an argument that ends in <c>href</c> and comes from the user must be validated first
    /// (<c>http</c>/<c>https</c> scheme or relative path).
    /// </remarks>
    public MarkupString Html(string clave, params object?[] argumentos) =>
        new(string.Format(new FormatoCodificado(CulturaDeLosFormatos), Buscar(clave), argumentos));

    /// <summary>
    /// Singular or plural of <paramref name="clave"/> depending on <paramref name="cantidad"/>: it reads
    /// <c>{clave}.One</c> or <c>{clave}.Other</c> and formats it with <c>{0}</c> = the amount and, then,
    /// <paramref name="argumentos"/>.
    /// </summary>
    public string Plural(string clave, long cantidad, params object?[] argumentos)
    {
        var sufijo = EsSingular(CulturaDeLosTextos, cantidad) ? SufijoSingular : SufijoPlural;
        return string.Format(CulturaDeLosFormatos, Buscar(clave + sufijo), [cantidad, .. argumentos]);
    }

    /// <summary>
    /// The <c>one</c> category of the CLDR plural rules for languages with two forms: 0 and 1 in French and Portuguese
    /// (except Portugal's); only 1 in English, Spanish, German, Italian, Dutch, Portugal's Portuguese… The
    /// languages with more forms (Russian, Polish, Czech, Arabic…) or without plural (Japanese, Chinese…) are not covered (ADR-018).
    /// </summary>
    internal static bool EsSingular(CultureInfo cultura, long cantidad) =>
        cultura.TwoLetterISOLanguageName == "fr" || (cultura.TwoLetterISOLanguageName == "pt" && cultura.Name != "pt-PT")
            ? cantidad is 0 or 1
            : cantidad == 1;

    private string Buscar(string clave)
    {
        ArgumentNullException.ThrowIfNull(localizador);
        var actual = CultureInfo.CurrentUICulture;
        if (cultura is null || cultura.Equals(actual))
        {
            return localizador[clave];
        }

        try
        {
            CultureInfo.CurrentUICulture = cultura;
            return localizador[clave];
        }
        finally
        {
            CultureInfo.CurrentUICulture = actual;
        }
    }

    /// <summary>Formats each argument with the culture and HTML-encodes it (for <see cref="Html"/>).</summary>
    private sealed class FormatoCodificado(CultureInfo cultura) : IFormatProvider, ICustomFormatter
    {
        public object? GetFormat(Type? formatType) => formatType == typeof(ICustomFormatter) ? this : cultura.GetFormat(formatType);

        public string Format(string? format, object? arg, IFormatProvider? formatProvider) =>
            WebUtility.HtmlEncode(arg is IFormattable formateable ? formateable.ToString(format, cultura) : Convert.ToString(arg, cultura) ?? "");
    }
}
