using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class UserDropdownTests : Ph4BlazorTestContext
{
    private static readonly NavMenuItem[] Enlaces =
    [
        new() { Title = "Perfil", Href = "/perfil", Icon = b => b.AddMarkupContent(0, "<svg class=\"icono\"></svg>") },
        new() { Title = "Idioma", Href = "/idioma", Disabled = true },
    ];

    private static IElement Toggle(IRenderedComponent<UserDropdown> cut) => cut.Find(".dropdown > .nav-link");

    private static IElement Menu(IRenderedComponent<UserDropdown> cut) => cut.Find(".dropdown-profile");

    [Fact]
    public void Render_WithNameAndAvatar_PaintsAvatarAndClosedCard()
    {
        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Marta Ruiz").Add(c => c.AvatarSrc, "/img/marta.webp"));

        var toggle = Toggle(cut);
        Assert.Equal("button", toggle.LocalName);
        toggle.ShouldHaveAria("label", "Cuenta de Marta Ruiz").ShouldHaveAria("expanded", "false");
        toggle.ShouldHaveClasses("nav-link", "lh-1", "pe-0");
        var avatar = toggle.QuerySelector(".avatar")!;
        avatar.ShouldHaveClasses("avatar-l");
        Assert.Equal("/img/marta.webp", avatar.QuerySelector("img")!.GetAttribute("src"));
        var menu = Menu(cut);
        menu.ShouldHaveRole("dialog").ShouldHaveAria("label", "Cuenta de Marta Ruiz").ShouldNotHaveClasses("show");
        Assert.Equal("Marta Ruiz", cut.Find(".dropdown-profile h6").TextContent);
        cut.Find(".dropdown-profile .avatar.avatar-xl");
        // Without links, sign-out or footer there is nothing else.
        Assert.Empty(cut.FindAll(".dropdown-profile ul"));
        Assert.Empty(cut.FindAll(".dropdown-profile .card-footer"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_WithoutImage_UsesInitials()
    {
        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Ana Pérez"));

        Assert.Equal("AP", Toggle(cut).QuerySelector(".avatar-name")!.TextContent.Trim());
    }

    [Fact]
    public void Render_Links_RendersLinksWithIconAndDisabledOnes()
    {
        var cut = Render<UserDropdown>(p => p
            .Add(c => c.Name, "Ana")
            .Add(c => c.Links, Enlaces)
            .Add(c => c.FooterLinks, [new NavMenuItem { Title = "Otra cuenta", Href = "/cuentas" }]));

        var enlaces = cut.FindAll(".p4b-dropdown-scroll li > a");
        Assert.Equal(2, enlaces.Count);
        Assert.Equal("/perfil", enlaces[0].GetAttribute("href"));
        Assert.NotNull(enlaces[0].QuerySelector("[aria-hidden=true] svg.icono"));
        Assert.Equal("Perfil", enlaces[0].QuerySelector("span:last-child")!.TextContent);
        Assert.False(enlaces[1].HasAttribute("href"));
        enlaces[1].ShouldHaveAria("disabled", "true");
        Assert.Equal("/cuentas", cut.Find(".card-footer li > a").GetAttribute("href"));
    }

    [Fact]
    public void Render_SignOutHref_RendersSignOutLink()
    {
        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Ana").Add(c => c.SignOutHref, "/salir").Add(c => c.SignOutText, "Salir"));

        var salir = cut.Find(".card-footer a[href='/salir']");
        salir.ShouldHaveClasses("btn", "w-100");
        Assert.Equal("Salir", salir.TextContent.Trim());
    }

    [Fact]
    public void Render_Slots_RendersSubtitleContentSignOutAndFooterContent()
    {
        var cut = Render<UserDropdown>(p => p
            .Add(c => c.Name, "Ana")
            .Add(c => c.Subtitle, (RenderFragment)(b => b.AddMarkupContent(0, "<p id=\"correo\">ana@x.com</p>")))
            .Add(c => c.ChildContent, (RenderFragment)(b => b.AddMarkupContent(0, "<input id=\"estado\" />")))
            .Add(c => c.SignOut, (RenderFragment)(b => b.AddMarkupContent(0, "<form id=\"salir\"></form>")))
            .Add(c => c.SignOutHref, "/no-se-usa")
            .Add(c => c.FooterContent, (RenderFragment)(b => b.AddMarkupContent(0, "<a id=\"legal\">Privacidad</a>"))));

        cut.Find(".dropdown-profile #correo");
        cut.Find(".dropdown-profile #estado");
        cut.Find(".card-footer #salir");
        cut.Find(".card-footer #legal");
        Assert.Empty(cut.FindAll("a[href='/no-se-usa']"));
    }

    [Fact]
    public void Render_OwnAriaLabel_ReplacesDefault()
    {
        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Ana").Add(c => c.AriaLabel, "Mi cuenta"));

        Toggle(cut).ShouldHaveAria("label", "Mi cuenta");
    }

    [Fact]
    public void Render_Slim_RendersNameAndArrowInsteadOfAvatar()
    {
        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Olivia").Add(c => c.Slim, true));

        var toggle = Toggle(cut);
        Assert.Null(toggle.QuerySelector(".avatar"));
        Assert.Contains("Olivia", toggle.TextContent, StringComparison.Ordinal);
        Assert.NotNull(toggle.QuerySelector("svg"));
        toggle.ShouldHaveClasses("text-nowrap");
    }

    [Fact]
    public void Click_OnAvatar_OpensCard()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        bool? abierto = null;
        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Ana").Add(c => c.OpenChanged, (bool v) => abierto = v));

        Toggle(cut).Click();

        Menu(cut).ShouldHaveClasses("show");
        Assert.True(abierto);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.PositionFunction));
    }

    [Fact]
    public async Task Dispose_WhenOpen_ReleasesDropdownJs()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Ana").Add(c => c.Open, true));
        cut.WaitForAssertion(() => Assert.Equal(1, js.Llamadas(OverlayJsModule.DismissFunction)));

        await DisposeComponentsAsync();

        Assert.Equal(1, DesplegableJs.Liberaciones(js.Cierre));
    }

    [Fact]
    public void StaticSsr_WithHref_AvatarIsProfileLink()
    {
        UsarStaticSsr();

        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Ana").Add(c => c.Href, "/perfil"));

        var toggle = Toggle(cut);
        Assert.Equal("a", toggle.LocalName);
        Assert.Equal("/perfil", toggle.GetAttribute("href"));
        Assert.False(toggle.HasAttribute("aria-expanded"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_WithoutHref_AvatarIsDisabled()
    {
        UsarStaticSsr();

        var cut = Render<UserDropdown>(p => p.Add(c => c.Name, "Ana"));

        Assert.True(Toggle(cut).HasAttribute("disabled"));
    }

    [Fact]
    public void Prerender_Render_RendersClosedCardWithoutJs()
    {
        UsarPrerender();

        var cut = Render<UserDropdown>(p => p
            .Add(c => c.Name, "Ana")
            .Add(c => c.Links, Enlaces)
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        Menu(cut).ShouldNotHaveClasses("show");
        Assert.Equal(2, cut.FindAll(".dropdown-profile li").Count);
        Assert.Empty(JSInterop.Invocations);
    }
}
