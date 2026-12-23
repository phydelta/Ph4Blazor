using System.Reflection;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Demo.Client.Documentacion;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>Embedded XML documentation and parameter tables of the demo (#38).</summary>
public class DocumentacionXmlTests
{
    [Fact]
    public void Resources_EmbedLibraryAssemblyDocs()
    {
        var recursos = typeof(DocumentacionXml).Assembly.GetManifestResourceNames();

        Assert.Contains("ApiXml/Phydelta.Ph4Blazor.xml", recursos);
        Assert.Contains("ApiXml/Phydelta.Ph4Blazor.Charts.xml", recursos);
        Assert.DoesNotContain(recursos, r => r.StartsWith("ApiXml/Phydelta.Ph4Blazor.Demo", StringComparison.Ordinal));
    }

    [Fact]
    public void SummaryHtml_ForParameter_ReturnsItsSummary()
    {
        var html = DocumentacionXml.ResumenEnHtml(typeof(Ph4ComponentBase).GetProperty(nameof(Ph4ComponentBase.Class))!);

        Assert.Equal("Additional CSS classes; they are added to the component's own.", html);
    }

    [Fact]
    public void SummaryHtml_WithInheritdocCref_ReturnsReferencedMemberSummary()
    {
        var html = DocumentacionXml.ResumenEnHtml(typeof(ModalOptions).GetProperty(nameof(ModalOptions.Animated))!);

        Assert.Equal(DocumentacionXml.ResumenEnHtml(typeof(Modal).GetProperty(nameof(Modal.Animated))!), html);
        Assert.False(string.IsNullOrEmpty(html));
    }

    [Fact]
    public void SummaryHtml_ForAspNetCoreProperty_IsNull()
    {
        Assert.Null(DocumentacionXml.ResumenEnHtml(typeof(ComponentBase).GetProperty("Assets", BindingFlags.NonPublic | BindingFlags.Instance)!));
    }

    [Fact]
    public void ToHtml_ConvertsDocTagsAndEncodesText()
    {
        var resumen = XElement.Parse("""
            <summary>Uses <c>btn</c> &amp; <see cref="T:Phydelta.Ph4Blazor.Color"/>, <see cref="P:Phydelta.Ph4Blazor.Button.Href"/>,
              <see langword="null"/>, <paramref name="value"/>, <b>bold</b>, <i>it</i> &lt;x&gt;
              <see href="https://example.com/a?b=1&amp;c=2">docs</see> <see href="javascript:alert(1)">no</see>
              <para>Second.</para></summary>
            """, LoadOptions.PreserveWhitespace);

        Assert.Equal(
            "Uses <code>btn</code> &amp; <code>Color</code>, <code>Button.Href</code>, <code>null</code>, <code>value</code>, " +
            "<strong>bold</strong>, <em>it</em> &lt;x&gt; <a href=\"https://example.com/a?b=1&amp;c=2\">docs</a> no " +
            "<br />Second.",
            DocumentacionXml.AHtml(resumen));
    }

    [Fact]
    public void ToHtml_MarksSpanishQuotesWithLanguage()
    {
        var resumen = XElement.Parse("""
            <summary>"Remember me" (es: "Recordarme") &amp; "Next" (es: "Siguiente &lt;"), "All"/"Less" (es: "Todo"/"Menos (x)"), "Back" (es: sin comillas)</summary>
            """);

        Assert.Equal(
            "&quot;Remember me&quot; (es: <span lang=\"es\">&quot;Recordarme&quot;</span>) &amp; " +
            "&quot;Next&quot; (es: <span lang=\"es\">&quot;Siguiente &lt;&quot;</span>), &quot;All&quot;/&quot;Less&quot; " +
            "(es: <span lang=\"es\">&quot;Todo&quot;/&quot;Menos (x)&quot;</span>), &quot;Back&quot; (es: sin comillas)",
            DocumentacionXml.AHtml(resumen));
    }

    [Theory]
    [InlineData("T:Phydelta.Ph4Blazor.Color", "Color")]
    [InlineData("P:Phydelta.Ph4Blazor.Button.Href", "Button.Href")]
    [InlineData("M:Phydelta.Ph4Blazor.Styling.CssBuilder.AddClass(System.String)", "CssBuilder.AddClass")]
    [InlineData("T:Phydelta.Ph4Blazor.DataTable`1", "DataTable<T>")]
    [InlineData("P:Phydelta.Ph4Blazor.DataTable`1.Items", "DataTable<T>.Items")]
    public void ShortName_OfCref(string cref, string esperado)
    {
        Assert.Equal(esperado, DocumentacionXml.NombreCorto(cref));
    }

    [Fact]
    public void Parameters_OfButton_WithTypeDefaultAndDescription()
    {
        var parametros = ParametrosDeComponente.De(typeof(Button)).ToDictionary(p => p.Nombre);

        Assert.Equal("Color", parametros["Color"].Tipo);
        Assert.Equal("Color.Primary", parametros["Color"].PorDefecto);
        Assert.Equal("bool", parametros["Disabled"].Tipo);
        Assert.Equal("false", parametros["Disabled"].PorDefecto);
        Assert.Equal("string?", parametros["Href"].Tipo);
        Assert.Null(parametros["Href"].PorDefecto);
        Assert.Equal("EventCallback<MouseEventArgs>", parametros["OnClick"].Tipo);
        Assert.Equal("RenderFragment?", parametros["ChildContent"].Tipo);
        Assert.NotNull(parametros["Color"].DescripcionHtml);
        Assert.False(parametros["Color"].Comun);
        Assert.True(parametros["Class"].Comun);
        Assert.True(parametros["AdditionalAttributes"].CapturaAtributos);
        Assert.Equal("IReadOnlyDictionary<string, object>?", parametros["AdditionalAttributes"].Tipo);
        Assert.Equal(parametros.Keys.Order(StringComparer.Ordinal), ParametrosDeComponente.De(typeof(Button)).Select(p => p.Nombre));
    }

    [Fact]
    public void Parameters_AreComputedOncePerType()
    {
        Assert.Same(ParametrosDeComponente.De(typeof(Button)), ParametrosDeComponente.De(typeof(Button)));
    }

    [Fact]
    public void Parameters_OfOpenGeneric_HaveNoDefaults()
    {
        var parametros = ParametrosDeComponente.De(typeof(DataTable<>));

        Assert.Contains(parametros, p => p.Tipo.Contains("TItem", StringComparison.Ordinal));
        Assert.All(parametros, p => Assert.Null(p.PorDefecto));
        Assert.Equal("DataTable<TItem>", ParametrosDeComponente.NombreDelTipo(typeof(DataTable<>)));
    }

    [Fact]
    public void Parameters_MarksRequired()
    {
        var parametros = ParametrosDeComponente.De(typeof(CardImage)).ToDictionary(p => p.Nombre);

        Assert.True(parametros["Src"].Obligatorio);
        Assert.False(parametros["Class"].Obligatorio);
    }

    /// <summary>
    /// All the parameters of the library's components have a description in the table: checks the loading of the
    /// resources and the resolution of <c>&lt;inheritdoc/&gt;</c>. The ones inherited from ASP.NET Core (<c>InputBase</c>…) do not
    /// have embedded documentation.
    /// </summary>
    [Fact]
    public void Parameters_OfAllLibraryComponents_HaveDescription()
    {
        var sinDescripcion =
            from tipo in EnsambladosDeLaLibreria.Componentes
            from propiedad in tipo.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            where propiedad.GetCustomAttribute<ParameterAttribute>() is not null &&
                  propiedad.DeclaringType!.Assembly.GetName().Name!.StartsWith("Phydelta.Ph4Blazor", StringComparison.Ordinal) &&
                  propiedad.GetCustomAttribute<ObsoleteAttribute>() is null &&
                  DocumentacionXml.ResumenEnHtml(propiedad) is null
            select $"{tipo.Name}.{propiedad.Name}";

        Assert.Empty(sinDescripcion.Distinct());
    }
}
