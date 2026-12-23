using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class EmojiPickerTests : Ph4BlazorTestContext
{
    private static IElement Toggle(IRenderedComponent<EmojiPicker> cut) => cut.Find(".p4b-emoji-picker-toggle");

    private static IElement Menu(IRenderedComponent<EmojiPicker> cut) => cut.Find(".p4b-emoji-picker");

    private IRenderedComponent<EmojiPicker> Abierto(Action<ComponentParameterCollectionBuilder<EmojiPicker>>? parametros = null)
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Render<EmojiPicker>(p => parametros?.Invoke(p));
        Toggle(cut).Click();
        return cut;
    }

    [Fact]
    public void Render_Closed_RendersButtonWithAccessibleNameAndWithoutCategories()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render<EmojiPicker>();

        var toggle = Toggle(cut);
        toggle.ShouldHaveAria("label", "Insertar emoji").ShouldHaveAria("expanded", "false");
        Assert.Equal("Insertar emoji", toggle.GetAttribute("title"));
        Assert.NotNull(toggle.QuerySelector("svg[aria-hidden=true]"));
        Menu(cut).ShouldHaveRole("dialog").ShouldHaveAria("label", "Insertar emoji").ShouldNotHaveClasses("show");
        Assert.Empty(cut.FindAll(".p4b-emoji-picker-item"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_WithAriaLabel_ReplacesDefaultName()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render<EmojiPicker>(p => p.Add(c => c.AriaLabel, "Elegir emoji"));

        Toggle(cut).ShouldHaveAria("label", "Elegir emoji");
        Menu(cut).ShouldHaveAria("label", "Elegir emoji");
    }

    [Fact]
    public void Render_WithEnglishUs_NameIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Abierto();

        Toggle(cut).ShouldHaveAria("label", "Insert emoji");
        Assert.Equal("Smileys", cut.Find(".p4b-emoji-picker-category h6").TextContent);
    }

    [Fact]
    public void Click_OnButton_OpensDropdownWithEightLocalizedCategories()
    {
        var cut = Abierto();

        Toggle(cut).ShouldHaveAria("expanded", "true");
        Menu(cut).ShouldHaveClasses("show");
        var grupos = cut.FindAll("[role=group]");
        Assert.Equal(8, grupos.Count);
        Assert.Equal(
            ["Caras", "Personas y gestos", "Animales y naturaleza", "Comida y bebida", "Actividades", "Viajes y lugares", "Objetos", "Símbolos"],
            grupos.Select(g => g.QuerySelector("h6")!.TextContent));
        Assert.All(grupos, g =>
        {
            var titulo = g.QuerySelector("h6")!;
            Assert.Equal(titulo.Id, g.GetAttribute("aria-labelledby"));
            Assert.NotEmpty(g.QuerySelectorAll(".p4b-emoji-picker-item"));
        });
    }

    [Fact]
    public void Render_EachEmoji_IsButtonWithAccessibleName()
    {
        var cut = Abierto();

        var primero = cut.Find(".p4b-emoji-picker-item");
        Assert.Equal("button", primero.LocalName);
        Assert.Equal("button", primero.GetAttribute("type"));
        Assert.Equal("😀", primero.TextContent);
        primero.ShouldHaveAria("label", "😀");
    }

    [Fact]
    public void Click_OnEmoji_RaisesOnSelectAndClosesDropdown()
    {
        var elegidos = new List<string>();
        var cut = Abierto(p => p.Add(c => c.OnSelect, (string e) => elegidos.Add(e)));

        cut.Find(".p4b-emoji-picker-item").Click();

        Assert.Equal(["😀"], elegidos);
        Toggle(cut).ShouldHaveAria("expanded", "false");
        Menu(cut).ShouldNotHaveClasses("show");
        Assert.Empty(cut.FindAll(".p4b-emoji-picker-item"));
    }

    [Fact]
    public void Click_OnEmoji_ReturnsFocusToTrigger()
    {
        var cut = Abierto();

        cut.Find(".p4b-emoji-picker-item").Click();

        JSInterop.VerifyFocusAsyncInvoke();
    }

    [Fact]
    public void Render_WithCustomCategories_RendersOnlyThose()
    {
        EmojiCategory[] categorias =
        [
            new("mias", ["🍕", "🍔"], Title: "Mis favoritos"),
            new(EmojiCatalog.Animals, ["🐶"]),
        ];
        var cut = Abierto(p => p.Add(c => c.Categories, categorias));

        var grupos = cut.FindAll("[role=group]");
        Assert.Equal(2, grupos.Count);
        Assert.Equal("Mis favoritos", grupos[0].QuerySelector("h6")!.TextContent);
        Assert.Equal("Animales y naturaleza", grupos[1].QuerySelector("h6")!.TextContent);
        Assert.Equal(3, cut.FindAll(".p4b-emoji-picker-item").Count);
    }

    [Fact]
    public void Render_UnknownKeyCategoryWithoutTitle_UsesKeyAsTitle()
    {
        var cut = Abierto(p => p.Add(c => c.Categories, [new EmojiCategory("otra", ["🙂"])]));

        Assert.Equal("otra", cut.Find("[role=group] h6").TextContent);
    }

    [Fact]
    public void Render_WithCustomIcon_ReplacesDefaultIcon()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render<EmojiPicker>(p => p.Add(c => c.Icon, "<b id=\"mio\">:)</b>"));

        Assert.Equal(":)", Toggle(cut).QuerySelector("#mio")!.TextContent);
        Assert.Null(Toggle(cut).QuerySelector("svg"));
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_GoToDropdown()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render<EmojiPicker>(p => p.Add(c => c.Class, "mio").AddUnmatched("data-prueba", "e"));

        cut.Find("[data-prueba=e]").ShouldHaveClasses("dropup", "mio").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithDisabled_DisablesButton()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render<EmojiPicker>(p => p.Add(c => c.Disabled, true));

        Assert.True(Toggle(cut).HasAttribute("disabled"));
    }

    [Fact]
    public void StaticSsr_DisablesButtonAndDoesNotUseJs()
    {
        UsarStaticSsr();

        var cut = Render<EmojiPicker>();

        Assert.True(Toggle(cut).HasAttribute("disabled"));
        Assert.Empty(cut.FindAll(".p4b-emoji-picker-item"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractiveAndNothingDisabled()
    {
        UsarPrerender();

        var cut = Render<EmojiPicker>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        var toggle = Toggle(cut);
        Assert.False(toggle.HasAttribute("disabled"));
        toggle.ShouldHaveAria("label", "Insertar emoji");
        Menu(cut).ShouldNotHaveClasses("show");
        Assert.Empty(JSInterop.Invocations);
    }
}
