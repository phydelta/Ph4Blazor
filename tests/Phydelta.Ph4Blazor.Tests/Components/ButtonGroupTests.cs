namespace Phydelta.Ph4Blazor.Tests.Components;

public class ButtonGroupTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersGroupWithRoleGroupAndContent()
    {
        var cut = Render<ButtonGroup>(p => p.Add(c => c.AriaLabel, "Ejemplo básico")
            .AddChildContent("<button>Izquierda</button><button>Derecha</button>"));

        var grupo = cut.Find("div").ShouldHaveRole("group").ShouldHaveAria("label", "Ejemplo básico");
        Assert.Equal("btn-group", grupo.GetAttribute("class"));
        Assert.Equal(2, grupo.QuerySelectorAll("button").Length);
    }

    [Theory]
    [InlineData(Size.Large, false, "btn-group btn-group-lg")]
    [InlineData(Size.Small, false, "btn-group btn-group-sm")]
    [InlineData(Size.Medium, true, "btn-group-vertical")]
    public void Render_SizeAndVertical_UsesProviderClasses(Size tamano, bool vertical, string esperado)
    {
        var cut = Render<ButtonGroup>(p => p.Add(c => c.Size, tamano).Add(c => c.Vertical, vertical));

        Assert.Equal(esperado, cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithoutAriaLabel_EmitsNoAriaLabel()
    {
        var cut = Render<ButtonGroup>();

        cut.Find("div").ShouldNotHaveAria("label");
    }

    [Fact]
    public void Render_AriaLabelInAdditionalAttributes_KeepsIt()
    {
        var cut = Render<ButtonGroup>(p => p.AddUnmatched("aria-label", "Del consumidor"));

        cut.Find("div").ShouldHaveAria("label", "Del consumidor");
    }

    [Fact]
    public void Render_WithAdditionalClass_MergesClassesWithoutReplacing()
    {
        var cut = Render<ButtonGroup>(p => p.Add(c => c.Class, "me-2 btn-group").Add(c => c.Size, Size.Small));

        cut.Find("div").ShouldHaveClasses("btn-group", "btn-group-sm", "me-2").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_RoleInAdditionalAttributes_ComponentRoleWins()
    {
        var cut = Render<ButtonGroup>(p => p.AddUnmatched("role", "toolbar").AddUnmatched("data-prueba", "1"));

        var grupo = cut.Find("div").ShouldHaveRole("group");
        Assert.Equal("1", grupo.GetAttribute("data-prueba"));
    }
}

public class ButtonToolbarTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersToolbarWithRoleToolbar()
    {
        var cut = Render<ButtonToolbar>(p => p.Add(c => c.AriaLabel, "Barra con grupos")
            .AddChildContent("<div class=\"btn-group\"></div>"));

        var barra = cut.Find("div").ShouldHaveRole("toolbar").ShouldHaveAria("label", "Barra con grupos");
        Assert.Equal("btn-toolbar", barra.GetAttribute("class"));
        Assert.Single(barra.QuerySelectorAll(".btn-group"));
    }

    [Fact]
    public void Render_WithClassAndStyle_Merges()
    {
        var cut = Render<ButtonToolbar>(p => p.Add(c => c.Class, "justify-content-between").Add(c => c.Style, "gap: 1rem"));

        var barra = cut.Find("div").ShouldHaveClasses("btn-toolbar", "justify-content-between").ShouldHaveNoDuplicateClasses();
        Assert.Equal("gap: 1rem", barra.GetAttribute("style"));
    }

    [Fact]
    public void Render_NestedWithGroups_KeepsRoleOfEachLevel()
    {
        var cut = Render<ButtonToolbar>(p => p.AddChildContent<ButtonGroup>(g => g.Add(c => c.AriaLabel, "Primer grupo")));

        cut.Find("[role=toolbar] > [role=group]").ShouldHaveAria("label", "Primer grupo");
    }
}
