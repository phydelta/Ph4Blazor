using System.Globalization;
using Microsoft.Extensions.Localization;
using Phydelta.Ph4Blazor.Demo.Client.Layout;
using Phydelta.Ph4Blazor.Demo.Client.Textos;

namespace Phydelta.Ph4Blazor.Demo.Tests.Texts;

/// <summary>
/// <see cref="TextosLocales"/> (#82, ADR-018): texts of the demo's resources in a culture other than the thread's,
/// markup with encoded arguments and plurals.
/// </summary>
public sealed class TextosLocalesTests
{
    private static readonly CultureInfo Castellano = CultureInfo.GetCultureInfo("es-ES");
    private static readonly CultureInfo Ingles = CultureInfo.GetCultureInfo("en");

    /// <summary>Test localizer: the text of each key depends on the thread's culture when it is read.</summary>
    private sealed class LocalizadorDePrueba(Dictionary<string, Dictionary<string, string>> textos) : IStringLocalizer
    {
        public LocalizedString this[string name]
        {
            get
            {
                var idioma = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                return textos.TryGetValue(idioma, out var delIdioma) && delIdioma.TryGetValue(name, out var texto)
                    ? new LocalizedString(name, texto)
                    : new LocalizedString(name, name, resourceNotFound: true);
            }
        }

        public LocalizedString this[string name, params object[] arguments] => throw new NotSupportedException();

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => throw new NotSupportedException();
    }

    private static readonly LocalizadorDePrueba Localizador = new(new()
    {
        ["en"] = new()
        {
            ["Titulo"] = "Localization",
            ["Datos"] = "Valid data for {0}.",
            ["Total"] = "Total: {0:N1}",
            ["Enlace"] = "Read <a href=\"{0}\">the guide</a> about <code>{1}</code>.",
            ["Importe"] = "Amount: <strong>{0:N1}</strong>",
            ["Atributo"] = "<a title=\"{0}\">x</a>",
            ["NotificacionMencion"] = "Mentioned you.",
            ["SinLeer.One"] = "{0} unread notification",
            ["SinLeer.Other"] = "{0} unread notifications",
        },
        ["es"] = new()
        {
            ["Titulo"] = "Localización",
            ["Importe"] = "Importe: <strong>{0:N1}</strong>",
            ["Total"] = "Total: {0:N1}",
            ["SinLeer.One"] = "{0} notificación sin leer",
            ["SinLeer.Other"] = "{0} notificaciones sin leer",
        },
        ["fr"] = new()
        {
            ["SinLeer.One"] = "{0} notification non lue",
            ["SinLeer.Other"] = "{0} notifications non lues",
        },
    });

    [Fact]
    public void Indexer_WithoutCulture_UsesThreadCulture()
    {
        using var _ = new CulturaDePrueba(Castellano);

        Assert.Equal("Localización", new TextosLocales(Localizador)["Titulo"]);
    }

    [Fact]
    public void Indexer_WithCulture_UsesItAndRestoresThreadCulture()
    {
        using var _ = new CulturaDePrueba(Castellano);

        var texto = new TextosLocales(Localizador, Ingles)["Titulo"];

        Assert.Equal("Localization", texto);
        Assert.Equal(Castellano, CultureInfo.CurrentUICulture);
    }

    [Fact]
    public void Indexer_MissingKey_ReturnsKey()
    {
        Assert.Equal("NoExiste", new TextosLocales(Localizador, Ingles)["NoExiste"]);
    }

    [Fact]
    public void IndexerWithArguments_FormatsWithGivenCulture()
    {
        using var _ = new CulturaDePrueba(Ingles);

        Assert.Equal("Total: 1.234,5", new TextosLocales(Localizador, Castellano)["Total", 1234.5]);
        Assert.Equal("Total: 1,234.5", new TextosLocales(Localizador)["Total", 1234.5]);
    }

