using System.Globalization;

namespace Phydelta.Ph4Blazor.Demo.Client.Textos;

/// <summary>
/// Languages of the demo (#81, ADR-018): English (neutral, the one of the <c>.resx</c> without culture) and Spanish.
/// Both are shared by the server (<c>UseRequestLocalization</c> and <c>/demo/idioma/{idioma}</c>) and the top bar
/// selector.
/// </summary>
public static class IdiomasDeLaDemo
{
    /// <summary>Language used when the browser does not request one of the demo's: the neutral one.</summary>
    public const string PorDefecto = "en";

    /// <summary>Language codes, the neutral one first.</summary>
    public static IReadOnlyList<string> Codigos { get; } = ["en", "es"];

    /// <summary>Code and name of each language in its own language (they are not translated).</summary>
    public static IReadOnlyList<(string Codigo, string Nombre)> Nombres { get; } = [("en", "English"), ("es", "Español")];

    /// <summary>
    /// Demo language of <paramref name="cultura"/> (<c>es-MX</c> → <c>es</c>), or <see langword="null"/> if it is not
    /// one of the demo's.
    /// </summary>
    public static string? De(string? cultura)
    {
        if (string.IsNullOrWhiteSpace(cultura))
        {
            return null;
        }

        var idioma = cultura.Split('-', '_')[0];
        return Codigos.FirstOrDefault(c => string.Equals(c, idioma, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Demo language of the current culture (<see cref="CultureInfo.CurrentUICulture"/>).</summary>
    public static string Actual => De(CultureInfo.CurrentUICulture.Name) ?? PorDefecto;
}
