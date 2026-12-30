using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

/// <summary>Fonts of the typographies: the <c>@font-face</c> rules and their files (#26).</summary>
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void EditorialTypography_LiterataItalic_MirrorsTheUprightFaces()
    {
        var literata = FontFaces("editorial").Where(f => f.Contains("\"P4b Literata\"", StringComparison.Ordinal)).ToArray();
        var upright = literata.Where(f => f.Contains("font-style: normal;", StringComparison.Ordinal)).ToArray();
        var italic = literata.Where(f => f.Contains("font-style: italic;", StringComparison.Ordinal)).ToArray();

        // Same subsets, weight range and unicode-range: only the style and the file change.
        Assert.Equal(2, upright.Length);
        Assert.Equal(
            upright.Select(f => f.Replace("font-style: normal;", "font-style: italic;", StringComparison.Ordinal)
                .Replace("-wght-normal.woff2", "-wght-italic.woff2", StringComparison.Ordinal)),
            italic);
    }

    [Theory]
    [InlineData("inter")]
    [InlineData("editorial")]
    public void Typography_FontFiles_AreServedFromThePackage(string name)
    {
        var carpeta = Path.Join(Wwwroot, "css", "typographies");
        var urls = FontFaces(name).Select(f => FontUrl().Match(f).Groups[1].Value).ToArray();

        Assert.NotEmpty(urls);
        Assert.All(urls, url =>
        {
            Assert.StartsWith("../../fonts/", url, StringComparison.Ordinal);
            Assert.True(File.Exists(Path.GetFullPath(Path.Join(carpeta, url))), url);
        });
    }

    private static string[] FontFaces(string name) =>
        [.. FontFace().Matches(File.ReadAllText(Path.Join(Wwwroot, "css", "typographies", name + ".css"))).Select(m => m.Value)];

    [GeneratedRegex(@"@font-face \{[^}]*\}")]
    private static partial Regex FontFace();

    [GeneratedRegex(@"url\(""([^""]+)""\)")]
    private static partial Regex FontUrl();
}
