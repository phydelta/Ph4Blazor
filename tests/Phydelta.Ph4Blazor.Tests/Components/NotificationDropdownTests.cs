using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class NotificationDropdownTests : Ph4BlazorTestContext
{
    private static readonly NotificationItem[] Avisos =
    [
        new() { Id = "1", Title = "Laura Ortega", Message = "Te ha mencionado.", Ago = "10m", Time = "10:41", Date = "7 de agosto", IsRead = true },
        new() { Id = "2", Title = "Elena Castro", Message = "Ha creado un evento.", Href = "/eventos/2" },
        new() { Id = "3", Title = "Irene Navarro", Message = "Le ha gustado.", AvatarSrc = "/img/kiera.webp" },
    ];

    private static IElement Toggle(IRenderedComponent<NotificationDropdown> cut) => cut.Find(".dropdown > .nav-link");

    private static IElement Menu(IRenderedComponent<NotificationDropdown> cut) => cut.Find(".notification-dropdown-menu");

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithTimeAndDate_SeparatesWithSpace()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render<NotificationDropdown>(p => p.Add(c => c.Items, Avisos));

        var hora = cut.Find("strong");
        Assert.Equal("10:41", hora.TextContent);
        Assert.Contains("10:41 7 de agosto", hora.ParentElement!.TextContent.Trim());
    }

    [Fact]
    public void Render_WithNotifications_RendersBellAndClosedCardWithoutJs()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render<NotificationDropdown>(p => p.Add(c => c.Items, Avisos).Add(c => c.HistoryHref, "/notificaciones"));

        var toggle = Toggle(cut);
        Assert.Equal("a", toggle.LocalName);
        Assert.Equal("/notificaciones", toggle.GetAttribute("href"));
        toggle.ShouldHaveAria("label", "Notificaciones (2 sin leer)").ShouldHaveAria("expanded", "false");
        Assert.NotNull(toggle.QuerySelector("svg[width='20']"));
        var menu = Menu(cut);
        menu.ShouldHaveRole("dialog").ShouldHaveAria("label", "Notificaciones");
        menu.ShouldHaveClasses("dropdown-menu", "dropdown-menu-end", "navbar-dropdown-caret", "py-0", "shadow", "border")
            .ShouldNotHaveClasses("show");
        Assert.Equal("Notificaciones", cut.Find(".card-header h5").TextContent);
        Assert.NotNull(cut.Find(".card-body > .p4b-dropdown-scroll"));
        Assert.Equal(2, cut.Instance.UnreadCount);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Items_RendersEachReadOrUnreadNotification()
    {
        var cut = Render<NotificationDropdown>(p => p.Add(c => c.Items, Avisos));

        var tarjetas = cut.FindAll("[data-p4b-notification]");
        Assert.Equal(3, tarjetas.Count);
        Assert.Equal("read", tarjetas[0].GetAttribute("data-p4b-notification"));
        tarjetas[0].ShouldHaveClasses("notification-card", "read", "border-bottom");
        tarjetas[1].ShouldHaveClasses("notification-card", "unread", "border-bottom");
        tarjetas[2].ShouldHaveClasses("notification-card", "unread").ShouldNotHaveClasses("border-bottom");
        Assert.Equal("Laura Ortega", tarjetas[0].QuerySelector("h4")!.TextContent.Trim());
        Assert.Contains("10m", tarjetas[0].QuerySelector("p")!.TextContent, StringComparison.Ordinal);
        Assert.Contains("10:41", tarjetas[0].TextContent, StringComparison.Ordinal);
        Assert.Contains("7 de agosto", tarjetas[0].TextContent, StringComparison.Ordinal);
        Assert.Equal("/eventos/2", tarjetas[1].QuerySelector("h4 a")!.GetAttribute("href"));
        Assert.Equal("/img/kiera.webp", tarjetas[2].QuerySelector("img")!.GetAttribute("src"));
        // Without OnReadChanged there is no actions menu; without HistoryHref or FooterContent there is no footer.
        Assert.Empty(cut.FindAll(".notification-dropdown"));
        Assert.Empty(cut.FindAll(".card-footer"));
    }

    [Fact]
    public void Render_WithoutNotifications_RendersEmptyTextAndButton()
    {
        var cut = Render<NotificationDropdown>();

        Assert.Equal("No hay notificaciones.", cut.Find(".card-body p").TextContent);
        var toggle = Toggle(cut);
        Assert.Equal("button", toggle.LocalName);
        toggle.ShouldHaveAria("label", "Notificaciones");
        Assert.Equal(0, cut.Instance.UnreadCount);
    }

    [Fact]
    public void Render_EmptyContentAndFooterContent_ReplaceDefaults()
    {
        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.EmptyContent, (RenderFragment)(b => b.AddMarkupContent(0, "<p id=\"vacio\">Nada</p>")))
            .Add(c => c.FooterContent, (RenderFragment)(b => b.AddMarkupContent(0, "<a id=\"pie\" href=\"/x\">Todo</a>")))
            .Add(c => c.HistoryHref, "/historial"));

        cut.Find("#vacio");
        cut.Find(".card-footer #pie");
        Assert.Empty(cut.FindAll(".card-footer a[href='/historial']"));
    }

    [Fact]
    public void Render_ItemTemplate_ReplacesContentOfEachNotification()
    {
        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.Items, Avisos)
            .Add(c => c.ItemTemplate, n => b => b.AddMarkupContent(0, $"<span class=\"plantilla\">{n.Title}</span>")));

        Assert.Equal(3, cut.FindAll(".plantilla").Count);
        Assert.Empty(cut.FindAll("[data-p4b-notification] h4"));
    }

    [Fact]
    public void Render_OwnTexts_AppliedToBellAndFooter()
    {
        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.Items, Avisos)
            .Add(c => c.Title, "Alerts")
            .Add(c => c.AriaLabel, "Alerts")
            .Add(c => c.UnreadText, "{0} unread")
            .Add(c => c.HistoryText, "History")
            .Add(c => c.HistoryHref, "/h"));

        Toggle(cut).ShouldHaveAria("label", "Alerts (2 unread)");
        Assert.Equal("Alerts", cut.Find(".card-header h5").TextContent);
        Assert.Equal("History", cut.Find(".card-footer a").TextContent);
    }

    [Fact]
    public void Render_InsideNarrowNavbarIcons_GoesInItsLiWithSmallIcon()
    {
        var cut = Render(b =>
        {
            b.OpenComponent<NavbarIcons>(0);
            b.AddComponentParameter(1, nameof(NavbarIcons.Slim), true);
            b.AddComponentParameter(2, nameof(NavbarIcons.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<NotificationDropdown>(0);
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        var li = cut.Find("ul.navbar-nav-icons > li.nav-item.dropdown");
        Assert.NotNull(li.QuerySelector(".nav-link svg[width='12']"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Events
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Click_OnBell_OpensCardAndNotifies()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        bool? abierto = null;
        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.Items, Avisos)
            .Add(c => c.OpenChanged, (bool v) => abierto = v));

        Toggle(cut).Click();

        Menu(cut).ShouldHaveClasses("show");
        Toggle(cut).ShouldHaveAria("expanded", "true");
        Assert.True(abierto);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.DismissFunction));
    }

    [Fact]
    public void Click_MarkAll_InvokesOnMarkAllAsRead()
    {
        var veces = 0;
        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.Items, Avisos)
            .Add(c => c.OnMarkAllAsRead, () => veces++));

        var boton = cut.Find(".card-header button");
        Assert.Equal("Marcar todas como leídas", boton.TextContent);
        boton.Click();

        Assert.Equal(1, veces);
    }

    [Fact]
    public void Render_AllRead_DoesNotRenderMarkAll()
    {
        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.Items, Avisos.Select(a => a with { IsRead = true }))
            .Add(c => c.OnMarkAllAsRead, () => { }));

        Assert.Empty(cut.FindAll(".card-header button"));
        Toggle(cut).ShouldHaveAria("label", "Notificaciones");
    }

    [Theory]
    [InlineData(0, false, "Marcar como no leída")]
    [InlineData(1, true, "Marcar como leída")]
    public void Click_NotificationAction_InvokesOnReadChangedWithOppositeState(int indice, bool leida, string texto)
    {
        DesplegableJs.Configurar(JSInterop);
        NotificationReadChangedEventArgs? recibido = null;
        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.Items, Avisos)
            .Add(c => c.OnReadChanged, (NotificationReadChangedEventArgs e) => recibido = e));
        var acciones = cut.FindAll(".notification-dropdown")[indice];
        acciones.QuerySelector("button")!.ShouldHaveAria("label", "Acciones de la notificación");

        acciones.QuerySelector("button")!.Click();
        var item = cut.FindAll(".notification-dropdown")[indice].QuerySelector(".dropdown-item")!;
        Assert.Equal(texto, item.TextContent.Trim());
        item.Click();

        Assert.NotNull(recibido);
        Assert.Same(Avisos[indice], recibido.Item);
        Assert.Equal(leida, recibido.IsRead);
    }

    [Fact]
    public void Parameters_NewList_UpdatesNotificationsAndCounter()
    {
        var cut = Render<NotificationDropdown>(p => p.Add(c => c.Items, Avisos));

        cut.Render(p => p.Add(c => c.Items, Avisos.Select(a => a with { IsRead = true }).ToList()));

        Assert.Equal(0, cut.Instance.UnreadCount);
        Assert.All(cut.FindAll("[data-p4b-notification]"), e => Assert.Equal("read", e.GetAttribute("data-p4b-notification")));
    }

    [Fact]
    public async Task Dispose_Open_ReleasesDropdownJs()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        var cut = Render<NotificationDropdown>(p => p.Add(c => c.Items, Avisos));
        Toggle(cut).Click();

        await DisposeComponentsAsync();

        Assert.Equal(1, DesplegableJs.Liberaciones(js.Cierre));
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_WithHistoryHref_BellIsLinkToHistory()
    {
        UsarStaticSsr();

        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.Items, Avisos)
            .Add(c => c.HistoryHref, "/notificaciones")
            .Add(c => c.OnMarkAllAsRead, () => { }));

        var toggle = Toggle(cut);
        Assert.Equal("/notificaciones", toggle.GetAttribute("href"));
        Assert.False(toggle.HasAttribute("aria-expanded"));
        Assert.True(cut.Find(".card-header button").HasAttribute("disabled"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_WithoutHistoryHref_BellIsDisabled()
    {
        UsarStaticSsr();

        var cut = Render<NotificationDropdown>(p => p.Add(c => c.Items, Avisos));

        Assert.True(Toggle(cut).HasAttribute("disabled"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_Render_RendersClosedCardWithoutJs()
    {
        UsarPrerender();

        var cut = Render<NotificationDropdown>(p => p
            .Add(c => c.Items, Avisos)
            .Add(c => c.HistoryHref, "/notificaciones")
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Equal(3, cut.FindAll("[data-p4b-notification]").Count);
        Menu(cut).ShouldNotHaveClasses("show");
        Assert.Empty(JSInterop.Invocations);
    }
}
