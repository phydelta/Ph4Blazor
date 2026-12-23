using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class ListGroupTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_IsUlWithLiItems()
    {
        var cut = Render<ListGroup>(p => p
            .AddChildContent<ListGroupItem>(i => i.AddChildContent("Uno"))
            .AddChildContent<ListGroupItem>(i => i.AddChildContent("Dos")));

        cut.MarkupMatches("""
            <ul class="list-group">
              <li class="list-group-item">Uno</li>
              <li class="list-group-item">Dos</li>
            </ul>
            """);
    }

    [Fact]
    public void Render_Numbered_IsOlListGroupNumbered()
    {
        var cut = Render<ListGroup>(p => p.Add(l => l.Numbered, true));

        Assert.Equal("ol", cut.Find(".list-group").LocalName);
        cut.Find("ol").ShouldHaveClasses("list-group", "list-group-numbered");
    }

    [Fact]
    public void Render_Actionable_IsDivAndItemsWithoutActionAreDivs()
    {
        var cut = Render<ListGroup>(p => p
            .Add(l => l.Actionable, true)
            .AddChildContent<ListGroupItem>(i => i.Add(x => x.Href, "/uno").AddChildContent("Uno"))
            .AddChildContent<ListGroupItem>(i => i.AddChildContent("Texto")));

        cut.MarkupMatches("""
            <div class="list-group">
              <a class="list-group-item list-group-item-action" href="/uno">Uno</a>
              <div class="list-group-item">Texto</div>
            </div>
            """);
    }

    [Theory]
    [InlineData(Breakpoint.ExtraSmall, "list-group-horizontal")]
    [InlineData(Breakpoint.Medium, "list-group-horizontal-md")]
    [InlineData(Breakpoint.ExtraLarge2, "list-group-horizontal-xxl")]
    public void Render_Horizontal_AddsClassByBreakpoint(Breakpoint punto, string clase)
    {
        var cut = Render<ListGroup>(p => p.Add(l => l.Horizontal, punto));

        cut.Find("ul").ShouldHaveClasses("list-group", clase);
    }

    [Fact]
    public void Render_FlushWithClassAndAttributes_CombinesWithoutDuplicates()
    {
        var cut = Render<ListGroup>(p => p
            .Add(l => l.Flush, true)
            .Add(l => l.Class, "list-group mb-3")
            .AddUnmatched("aria-label", "Opciones"));

        cut.Find("ul").ShouldHaveClasses("list-group", "list-group-flush", "mb-3").ShouldHaveNoDuplicateClasses()
            .ShouldHaveAria("label", "Opciones");
    }

    [Fact]
    public void Item_WithHref_IsActionLink()
    {
        var cut = Render<ListGroupItem>(p => p.Add(i => i.Href, "/mensajes").AddChildContent("Mensajes"));

        var a = cut.Find("a");
        a.ShouldHaveClasses("list-group-item", "list-group-item-action");
        Assert.Equal("/mensajes", a.GetAttribute("href"));
    }

    [Fact]
    public void Item_ActiveWithHref_HasActiveAndAriaCurrent()
    {
        var cut = Render<ListGroupItem>(p => p.Add(i => i.Href, "/").Add(i => i.Active, true));

        cut.Find("a").ShouldHaveClasses("active").ShouldHaveAria("current", "true");
    }

    [Fact]
    public void Item_DisabledLink_LosesHrefAndLeavesTabOrder()
    {
        var cut = Render<ListGroupItem>(p => p.Add(i => i.Href, "/paginas").Add(i => i.Disabled, true));

        var a = cut.Find("a");
        a.ShouldHaveClasses("disabled").ShouldHaveAria("disabled", "true");
        Assert.False(a.HasAttribute("href"));
        Assert.Equal("-1", a.GetAttribute("tabindex"));
    }

    [Fact]
    public void Item_WithOnClick_IsButtonThatNotifiesClick()
    {
        var pulsado = 0;
        var cut = Render<ListGroupItem>(p => p
            .Add(i => i.OnClick, (MouseEventArgs _) => pulsado++)
            .AddChildContent("Pulsar"));

        var boton = cut.Find("button");
        Assert.Equal("button", boton.GetAttribute("type"));
        boton.ShouldHaveClasses("list-group-item", "list-group-item-action");
        boton.Click();

        Assert.Equal(1, pulsado);
    }

    [Fact]
    public void Item_DisabledButton_UsesDisabledAttribute()
    {
        var cut = Render<ListGroupItem>(p => p
            .Add(i => i.OnClick, (MouseEventArgs _) => { })
            .Add(i => i.Disabled, true));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void Item_WithColor_AddsListGroupItemColor()
    {
        var cut = Render<ListGroupItem>(p => p.Add(i => i.Color, Color.Warning).Add(i => i.Class, "py-3"));

        cut.Find("li").ShouldHaveClasses("list-group-item", "list-group-item-warning", "py-3")
            .ShouldNotHaveClasses("list-group-item-action");
    }

    [Fact]
    public void Item_WithoutAction_HasNoAriaCurrentOrAriaDisabled()
    {
        var cut = Render<ListGroupItem>(p => p.AddChildContent("Texto"));

        cut.Find("li").ShouldNotHaveAria("current").ShouldNotHaveAria("disabled");
    }

    [Fact]
    public void Item_OwnAttributes_TakePrecedenceOverExtra()
    {
        var cut = Render<ListGroupItem>(p => p
            .Add(i => i.OnClick, (MouseEventArgs _) => { })
            .AddUnmatched("type", "submit")
            .AddUnmatched("data-id", "7"));

        var boton = cut.Find("button");
        Assert.Equal("button", boton.GetAttribute("type"));
        Assert.Equal("7", boton.GetAttribute("data-id"));
    }
}
