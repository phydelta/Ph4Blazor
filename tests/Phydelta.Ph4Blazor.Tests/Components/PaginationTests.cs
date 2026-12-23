using AngleSharp.Dom;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class PaginationTests : Ph4BlazorTestContext
{
    // Visible text of each item: number, "…" or the control's label.
    private static string[] Elementos(IRenderedComponent<Pagination> cut) =>
        cut.FindAll("li").Select(li => li.QuerySelector(".page-link") is { } l
            ? l.TextContent.Trim() is { Length: > 0 } texto ? texto : l.GetAttribute("aria-label") ?? "?"
            : "?").ToArray();

    private static IElement Pagina(IRenderedComponent<Pagination> cut, int numero) =>
        cut.FindAll(".page-link").Single(l => l.TextContent.Trim() == numero.ToString(System.Globalization.CultureInfo.InvariantCulture));

    [Fact]
    public void Render_FewPages_ShowsAllWithPreviousAndNext()
    {
        var cut = Render<Pagination>(p => p.Add(x => x.TotalPages, 5).Add(x => x.CurrentPage, 4));

        Assert.Equal(["Página anterior", "1", "2", "3", "4", "5", "Página siguiente"], Elementos(cut));
        var nav = cut.Find("nav").ShouldHaveAria("label", "Paginación");
        Assert.NotNull(nav.QuerySelector("ul.pagination"));
    }

    [Fact]
    public void Render_CurrentPage_HasActiveAndAriaCurrentPage()
    {
        var cut = Render<Pagination>(p => p.Add(x => x.TotalPages, 5).Add(x => x.CurrentPage, 4));

        var actual = Pagina(cut, 4);
        actual.ShouldHaveAria("current", "page").ShouldHaveAria("label", "Página 4");
        actual.ParentElement!.ShouldHaveClasses("page-item", "active");
        Assert.Single(cut.FindAll("[aria-current]"));
    }

    [Theory]
    [InlineData(1, new[] { "1", "2", "3", "4", "5", "…", "20" })]
    [InlineData(4, new[] { "1", "2", "3", "4", "5", "…", "20" })]
    [InlineData(10, new[] { "1", "…", "9", "10", "11", "…", "20" })]
    [InlineData(17, new[] { "1", "…", "16", "17", "18", "19", "20" })]
    [InlineData(20, new[] { "1", "…", "16", "17", "18", "19", "20" })]
    public void Render_ManyPages_ShowsWindowWithEllipsis(int actual, string[] esperado)
    {
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 20)
            .Add(x => x.CurrentPage, actual)
            .Add(x => x.ShowPreviousNext, false));

        Assert.Equal(esperado, Elementos(cut));
    }

    [Fact]
    public void Render_Ellipsis_IsDisabledAndHiddenFromScreenReaders()
    {
        var cut = Render<Pagination>(p => p.Add(x => x.TotalPages, 20).Add(x => x.CurrentPage, 10));

        var elipsis = cut.FindAll("li").Where(li => li.TextContent.Trim() == "…").ToList();
        Assert.Equal(2, elipsis.Count);
        Assert.All(elipsis, li =>
        {
            li.ShouldHaveClasses("page-item", "disabled");
            Assert.Equal("true", li.GetAttribute("aria-hidden"));
        });
    }

    [Fact]
    public void Render_FirstPage_DisablesFirstAndPrevious()
    {
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 10)
            .Add(x => x.CurrentPage, 1)
            .Add(x => x.ShowFirstLast, true));

        Assert.True(cut.Find("[aria-label='Primera página']").HasAttribute("disabled"));
        Assert.True(cut.Find("[aria-label='Página anterior']").HasAttribute("disabled"));
        Assert.False(cut.Find("[aria-label='Página siguiente']").HasAttribute("disabled"));
        Assert.False(cut.Find("[aria-label='Última página']").HasAttribute("disabled"));
        cut.Find("[aria-label='Primera página']").ParentElement!.ShouldHaveClasses("page-item", "disabled");
    }

    [Fact]
    public void Render_Buttons_AreTypeButton()
    {
        var cut = Render<Pagination>(p => p.Add(x => x.TotalPages, 3));

        Assert.All(cut.FindAll("button"), b => Assert.Equal("button", b.GetAttribute("type")));
        Assert.Empty(cut.FindAll("a"));
    }

    [Fact]
    public void Click_OnPage_NotifiesChosenPage()
    {
        int? elegida = null;
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 5)
            .Add(x => x.CurrentPage, 2)
            .Add(x => x.CurrentPageChanged, (int pagina) => elegida = pagina));

        Pagina(cut, 5).Click();

        Assert.Equal(5, elegida);
    }

    [Fact]
    public void Click_PreviousAndNext_NotifyNeighbourPage()
    {
        var elegidas = new List<int>();
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 5)
            .Add(x => x.CurrentPage, 3)
            .Add(x => x.CurrentPageChanged, (int pagina) => elegidas.Add(pagina)));

        cut.Find("[aria-label='Página anterior']").Click();
        cut.Find("[aria-label='Página siguiente']").Click();

        Assert.Equal([2, 4], elegidas);
    }

    [Fact]
    public void Click_OnCurrentPage_DoesNotNotify()
    {
        var notificado = false;
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 5)
            .Add(x => x.CurrentPage, 3)
            .Add(x => x.CurrentPageChanged, (int _) => notificado = true));

        Pagina(cut, 3).Click();

        Assert.False(notificado);
    }

    [Fact]
    public void Bind_CurrentPage_UpdatesActivePageWhenParameterChanges()
    {
        var actual = 1;
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 5)
            .Add(x => x.CurrentPage, actual)
            .Add(x => x.CurrentPageChanged, (int pagina) => actual = pagina));

        Pagina(cut, 3).Click();
        cut.Render(p => p.Add(x => x.CurrentPage, actual));

        Pagina(cut, 3).ShouldHaveAria("current", "page");
        Pagina(cut, 1).ShouldNotHaveAria("current");
    }

    [Fact]
    public void Render_LinksMode_GeneratesLinksWithPageHref()
    {
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 3)
            .Add(x => x.CurrentPage, 1)
            .Add(x => x.PageHref, n => $"/lista?pagina={n}"));

        Assert.Empty(cut.FindAll("button"));
        Assert.Equal("/lista?pagina=2", Pagina(cut, 2).GetAttribute("href"));
        Assert.Equal("/lista?pagina=2", cut.Find("[aria-label='Página siguiente']").GetAttribute("href"));
        Pagina(cut, 1).ShouldHaveAria("current", "page");
    }

    [Fact]
    public void Render_LinksModeDisabledControl_NoHrefWithAriaDisabledAndOutOfTabOrder()
    {
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 3)
            .Add(x => x.CurrentPage, 1)
            .Add(x => x.PageHref, n => $"?p={n}"));

        var anterior = cut.Find("[aria-label='Página anterior']");
        Assert.Equal("a", anterior.LocalName);
        Assert.False(anterior.HasAttribute("href"));
        anterior.ShouldHaveAria("disabled", "true");
        Assert.Equal("-1", anterior.GetAttribute("tabindex"));
    }

    [Theory]
    [InlineData(Size.Small, Alignment.Center, "pagination-sm", "justify-content-center")]
    [InlineData(Size.Large, Alignment.End, "pagination-lg", "justify-content-end")]
    public void Render_SizeAndAlignment_AddTheirClassesToList(Size tamano, Alignment alineacion, string claseTamano, string claseAlineacion)
    {
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 3)
            .Add(x => x.Size, tamano)
            .Add(x => x.Alignment, alineacion)
            .Add(x => x.ListClass, "mb-0"));

        cut.Find("ul").ShouldHaveClasses("pagination", claseTamano, claseAlineacion, "mb-0").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithClassAndAttributes_GoToNav()
    {
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 3)
            .Add(x => x.Class, "mt-3")
            .Add(x => x.AriaLabel, "Resultados")
            .AddUnmatched("data-prueba", "x"));

        var nav = cut.Find("nav");
        nav.ShouldHaveClasses("mt-3").ShouldHaveAria("label", "Resultados");
        Assert.Equal("x", nav.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_WithoutPages_RendersNothing()
    {
        var cut = Render<Pagination>(p => p.Add(x => x.TotalPages, 0));

        Assert.Empty(cut.Markup.Trim());
    }

    [Fact]
    public void Render_PageOutOfRange_MarksLast()
    {
        var cut = Render<Pagination>(p => p.Add(x => x.TotalPages, 3).Add(x => x.CurrentPage, 9));

        Pagina(cut, 3).ShouldHaveAria("current", "page");
        Assert.True(cut.Find("[aria-label='Página siguiente']").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_CustomContent_ReplacesChevrons()
    {
        var cut = Render<Pagination>(p => p
            .Add(x => x.TotalPages, 3)
            .Add(x => x.PreviousContent, "Anterior")
            .Add(x => x.NextContent, "Siguiente")
            .Add(x => x.PageLabel, (Func<int, string>?)null));

        Assert.Equal("Anterior", cut.Find("[aria-label='Página anterior']").TextContent);
        Assert.False(Pagina(cut, 1).HasAttribute("aria-label"));
    }

    [Theory]
    [InlineData(1, 7, 1, 1, new[] { 1, 2, 3, 4, 5, 6, 7 })]
    [InlineData(1, 8, 1, 1, new[] { 1, 2, 3, 4, 5, 0, 8 })]
    [InlineData(5, 10, 0, 1, new[] { 0, 4, 5, 6, 0 })]
    [InlineData(6, 12, 2, 0, new[] { 1, 2, 0, 6, 0, 11, 12 })]
    [InlineData(1, 1, 1, 1, new[] { 1 })]
    public void PaginationWindow_Calculate_ReturnsPagesAndEllipsis(int actual, int total, int extremos, int vecinas, int[] esperado)
    {
        var resultado = PaginationWindow.Calculate(actual, total, extremos, vecinas).Select(p => p ?? 0).ToArray();

        Assert.Equal(esperado, resultado);
    }
}
