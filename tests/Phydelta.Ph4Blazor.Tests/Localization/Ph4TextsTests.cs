using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor.Tests.Localization;

/// <summary>Localization mechanism for the internal texts (#74, ADR-007).</summary>
public partial class Ph4TextsTests : Ph4BlazorTestContext
{
    private static readonly CultureInfo Castellano = CultureInfo.GetCultureInfo("es");
    private static readonly CultureInfo Ingles = CultureInfo.GetCultureInfo("en");

    public static TheoryData<string> Claves()
    {
        var datos = new TheoryData<string>();
        foreach (var campo in typeof(Ph4TextKeys).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            datos.Add((string)campo.GetValue(null)!);
        }
        return datos;
    }

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex Huecos();

    // -----------------------------------------------------------------------------------------------------
    // Resources
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [MemberData(nameof(Claves))]
    public void Resources_EachKey_ExistsInSpanishAndEnglishWithSamePlaceholders(string clave)
    {
        var es = Ph4Texts.Default.Get(clave, Castellano);
        var en = Ph4Texts.Default.Get(clave, Ingles);

        Assert.NotEqual(clave, es);
        Assert.False(string.IsNullOrWhiteSpace(es));
        Assert.False(string.IsNullOrWhiteSpace(en));
        Assert.Equal(
            Huecos().Matches(es).Select(m => m.Value).Order(),
            Huecos().Matches(en).Select(m => m.Value).Order());
    }

    [Fact]
    public void Resources_English_IsTranslationNotSpanish()
    {
        Assert.Equal("Close", Ph4Texts.Default.Get(Ph4TextKeys.Close, Ingles));
        Assert.Equal("Cerrar", Ph4Texts.Default.Get(Ph4TextKeys.Close, Castellano));
    }

    [Theory]
    [InlineData("es-ES", "Cerrar")]
    [InlineData("es-MX", "Cerrar")]
    [InlineData("en-US", "Close")]
    [InlineData("en-GB", "Close")]
    [InlineData("fr-FR", "Close")]
    [InlineData("", "Close")]
    public void Get_ByInterfaceCulture_UsesItsLanguageOrEnglish(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        Assert.Equal(esperado, Ph4Texts.Default.Get(Ph4TextKeys.Close));
    }

    [Fact]
    public void Get_UnknownKey_ReturnsKey()
    {
        Assert.Equal("NoExiste", Ph4Texts.Default.Get("NoExiste"));
    }

    [Theory]
    [InlineData("es-ES", "2 de 5")]
    [InlineData("en-US", "2 of 5")]
    public void Format_WithPlaceholders_FillsWithCurrentCulture(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        Assert.Equal(esperado, Ph4Texts.Default.Format(Ph4TextKeys.SlideLabel, 2, 5));
    }

    [Theory]
    [InlineData("es-ES", "Escribe tu email.")]
    [InlineData("en-US", "Enter your email.")]
    public void Ph4ValidationMessages_ByCulture_ReturnsLocalizedMessage(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        Assert.Equal(esperado, Ph4ValidationMessages.EmailRequired);
    }

    [Theory]
    [InlineData("es-ES", "Las contraseñas no coinciden.", "El código tiene que tener 6 dígitos.")]
    [InlineData("en-US", "The passwords don't match.", "The code must have 6 digits.")]
    public void Models_OwnValidation_UsesLocalizedMessages(string cultura, string contrasenas, string codigo)
    {
        using var _ = new CulturaDePrueba(cultura);
        var registro = new SignUpModel { Name = "Ana", Email = "ana@ejemplo.com", Password = "a", ConfirmPassword = "b", AcceptTerms = true };
        var dosPasos = new TwoFactorModel { Digits = ["1", "2", "3", null, null, null] };

        Assert.Equal(contrasenas, Assert.Single(Validar(registro)).ErrorMessage);
        Assert.Equal(codigo, Assert.Single(Validar(dosPasos)).ErrorMessage);
    }

    private static List<ValidationResult> Validar(object modelo)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(modelo, new ValidationContext(modelo), resultados, validateAllProperties: true);
        return resultados;
    }

    // -----------------------------------------------------------------------------------------------------
    // Registration in DI
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void AddPh4Blazor_RegistersDefaultTexts()
    {
        Assert.Same(Ph4Texts.Default, Services.GetRequiredService<IPh4Texts>());
    }

    [Fact]
    public void UseTexts_WithOwnClass_ComponentsUseIt()
    {
        using var _ = new CulturaDePrueba("fr-FR");
        Services.AddPh4Blazor().UseTexts<TextosEnFrances>();

        var cut = Render<CloseButton>();

        cut.Find("button").ShouldHaveAria("label", "Fermer");
    }

    [Fact]
    public void UseTexts_WithInstance_ComponentsUseItAndDelegateRestToBase()
    {
        using var _ = new CulturaDePrueba("fr-FR");
        Services.AddPh4Blazor().UseTexts(new TextosEnFrances());

        var cut = Render<Breadcrumb>();

        // TextosEnFrances only translates "Cerrar": the rest comes from the resources (English, the neutral culture, for French).
        cut.Find("nav").ShouldHaveAria("label", "Breadcrumb");
    }

    [Fact]
    public void Components_WithoutIPhoenixTextsRegistered_UseLibraryResources()
    {
        using var _ = new CulturaDePrueba("en-US");
        var registro = Services.Single(d => d.ServiceType == typeof(IPh4Texts));
        Services.Remove(registro);

        var cut = Render<CloseButton>();

        cut.Find("button").ShouldHaveAria("label", "Close");
    }

    [Fact]
    public void Components_WithTextParameter_WinsOverLocalized()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<CloseButton>(p => p.Add(x => x.AriaLabel, "Cerrar el aviso"));

        cut.Find("button").ShouldHaveAria("label", "Cerrar el aviso");
    }

    private sealed class TextosEnFrances : Ph4Texts
    {
        public override string Get(string key, CultureInfo culture) =>
            culture.TwoLetterISOLanguageName == "fr" && key == Ph4TextKeys.Close ? "Fermer" : base.Get(key, culture);
    }
}