    [Fact]
    public void Html_WithArguments_KeepsResourceMarkupAndEncodesArguments()
    {
        var html = new TextosLocales(Localizador, Ingles).Html("Enlace", "/docs?a=1&b=2", "<script>");

        Assert.Equal("Read <a href=\"/docs?a=1&amp;b=2\">the guide</a> about <code>&lt;script&gt;</code>.", html.Value);
    }

    [Fact]
    public void Html_WithNumericFormat_FormatsWithCultureAndEncodes()
    {
        Assert.Equal("Importe: <strong>1.234,5</strong>", new TextosLocales(Localizador, Castellano).Html("Importe", 1234.5).Value);
        Assert.Equal("Amount: <strong>1,234.5</strong>", new TextosLocales(Localizador, Ingles).Html("Importe", 1234.5).Value);
    }

    [Fact]
    public void Html_ArgumentWithQuotes_DoesNotLeaveAttribute()
    {
        var html = new TextosLocales(Localizador, Ingles).Html("Atributo", "\" onclick='x' \"");

        Assert.Equal("<a title=\"&quot; onclick=&#39;x&#39; &quot;\">x</a>", html.Value);
    }

    [Fact]
    public void Translate_Notifications_TranslatesKeyAndRespectsKeysWithoutMessage()
    {
        NotificationItem[] notificaciones = [new() { Id = "1", Title = "Ana", Message = "NotificacionMencion" }, new() { Id = "2", Title = "Luis" }];

        var traducidas = DemoBarraSuperior.Traducir(notificaciones, new TextosLocales(Localizador, Ingles));

        Assert.Equal("Mentioned you.", traducidas[0].Message);
        Assert.Null(traducidas[1].Message);
        Assert.Equal("NotificacionMencion", notificaciones[0].Message);
    }

    [Theory]
    [InlineData("pt-BR", 0, true)]
    [InlineData("pt", 0, true)]
    [InlineData("pt-PT", 0, false)]
    [InlineData("pt-PT", 1, true)]
    [InlineData("de", 0, false)]
    public void Plural_LanguageRule_SingularByCldr(string cultura, long cantidad, bool singular)
    {
        var localizador = new LocalizadorDePrueba(new() { [CultureInfo.GetCultureInfo(cultura).TwoLetterISOLanguageName] = new() { ["N.One"] = "one", ["N.Other"] = "other" } });

        Assert.Equal(singular ? "one" : "other", new TextosLocales(localizador, CultureInfo.GetCultureInfo(cultura)).Plural("N", cantidad));
    }

    [Theory]
    [InlineData("en", 0, "0 unread notifications")]
    [InlineData("en", 1, "1 unread notification")]
    [InlineData("en", 2, "2 unread notifications")]
    [InlineData("es", 0, "0 notificaciones sin leer")]
    [InlineData("es", 1, "1 notificación sin leer")]
    [InlineData("es", 1000, "1000 notificaciones sin leer")]
    [InlineData("fr", 0, "0 notification non lue")]
    [InlineData("fr", 1, "1 notification non lue")]
    [InlineData("fr", 2, "2 notifications non lues")]
    public void Plural_ByCountAndLanguage_ChoosesSingularOrPlural(string cultura, long cantidad, string esperado)
    {
        Assert.Equal(esperado, new TextosLocales(Localizador, CultureInfo.GetCultureInfo(cultura)).Plural("SinLeer", cantidad));
    }

    /// <summary>Sets the thread's culture during a test and restores it when done.</summary>
    private sealed class CulturaDePrueba : IDisposable
    {
        private readonly CultureInfo _cultura = CultureInfo.CurrentCulture;
        private readonly CultureInfo _culturaUi = CultureInfo.CurrentUICulture;

        public CulturaDePrueba(CultureInfo cultura)
        {
            CultureInfo.CurrentCulture = cultura;
            CultureInfo.CurrentUICulture = cultura;
        }

        public void Dispose()
        {
            CultureInfo.CurrentCulture = _cultura;
            CultureInfo.CurrentUICulture = _culturaUi;
        }
    }
}
