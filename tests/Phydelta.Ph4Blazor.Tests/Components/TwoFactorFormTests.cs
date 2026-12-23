using System.ComponentModel.DataAnnotations;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class TwoFactorFormTests : Ph4BlazorTestContext
{
    private const string Focus = "Blazor._internal.domWrapper.focus";

    [Fact]
    public void Render_Default_SixAccessibleBoxesWithDashAndDisabledButton()
    {
        var cut = Render<TwoFactorForm>();

        cut.Find("form").ShouldHaveClasses("verification-form");
        Assert.Equal("Introduce el código de verificación", cut.Find("h1").TextContent);
        var grupo = cut.Find("div[role=group]");
        grupo.ShouldHaveClasses("d-flex", "align-items-center", "gap-2", "mb-3").ShouldHaveAria("label", "Código de verificación");
        var casillas = Casillas(cut);
        Assert.Equal(6, casillas.Count);
        for (var i = 0; i < 6; i++)
        {
            Assert.Equal($"Input.Digits[{i}]", casillas[i].GetAttribute("name"));
            Assert.Equal($"two-factor-digits-{i}", casillas[i].Id);
            Assert.Equal("numeric", casillas[i].GetAttribute("inputmode"));
            casillas[i].ShouldHaveClasses("form-control", "px-2", "text-center").ShouldHaveAria("label", $"Dígito {i + 1} de 6");
            Assert.False(casillas[i].HasAttribute("maxlength"));
        }
        Assert.Equal("one-time-code", casillas[0].GetAttribute("autocomplete"));
        Assert.True(casillas[0].HasAttribute("autofocus"));
        Assert.False(casillas[1].HasAttribute("autofocus"));
        var guion = grupo.QuerySelector("span[aria-hidden=true]")!;
        Assert.Equal("-", guion.TextContent);
        Assert.Same(casillas[3], guion.NextElementSibling);
        Assert.Equal("Input.RememberDevice", cut.Find("#two-factor-rememberdevice").GetAttribute("name"));
        Assert.True(cut.Find("button[type=submit]").HasAttribute("disabled"));
    }

    [Fact]
    public void Input_OneDigit_SavesItAndMovesFocusToNext()
    {
        JSInterop.SetupVoid(Focus, _ => true);
        var modelo = new TwoFactorModel();
        var cut = Render<TwoFactorForm>(p => p.Add(x => x.Model, modelo));

        Casillas(cut)[0].Input("5");

        Assert.Equal("5", modelo.Digits[0]);
        AssertFocoEn(cut, 1);
    }

    [Fact]
    public void Input_PastedCode_SpreadsItAndEnablesButton()
    {
        JSInterop.SetupVoid(Focus, _ => true);
        var modelo = new TwoFactorModel();
        var cut = Render<TwoFactorForm>(p => p.Add(x => x.Model, modelo));

        Casillas(cut)[0].Input("12 34-56");

        Assert.Equal("123456", modelo.Code);
        Assert.Equal("6", Casillas(cut)[5].GetAttribute("value"));
        Assert.False(cut.Find("button[type=submit]").HasAttribute("disabled"));
        AssertFocoEn(cut, 5);
    }

    [Fact]
    public void Input_WithoutDigits_ClearsBoxWithoutMovingFocus()
    {
        var modelo = new TwoFactorModel();
        modelo.Digits[2] = "7";
        var cut = Render<TwoFactorForm>(p => p.Add(x => x.Model, modelo));

        Casillas(cut)[2].Input("x");

        Assert.Null(modelo.Digits[2]);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void KeyDown_BackspaceOnEmptyBox_MovesToPrevious()
    {
        JSInterop.SetupVoid(Focus, _ => true);
        var cut = Render<TwoFactorForm>();

        Casillas(cut)[3].KeyDown(new KeyboardEventArgs { Key = "Backspace" });

        AssertFocoEn(cut, 2);
    }

    [Fact]
    public void KeyDown_BackspaceWithDigitOrOnFirst_DoesNotMoveFocus()
    {
        var modelo = new TwoFactorModel();
        modelo.Digits[3] = "1";
        var cut = Render<TwoFactorForm>(p => p.Add(x => x.Model, modelo));

        Casillas(cut)[3].KeyDown(new KeyboardEventArgs { Key = "Backspace" });
        Casillas(cut)[0].KeyDown(new KeyboardEventArgs { Key = "Backspace" });
        Casillas(cut)[5].KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });

        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void KeyDown_Arrows_MoveFocus()
    {
        JSInterop.SetupVoid(Focus, _ => true);
        var cut = Render<TwoFactorForm>();

        Casillas(cut)[2].KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
        var tercera = UltimoFoco();
        Casillas(cut)[4].KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });
        Assert.Equal(tercera, UltimoFoco());

        Casillas(cut)[2].KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });
        Assert.NotEqual(tercera, UltimoFoco());
        Assert.Equal(3, JSInterop.Invocations[Focus].Count);
    }

    [Fact]
    public void Submit_CompleteCode_CallsOnValidSubmitWithCode()
    {
        JSInterop.SetupVoid(Focus, _ => true);
        TwoFactorModel? recibido = null;
        var cut = Render<TwoFactorForm>(p => p.Add(x => x.OnValidSubmit, (TwoFactorModel m) => recibido = m));

        Casillas(cut)[0].Input("654321");
        cut.Find("#two-factor-rememberdevice").Change(true);
        cut.Find("form").Submit();

        Assert.Equal("654321", recibido?.Code);
        Assert.True(recibido?.RememberDevice);
    }

    [Fact]
    public void Submit_IncompleteCode_ErrorLinkedToGroup()
    {
        JSInterop.SetupVoid(Focus, _ => true);
        var enviado = false;
        var cut = Render<TwoFactorForm>(p => p.Add(x => x.OnValidSubmit, (TwoFactorModel _) => enviado = true));

        Casillas(cut)[0].Input("12");
        cut.Find("form").Submit();

        Assert.False(enviado);
        Assert.Equal("El código tiene que tener 6 dígitos.", cut.Find("#two-factor-code-error").TextContent);
        cut.Find("div[role=group]").ShouldHaveAria("describedby", "two-factor-code-error");
        Assert.All(Casillas(cut), c => c.ShouldHaveClasses("is-invalid"));
    }

    [Fact]
    public void Input_CompletingAfterError_RemovesError()
    {
        JSInterop.SetupVoid(Focus, _ => true);
        var cut = Render<TwoFactorForm>();
        cut.Find("form").Submit();
        Assert.Single(cut.FindAll("#two-factor-code-error"));

        Casillas(cut)[0].Input("123456");

        Assert.Empty(cut.FindAll("#two-factor-code-error"));
    }

    [Fact]
    public void Render_FourDigitModelWithoutDashOrRemember_RespectsThem()
    {
        var cut = Render<TwoFactorForm>(p => p
            .Add(x => x.Model, TwoFactorModel.WithLength(4))
            .Add(x => x.ShowSeparator, false)
            .Add(x => x.ShowRememberDevice, false)
            .Add(x => x.AutoFocus, false)
            .Add(x => x.ResendHref, "reenviar")
            .Add(x => x.Help, "<p id=\"ayuda\"></p>"));

        Assert.Equal(4, Casillas(cut).Count);
        Assert.Equal("Dígito 1 de 4", Casillas(cut)[0].GetAttribute("aria-label"));
        Assert.False(Casillas(cut)[0].HasAttribute("autofocus"));
        Assert.Empty(cut.FindAll("span[aria-hidden=true]"));
        Assert.Empty(cut.FindAll("input[type=checkbox]"));
        Assert.Equal("¿No has recibido el código?", cut.Find("a[href=reenviar]").TextContent);
        Assert.NotNull(cut.Find(".text-center.mb-7 #ayuda"));
    }

    [Fact]
    public void Render_StaticSsr_SingleCharacterBoxesAndEnabledButton()
    {
        UsarStaticSsr();

        var cut = Render<TwoFactorForm>();

        Assert.All(Casillas(cut), c => Assert.Equal("1", c.GetAttribute("maxlength")));
        Assert.False(cut.Find("button[type=submit]").HasAttribute("disabled"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Prerender_InteractiveMarkupWithoutJs()
    {
        UsarPrerender();

        var cut = Render<TwoFactorForm>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.All(Casillas(cut), c => Assert.False(c.HasAttribute("maxlength")));
        Assert.True(cut.Find("button[type=submit]").HasAttribute("disabled"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Theory]
    [InlineData("123456", true)]
    [InlineData("12345", false)]
    [InlineData("12a456", false)]
    public void ValidateCode_ByLengthAndDigits(string codigo, bool valido)
    {
        var modelo = new TwoFactorModel();
        for (var i = 0; i < Math.Min(codigo.Length, 6); i++)
        {
            modelo.Digits[i] = codigo[i].ToString();
        }

        var resultado = TwoFactorModel.ValidateCode(modelo.Code, new ValidationContext(modelo));

        Assert.Equal(valido, resultado == ValidationResult.Success);
    }

    [Fact]
    public void WithLength_ZeroLength_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TwoFactorModel.WithLength(0));
    }

    [Fact]
    public void TwoFactorModel_OnlyOnePublicConstructor_BindableFromSsrForm()
    {
        // Binding of [SupplyParameterFromForm] fails with "No converter registered" when there are several constructors.
        Assert.Single(typeof(TwoFactorModel).GetConstructors());
        Assert.Equal(6, new TwoFactorModel().Digits.Length);
    }

    private static IReadOnlyList<IElement> Casillas(IRenderedComponent<TwoFactorForm> cut) =>
        cut.FindAll("input[inputmode=numeric]");

    private string UltimoFoco() => ((ElementReference)JSInterop.Invocations[Focus][^1].Arguments[0]!).Id;

    // bUnit does not expose the id of the ElementReference in the markup: a checkbox's id is found by moving focus until
    // it with the arrow keys from its neighbour (KeyDown_Arrows_MoveFocus checks that the arrows are consistent).
    private string IdDeCasilla(IRenderedComponent<TwoFactorForm> cut, int indice)
    {
        var desde = indice > 0 ? indice - 1 : indice + 1;
        Casillas(cut)[desde].KeyDown(new KeyboardEventArgs { Key = indice > 0 ? "ArrowRight" : "ArrowLeft" });
        return UltimoFoco();
    }

    private void AssertFocoEn(IRenderedComponent<TwoFactorForm> cut, int indice)
    {
        Assert.Single(JSInterop.Invocations[Focus]);
        var enfocada = UltimoFoco();
        Assert.Equal(IdDeCasilla(cut, indice), enfocada);
    }
}
