using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Components;

/// <summary>
/// Compatibility with a strict <i>Content Security Policy</i> (#75): components do not generate their own
/// <c>style</c> attributes (Blazor applies them with <c>setAttribute('style', …)</c>, which <c>style-src</c> without
/// <c>'unsafe-inline'</c> blocks); they use provider classes or CSSOM from their JavaScript. See <c>docs/csp.md</c>.
/// </summary>
public class CspTests : Ph4BlazorTestContext
{
    [Fact]
    public void Components_StaticSsr_EmitsNoStyleAttributes()
    {
        UsarStaticSsr();

        var cut = Render<AuditoriaCspDePrueba>();

        Assert.Empty(ConStyle(cut));
    }

    [Fact]
    public void Components_Prerender_EmitsNoStyleAttributesAndRendersFloatingAndModals()
    {
        UsarPrerender();

        var cut = Render<AuditoriaCspDePrueba>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Empty(ConStyle(cut));
        // The prerender markup is the interactive one: tooltip, popover and open modals, with their classes instead of style.
        cut.Find("div.tooltip").ShouldHaveClasses("p4b-floating");
        cut.Find("div.popover").ShouldHaveClasses("p4b-floating");
        var modales = cut.FindAll(".modal");
        Assert.Equal(2, modales.Count);
        Assert.All(modales, m => m.ShouldHaveClasses("d-block"));
        modales[1].ShouldHaveClasses("p4b-modal-level-1");
        cut.FindAll(".modal-backdrop")[1].ShouldHaveClasses("p4b-modal-level-1");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Modal_MoreLevelsThanClasses_LastFallsBackToStyleWithLevelZIndex()
    {
        SuperposicionJs.Configurar(JSInterop);
        var niveles = new Bootstrap5StyleProvider().ModalLevels;

        var cut = Render(builder =>
        {
            for (var i = 0; i <= niveles + 1; i++)
            {
                builder.OpenComponent<Modal>(0);
                builder.SetKey(i);
                builder.AddComponentParameter(1, nameof(Modal.Visible), true);
                builder.AddComponentParameter(2, nameof(Modal.Id), $"m{i}");
                builder.CloseComponent();
            }
        });

        // Levels 1 to ModalLevels: class, no style.
        for (var i = 1; i <= niveles; i++)
        {
            var modal = cut.Find($"#m{i}");
            modal.ShouldHaveClasses($"p4b-modal-level-{i}");
            Assert.Null(modal.GetAttribute("style"));
        }

        // Above: no level class and the z-index in style (needs style-src-attr, documented).
        var ultimo = cut.Find($"#m{niveles + 1}");
        Assert.DoesNotContain(ultimo.ClassList, c => c.StartsWith("p4b-modal-level-", StringComparison.Ordinal));
        Assert.Equal($"z-index: {1055 + ((niveles + 1) * 10)}", ultimo.GetAttribute("style"));
        var fondos = cut.FindAll(".modal-backdrop");
        Assert.Equal($"z-index: {1050 + ((niveles + 1) * 10)}", fondos[niveles + 1].GetAttribute("style"));
        Assert.All(fondos.Take(niveles + 1), f => Assert.Null(f.GetAttribute("style")));
    }

    [Fact]
    public void Modal_ConsumerStyle_IsKeptWithoutAddingDisplay()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Render<Modal>(p => p.Add(c => c.Visible, true).Add(c => c.Style, "color: red"));

        var modal = cut.Find(".modal");
        Assert.Equal("color: red", modal.GetAttribute("style"));
        modal.ShouldHaveClasses("modal", "d-block");
    }

    [Fact]
    public void NavbarTopMenu_MegaMenu_LimitsHeightWithClassAndNoStyle()
    {
        var menu = new NavMenu(new NavMenuSection("Apps", [new NavMenuItem { Title = "Clientes", Href = "crm/clientes" }]) { MegaMenu = true });

        var cut = Render<NavbarTopMenu>(p => p.Add(x => x.Menu, menu).Add(x => x.ShowMore, false));

        var zona = cut.Find(".dropdown-menu-card > .scrollbar");
        zona.ShouldHaveClasses("border-0", "scrollbar", "p4b-navbar-mega-menu-scroll");
        Assert.Empty(ConStyle(cut));
    }

    [Fact]
    public async Task Tooltip_Open_HasNoStyleAndJsPositionsIt()
    {
        TooltipTests.ConfigurarModulo(JSInterop);
        var cut = Render<Tooltip>(p => p.Add(c => c.Text, "Ayuda").AddChildContent("<button type=\"button\">B</button>"));

        await cut.InvokeAsync(cut.Instance.OpenAsync);

        var flotante = cut.Find("div.tooltip");
        flotante.ShouldHaveClasses("tooltip", "p4b-floating");
        Assert.Null(flotante.GetAttribute("style"));
        Assert.Contains(JSInterop.Invocations, i => i.Identifier == OverlayJsModule.PositionFunction);
    }

    private static List<string> ConStyle<T>(IRenderedComponent<T> cut)
        where T : IComponent =>
        cut.FindAll("[style]").Select(e => $"<{e.LocalName} class=\"{e.ClassName}\" style=\"{e.GetAttribute("style")}\">").ToList();
}
