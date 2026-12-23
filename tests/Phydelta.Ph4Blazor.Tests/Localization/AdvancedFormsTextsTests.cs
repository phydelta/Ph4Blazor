using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Localization;

/// <summary>
/// Internal texts of FileDropZone, Rating and RangeSlider (#23) in Spanish and English, and with
/// <see cref="Ph4Culture"/>. In prerender (same markup as interactive and without JS).
/// </summary>
public class AdvancedFormsTextsTests : Ph4BlazorTestContext
{
    private IRenderedComponent<TComponent> Prerender<TComponent>(
        Action<ComponentParameterCollectionBuilder<TComponent>>? parametros = null)
        where TComponent : IComponent
    {
        UsarPrerender();
        return Render<TComponent>(p =>
        {
            p.SetAssignedRenderMode(RenderMode.InteractiveServer);
            parametros?.Invoke(p);
        });
    }

    [Theory]
    [InlineData("es-ES", "2,5 de 5", "Valoración: 2,5 de 5")]
    [InlineData("en-US", "2.5 of 5", "Rating: 2.5 of 5")]
    public void Rating_WithoutTexts_UsesCultureTexts(string cultura, string valor, string resumen)
    {
        using var _ = new CulturaDePrueba(cultura);

        var editable = Prerender<Rating<decimal>>(p => p.Add(x => x.Value, 2.5m).Add(x => x.AllowHalf, true));
        var soloLectura = Render<Rating<decimal>>(p => p.Add(x => x.Value, 2.5m).Add(x => x.ReadOnly, true));

        editable.FindAll("input")[4].ShouldHaveAria("label", valor);
        soloLectura.Find("[role=img]").ShouldHaveAria("label", resumen);
    }

    [Theory]
    [InlineData("es-ES", "Mínimo", "Máximo")]
    [InlineData("en-US", "Minimum", "Maximum")]
    public void RangeSlider_Double_CultureNames(string cultura, string minimo, string maximo)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<RangeSlider<int>>(p => p.Add(x => x.Lower, 10).Add(x => x.Upper, 90));

        cut.FindAll("input")[0].ShouldHaveAria("label", minimo);
        cut.FindAll("input")[1].ShouldHaveAria("label", maximo);
    }

    [Theory]
    [InlineData("es-ES", "Suelta aquí tus ficheros")]
    [InlineData("en-US", "Drop your files here")]
    public void FileDropZone_WithoutMessage_UsesCultureOne(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<FileDropZone>(p => p.Add(x => x.Multiple, true));

        cut.Find("input[type=file]").ShouldHaveAria("label", esperado);
        Assert.Contains(esperado, cut.Find(".p4b-dropzone-message").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Ph4Culture_English_RatingInEnglish()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render(builder =>
        {
            builder.OpenComponent<Ph4Culture>(0);
            builder.AddComponentParameter(1, nameof(Ph4Culture.Culture), "en-US");
            builder.AddComponentParameter(2, nameof(Ph4Culture.ChildContent), (RenderFragment)(b =>
            {
                b.OpenComponent<Rating<double>>(0);
                b.AddComponentParameter(1, "Value", 1.5);
                b.AddComponentParameter(2, "ReadOnly", true);
                b.CloseComponent();
            }));
            builder.CloseComponent();
        });

        cut.Find("[role=img]").ShouldHaveAria("label", "Rating: 1.5 of 5");
    }
}
