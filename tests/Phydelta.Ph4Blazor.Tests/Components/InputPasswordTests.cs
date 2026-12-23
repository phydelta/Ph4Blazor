using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class InputPasswordTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_PasswordFieldWithShowButton()
    {
        var cut = Render<InputPasswordDePrueba>();

        var campo = cut.Find("input#clave");
        Assert.Equal("password", campo.GetAttribute("type"));
        Assert.Equal("Contraseña", campo.GetAttribute("placeholder"));
        campo.ShouldHaveClasses("form-control", "pe-6").ShouldNotHaveClasses("is-invalid", "form-icon-input");
        Assert.Equal("position-relative", cut.Find("input#clave").ParentElement!.GetAttribute("class"));

        var boton = cut.Find("button[type=button]");
        boton.ShouldHaveClasses("btn", "position-absolute", "top-0", "end-0", "text-body-tertiary");
        boton.ShouldHaveAria("label", "Mostrar contraseña").ShouldHaveAria("pressed", "false").ShouldHaveAria("controls", "clave");
        Assert.NotNull(boton.QuerySelector("svg[aria-hidden=true]"));
    }

    [Fact]
    public void Click_Button_ShowsAndHidesPasswordAndNotifies()
    {
        var avisos = new List<bool>();
        var cut = Render<InputPasswordDePrueba>(p => p.Add(x => x.OnVisibilityChanged, (bool v) => avisos.Add(v)));

        cut.Find("button[type=button]").Click();

        Assert.Equal("text", cut.Find("input#clave").GetAttribute("type"));
        cut.Find("button[type=button]").ShouldHaveAria("pressed", "true");

        cut.Find("button[type=button]").Click();

        Assert.Equal("password", cut.Find("input#clave").GetAttribute("type"));
        Assert.Equal([true, false], avisos);
    }

    [Fact]
    public void Change_Value_UpdatesModel()
    {
        var modelo = new LockScreenModel();
        var cut = Render<InputPasswordDePrueba>(p => p.Add(x => x.Modelo, modelo));

        cut.Find("input#clave").Change("secreta");

        Assert.Equal("secreta", modelo.Password);
    }

    [Fact]
    public void Submit_NoValue_MarksFieldInvalid()
    {
        var cut = Render<InputPasswordDePrueba>();

        cut.Find("form").Submit();

        var campo = cut.Find("input#clave");
        campo.ShouldHaveClasses("form-control", "is-invalid");
        Assert.Equal("true", campo.GetAttribute("aria-invalid"));
        Assert.Equal("Modelo.Password", campo.GetAttribute("name"));
    }

    [Fact]
    public void Render_WithIcon_ContainerWithIconAndFieldClass()
    {
        var cut = Render<InputPasswordDePrueba>(p => p.Add(x => x.Icono, "<i>llave</i>"));

        cut.Find("input#clave").ShouldHaveClasses("form-icon-input");
        Assert.Equal("form-icon-container", cut.Find("input#clave").ParentElement!.GetAttribute("class"));
        var icono = cut.Find("span.form-icon");
        icono.ShouldHaveAria("hidden", "true");
        Assert.Equal("llave", icono.TextContent);
    }

    [Fact]
    public void Render_WithClass_AddsToThemeClasses()
    {
        var cut = Render<InputPasswordDePrueba>(p => p.Add(x => x.Clase, "form-control mi-campo"));

        cut.Find("input#clave").ShouldHaveClasses("form-control", "mi-campo").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithoutToggle_NoButtonOrSlot()
    {
        var cut = Render<InputPasswordDePrueba>(p => p.Add(x => x.ShowToggle, false));

        Assert.Empty(cut.FindAll("button[type=button]"));
        cut.Find("input#clave").ShouldNotHaveClasses("pe-6");
    }

    [Fact]
    public void Render_NoId_ButtonWithoutAriaControls()
    {
        var cut = Render<InputPasswordDePrueba>(p => p.Add(x => x.IdCampo, null));

        cut.Find("button[type=button]").ShouldNotHaveAria("controls");
    }

    [Fact]
    public void Render_StaticSsr_NoShowButton()
    {
        UsarStaticSsr();

        var cut = Render<InputPasswordDePrueba>();

        Assert.Empty(cut.FindAll("button[type=button]"));
        Assert.Equal("password", cut.Find("input#clave").GetAttribute("type"));
        cut.Find("input#clave").ShouldNotHaveClasses("pe-6");
    }

    [Fact]
    public void Render_Prerender_ButtonAsInInteractive()
    {
        UsarPrerender();

        var cut = Render<InputPasswordDePrueba>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Single(cut.FindAll("button[type=button]"));
        Assert.Empty(JSInterop.Invocations);
    }
}
