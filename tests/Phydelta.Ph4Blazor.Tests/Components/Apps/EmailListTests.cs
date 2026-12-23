using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class EmailListTests : Ph4BlazorTestContext
{
    private sealed record Correo(int Id, string De, string Asunto, bool NoLeido = false, bool Destacado = false, DateTimeOffset? Fecha = null, bool Adjuntos = false, string? Resumen = null);

    private static readonly DateTimeOffset Ahora = new(2026, 6, 15, 18, 0, 0, TimeSpan.Zero);

    private static readonly Correo[] Correos =
    [
        new(1, "Laura", "Reunión", NoLeido: true, Destacado: true, Fecha: new(2026, 6, 15, 9, 30, 0, TimeSpan.Zero), Adjuntos: true, Resumen: "Os paso el acta"),
        new(2, "Elena", "Factura", Fecha: new(2026, 6, 14, 22, 5, 0, TimeSpan.Zero)),
        new(3, "Irene", "Vacaciones"),
    ];

    private readonly TiempoDePrueba _tiempo = new();

    public EmailListTests()
    {
        Services.AddSingleton<TimeProvider>(_tiempo);
        _tiempo.Avanzar(Ahora - _tiempo.GetUtcNow());
    }

    private IRenderedComponent<EmailList<Correo>> Renderizar(Action<ComponentParameterCollectionBuilder<EmailList<Correo>>>? parametros = null, Correo[]? items = null) =>
        Render<EmailList<Correo>>(p =>
        {
            p.Add(c => c.Items, items ?? Correos)
             .Add(c => c.ItemSender, c => c.De)
             .Add(c => c.ItemSubject, c => c.Asunto)
             .Add(c => c.ItemKey, c => c.Id)
             .Add(c => c.ItemDate, c => c.Fecha)
             .Add(c => c.ItemUnread, c => c.NoLeido);
            parametros?.Invoke(p);
        });

    private static IElement[] Filas(IRenderedComponent<EmailList<Correo>> cut) => [.. cut.FindAll("li[data-p4b-email]")];

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithItems_RendersRowPerEmailWithSenderAndSubject()
    {
        var cut = Renderizar();

        var filas = Filas(cut);
        Assert.Equal(3, filas.Length);
        Assert.Equal("Laura", filas[0].QuerySelector(".p4b-email-sender")!.TextContent);
        Assert.Equal("Reunión", filas[0].QuerySelector(".p4b-email-subject")!.TextContent);
        cut.Find("ul").ShouldHaveAria("label", "Mensajes");
        cut.Find(".p4b-email-list").ShouldHaveClasses("p4b-email-list");
    }

    [Fact]
    public void Render_WithEnglishUs_ListNameIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Renderizar();

        cut.Find("ul").ShouldHaveAria("label", "Messages");
    }

    [Fact]
    public void Render_WithAriaLabel_ReplacesDefaultName()
    {
        var cut = Renderizar(p => p.Add(c => c.AriaLabel, "Bandeja de entrada"));

        cut.Find("ul").ShouldHaveAria("label", "Bandeja de entrada");
    }

    [Fact]
    public void Render_Unread_MarksRowWithClassAndLocalizedHiddenText()
    {
        var cut = Renderizar();

        var filas = Filas(cut);
        Assert.Equal("unread", filas[0].GetAttribute("data-p4b-email"));
        filas[0].ShouldHaveClasses("p4b-email-item-unread");
        Assert.Contains("No leído:", filas[0].QuerySelector(".visually-hidden")!.TextContent);
        Assert.Equal("read", filas[1].GetAttribute("data-p4b-email"));
        filas[1].ShouldNotHaveClasses("p4b-email-item-unread");
        Assert.Empty(filas[1].QuerySelectorAll(".visually-hidden"));
    }

    [Fact]
    public void Render_UnreadWithUnreadText_UsesCustomText()
    {
        var cut = Renderizar(p => p.Add(c => c.UnreadText, "Sin leer:"));

        Assert.Contains("Sin leer:", Filas(cut)[0].QuerySelector(".visually-hidden")!.TextContent);
    }

    [Fact]
    public void Render_UnreadInEnglishUs_HiddenTextIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Renderizar();

        Assert.Contains("Unread:", Filas(cut)[0].QuerySelector(".visually-hidden")!.TextContent);
    }

    [Fact]
    public void Render_WithSummaryAndAttachments_RendersThem()
    {
        var cut = Renderizar(p => p
            .Add(c => c.ItemPreview, c => c.Resumen)
            .Add(c => c.ItemHasAttachments, c => c.Adjuntos));

        var fila = Filas(cut)[0];
        Assert.Contains("Os paso el acta", fila.QuerySelector(".p4b-email-summary")!.TextContent);
        var adjunto = fila.QuerySelector("[title]")!;
        Assert.Equal("Adjuntos", adjunto.GetAttribute("title"));
        Assert.Contains("Adjuntos", adjunto.TextContent);
        Assert.Empty(Filas(cut)[1].QuerySelectorAll("[title]"));
    }

    [Fact]
    public void Render_WithAttachmentsText_UsesCustomText()
    {
        var cut = Renderizar(p => p
            .Add(c => c.ItemHasAttachments, c => c.Adjuntos).Add(c => c.AttachmentsText, "Con ficheros"));

        Assert.Equal("Con ficheros", Filas(cut)[0].QuerySelector("[title]")!.GetAttribute("title"));
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Renderizar(p => p.Add(c => c.Class, "mia p4b-email-list").AddUnmatched("data-prueba", "e"));

        cut.Find("[data-prueba=e]").ShouldHaveClasses("p4b-email-list", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithoutItemsOrItemSender_Throws()
    {
        Assert.ThrowsAny<Exception>(() => Render<EmailList<Correo>>(p => p
            .Add(c => c.Items, null!).Add(c => c.ItemSender, c => c.De)));
    }

    [Fact]
    public void Render_WithAvatars_RendersDecorativeAvatarPerRow()
    {
        var cut = Renderizar(p => p.Add(c => c.ShowAvatars, true));

        var avatares = cut.FindAll(".p4b-email-list li .avatar");
        Assert.Equal(3, avatares.Count);
        Assert.All(avatares, a => a.ShouldHaveAria("hidden", "true"));
    }

    [Fact]
    public void Render_WithoutAvatars_NoAvatar()
    {
        var cut = Renderizar();

        Assert.Empty(cut.FindAll(".avatar"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Date
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_TodayDate_ShowsTime()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Renderizar();

        var tiempo = Filas(cut)[0].QuerySelector("time")!;
        Assert.Equal("9:30", tiempo.TextContent);
        Assert.Equal("2026-06-15T09:30:00.0000000+00:00", tiempo.GetAttribute("datetime"));
    }

    [Fact]
    public void Render_OtherDayDate_ShowsShortDate()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Renderizar();

        Assert.Equal("14/6/2026", Filas(cut)[1].QuerySelector("time")!.TextContent);
    }

    [Fact]
    public void Render_WithEnglishUs_DateAndTimeUseCultureFormat()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Renderizar();

        Assert.Equal("6/14/2026", Filas(cut)[1].QuerySelector("time")!.TextContent);
        Assert.Equal("9:30 AM", Filas(cut)[0].QuerySelector("time")!.TextContent.Replace('\u202f', ' '));
    }

    [Fact]
    public void Render_WithoutDate_NoTime()
    {
        var cut = Renderizar();

        Assert.Empty(Filas(cut)[2].QuerySelectorAll("time"));
    }

    [Fact]
    public void Render_WithDateFormatter_UsesItInsteadOfDefaultFormat()
    {
        var cut = Renderizar(p => p.Add(c => c.DateFormatter, f => $"dia {f.Day}"));

        Assert.Equal("dia 15", Filas(cut)[0].QuerySelector("time")!.TextContent);
        Assert.Equal("dia 14", Filas(cut)[1].QuerySelector("time")!.TextContent);
    }

    // -----------------------------------------------------------------------------------------------------
    // Empty
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithoutItems_RendersDefaultTextAndNoList()
    {
        var cut = Renderizar(items: []);

        Assert.Equal("No hay mensajes", cut.Find(".p4b-email-list > .text-center").TextContent);
        Assert.Empty(cut.FindAll("ul"));
    }

    [Fact]
    public void Render_WithoutItemsAndEmptyText_UsesCustomText()
    {
        var cut = Renderizar(p => p.Add(c => c.EmptyText, "Bandeja vacía"), items: []);

        Assert.Equal("Bandeja vacía", cut.Find(".text-center").TextContent);
    }

    [Fact]
    public void Render_WithoutItemsAndEmptyContent_ContentWinsOverText()
    {
        var cut = Renderizar(p => p
            .Add(c => c.EmptyText, "texto")
            .Add(c => c.EmptyContent, "<em id=\"vacio\">Nada</em>"), items: []);

        Assert.Equal("Nada", cut.Find(".text-center #vacio").TextContent);
        Assert.DoesNotContain("texto", cut.Find(".text-center").TextContent);
    }

    [Fact]
    public void Render_WithoutItemsInEnglishUs_DefaultTextIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Renderizar(items: []);

        Assert.Equal("No messages", cut.Find(".text-center").TextContent);
    }

    // -----------------------------------------------------------------------------------------------------
    // Starred
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithItemStarred_RendersStarWithAriaPressed()
    {
        var cut = Renderizar(p => p
            .Add(c => c.ItemStarred, c => c.Destacado)
            .Add(c => c.OnStarredChanged, (EmailStarredChangedEventArgs<Correo> _) => { }));

        var estrellas = cut.FindAll(".p4b-email-star");
        Assert.Equal(3, estrellas.Count);
        estrellas[0].ShouldHaveAria("pressed", "true").ShouldHaveAria("label", "Destacado").ShouldHaveClasses("p4b-email-star-on");
        estrellas[1].ShouldHaveAria("pressed", "false").ShouldNotHaveClasses("p4b-email-star-on");
        Assert.Equal("button", estrellas[0].GetAttribute("type"));
    }

    [Fact]
    public void Render_WithStarLabel_UsesCustomText()
    {
        var cut = Renderizar(p => p
            .Add(c => c.ItemStarred, c => c.Destacado).Add(c => c.StarLabel, "Favorito")
            .Add(c => c.OnStarredChanged, (EmailStarredChangedEventArgs<Correo> _) => { }));

        cut.Find(".p4b-email-star").ShouldHaveAria("label", "Favorito");
    }

    [Fact]
    public void Render_WithoutItemStarred_NoStars()
    {
        var cut = Renderizar();

        Assert.Empty(cut.FindAll(".p4b-email-star"));
    }

    [Fact]
    public void Click_OnStar_InvokesOnStarredChangedWithInvertedValue()
    {
        var recibidos = new List<EmailStarredChangedEventArgs<Correo>>();
        var cut = Renderizar(p => p
            .Add(c => c.ItemStarred, c => c.Destacado)
            .Add(c => c.OnStarredChanged, (EmailStarredChangedEventArgs<Correo> e) => recibidos.Add(e)));

        cut.FindAll(".p4b-email-star")[0].Click();
        cut.FindAll(".p4b-email-star")[1].Click();

        Assert.Equal(2, recibidos.Count);
        Assert.Same(Correos[0], recibidos[0].Item);
        Assert.False(recibidos[0].Starred);
        Assert.Same(Correos[1], recibidos[1].Item);
        Assert.True(recibidos[1].Starred);
    }

    [Fact]
    public void Render_StarWithoutOnStarredChanged_IsDisabled()
    {
        var cut = Renderizar(p => p.Add(c => c.ItemStarred, c => c.Destacado));

        Assert.All(cut.FindAll(".p4b-email-star"), e => Assert.True(e.HasAttribute("disabled")));
    }

    // -----------------------------------------------------------------------------------------------------
    // Selection
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithoutSelectable_NoCheckboxesOrBar()
    {
        var cut = Renderizar();

        Assert.Empty(cut.FindAll("input[type=checkbox]"));
        Assert.Empty(cut.FindAll(".p4b-email-list-toolbar"));
    }

    [Fact]
    public void Render_WithSelectable_RendersSelectAllAndCheckboxPerRowWithLocalizedName()
    {
        var cut = Renderizar(p => p.Add(c => c.Selectable, true));

        var casillas = cut.FindAll("input[type=checkbox]");
        Assert.Equal(4, casillas.Count);
        casillas[0].ShouldHaveAria("label", "Seleccionar todos");
        casillas[1].ShouldHaveAria("label", "Seleccionar el mensaje de Laura: Reunión");
    }

    [Fact]
    public void Render_SelectableInEnglishUs_CheckboxNamesAreTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Renderizar(p => p.Add(c => c.Selectable, true));

        var casillas = cut.FindAll("input[type=checkbox]");
        casillas[0].ShouldHaveAria("label", "Select all");
        casillas[1].ShouldHaveAria("label", "Select the message from Laura: Reunión");
    }

    [Fact]
    public void Render_WithSelectAllLabel_UsesCustomText()
    {
        var cut = Renderizar(p => p.Add(c => c.Selectable, true).Add(c => c.SelectAllLabel, "Todos"));

        cut.Find("input[type=checkbox]").ShouldHaveAria("label", "Todos");
    }

    [Fact]
    public void Change_OnCheckbox_NotifiesSelectionWithItem()
    {
        IReadOnlyCollection<Correo>? seleccion = null;
        var cut = Renderizar(p => p
            .Add(c => c.Selectable, true)
            .Add(c => c.SelectedItemsChanged, (IReadOnlyCollection<Correo> s) => seleccion = s));

        cut.FindAll("input[type=checkbox]")[2].Change(true);

        Assert.Equal([Correos[1]], seleccion);
    }

    [Fact]
    public void Change_UncheckingCheckbox_RemovesItFromSelection()
    {
        IReadOnlyCollection<Correo>? seleccion = null;
        var cut = Renderizar(p => p
            .Add(c => c.Selectable, true)
            .Add(c => c.SelectedItems, [Correos[0], Correos[1]])
            .Add(c => c.SelectedItemsChanged, (IReadOnlyCollection<Correo> s) => seleccion = s));

        cut.FindAll("input[type=checkbox]")[1].Change(false);

        Assert.Equal([Correos[1]], seleccion);
    }

    [Fact]
    public void Render_WithSelectedItems_MarksRowsAndCheckboxes()
    {
        var cut = Renderizar(p => p.Add(c => c.Selectable, true).Add(c => c.SelectedItems, [Correos[1]]));

        var filas = Filas(cut);
        filas[1].ShouldHaveClasses("p4b-email-item-selected");
        filas[0].ShouldNotHaveClasses("p4b-email-item-selected");
        Assert.True(cut.FindAll("input[type=checkbox]")[2].HasAttribute("checked"));
        Assert.False(cut.FindAll("input[type=checkbox]")[0].HasAttribute("checked"));
    }

    [Fact]
    public void Change_SelectAll_NotifiesAllItems()
    {
        IReadOnlyCollection<Correo>? seleccion = null;
        var cut = Renderizar(p => p
            .Add(c => c.Selectable, true)
            .Add(c => c.SelectedItemsChanged, (IReadOnlyCollection<Correo> s) => seleccion = s));

        cut.FindAll("input[type=checkbox]")[0].Change(true);

        Assert.Equal(Correos, seleccion);
    }

    [Fact]
    public void Change_UncheckAll_NotifiesEmptySelection()
    {
        IReadOnlyCollection<Correo>? seleccion = null;
        var cut = Renderizar(p => p
            .Add(c => c.Selectable, true).Add(c => c.SelectedItems, Correos)
            .Add(c => c.SelectedItemsChanged, (IReadOnlyCollection<Correo> s) => seleccion = s));

        var todos = cut.FindAll("input[type=checkbox]")[0];
        Assert.True(todos.HasAttribute("checked"));
        todos.Change(false);

        Assert.Empty(seleccion!);
    }

    [Fact]
    public void Render_SelectableWithoutItems_DisablesSelectAll()
    {
        var cut = Renderizar(p => p.Add(c => c.Selectable, true), items: []);

        Assert.True(cut.Find("input[type=checkbox]").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_WithToolbarContent_RendersToolbar()
    {
        var cut = Renderizar(p => p.Add(c => c.ToolbarContent, "<button id=\"borrar\">Borrar</button>"));

        Assert.Equal("Borrar", cut.Find(".p4b-email-list-toolbar #borrar").TextContent);
    }

    // -----------------------------------------------------------------------------------------------------
    // Link, button or nothing
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithItemHref_RendersWorkingLinks()
    {
        var cut = Renderizar(p => p.Add(c => c.ItemHref, c => $"/correo/{c.Id}"));

        var enlaces = cut.FindAll("a.p4b-email-link");
        Assert.Equal(3, enlaces.Count);
        Assert.Equal("/correo/1", enlaces[0].GetAttribute("href"));
        Assert.Empty(cut.FindAll("button.p4b-email-link"));
    }

    [Fact]
    public void Click_WithItemHrefAndOnItemClick_LinkWinsOverButtonAndNotifiesClick()
    {
        var clics = new List<Correo>();
        var cut = Renderizar(p => p
            .Add(c => c.ItemHref, c => $"/correo/{c.Id}")
            .Add(c => c.OnItemClick, (Correo c) => clics.Add(c)));

        cut.FindAll("a.p4b-email-link")[1].Click();

        Assert.Empty(cut.FindAll("button.p4b-email-link"));
        Assert.Equal([Correos[1]], clics);
    }

    [Fact]
    public void Click_WithOnItemClickWithoutHref_RendersButtonsThatInvokeEvent()
    {
        var clics = new List<Correo>();
        var cut = Renderizar(p => p.Add(c => c.OnItemClick, (Correo c) => clics.Add(c)));

        var botones = cut.FindAll("button.p4b-email-link");
        Assert.Equal(3, botones.Count);
        Assert.Equal("button", botones[0].GetAttribute("type"));
        botones[2].Click();

        Assert.Equal([Correos[2]], clics);
    }

    [Fact]
    public void Render_WithoutHrefOrOnItemClick_RendersNonInteractiveDiv()
    {
        var cut = Renderizar();

        var enlaces = cut.FindAll(".p4b-email-link");
        Assert.Equal(3, enlaces.Count);
        Assert.All(enlaces, e => Assert.Equal("div", e.LocalName));
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_DisablesControlsWithEventsAndKeepsLinks()
    {
        UsarStaticSsr();

        var cut = Renderizar(p => p
            .Add(c => c.Selectable, true)
            .Add(c => c.ItemStarred, c => c.Destacado)
            .Add(c => c.OnStarredChanged, (EmailStarredChangedEventArgs<Correo> _) => { })
            .Add(c => c.ItemHref, c => $"/correo/{c.Id}"));

        Assert.All(cut.FindAll("input[type=checkbox]"), e => Assert.True(e.HasAttribute("disabled")));
        Assert.All(cut.FindAll(".p4b-email-star"), e => Assert.True(e.HasAttribute("disabled")));
        var enlaces = cut.FindAll("a.p4b-email-link");
        Assert.Equal(3, enlaces.Count);
        Assert.All(enlaces, e => Assert.False(e.HasAttribute("disabled")));
    }

    [Fact]
    public void StaticSsr_RowButtonWithOnItemClick_IsDisabled()
    {
        UsarStaticSsr();

        var cut = Renderizar(p => p.Add(c => c.OnItemClick, (Correo _) => { }));

        Assert.All(cut.FindAll("button.p4b-email-link"), e => Assert.True(e.HasAttribute("disabled")));
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractiveAndNothingDisabled()
    {
        UsarPrerender();

        var cut = Renderizar(p => p
            .Add(c => c.Selectable, true)
            .Add(c => c.ItemStarred, c => c.Destacado)
            .Add(c => c.OnStarredChanged, (EmailStarredChangedEventArgs<Correo> _) => { })
            .Add(c => c.OnItemClick, (Correo _) => { })
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Empty(cut.FindAll("[disabled]"));
        Assert.Equal(3, cut.FindAll("button.p4b-email-link").Count);
        Assert.Empty(JSInterop.Invocations);
    }
}
