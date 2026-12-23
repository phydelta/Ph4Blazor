namespace Phydelta.Ph4Blazor.Tests.Components;

public class AvatarTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithImage_IsMediumRoundAvatar()
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Src, "/img/30.webp").Add(a => a.Alt, "Ana"));

        cut.MarkupMatches("""
            <div class="avatar avatar-m">
              <img src="/img/30.webp" alt="Ana" class="rounded-circle" />
            </div>
            """);
    }

    [Fact]
    public void Render_ImageWithoutAlt_UsesNameOrEmptyAlt()
    {
        var conNombre = Render<Avatar>(p => p.Add(a => a.Src, "/a.webp").Add(a => a.Name, "Ana López"));
        var sinNombre = Render<Avatar>(p => p.Add(a => a.Src, "/a.webp"));

        Assert.Equal("Ana López", conNombre.Find("img").GetAttribute("alt"));
        Assert.Equal(string.Empty, sinNombre.Find("img").GetAttribute("alt"));
    }

    [Theory]
    [InlineData(AvatarSize.Small, "avatar-s")]
    [InlineData(AvatarSize.ExtraLarge, "avatar-xl")]
    [InlineData(AvatarSize.ExtraLarge2, "avatar-2xl")]
    [InlineData(AvatarSize.ExtraLarge5, "avatar-5xl")]
    public void Render_WithSize_AddsSizeClass(AvatarSize tamano, string clase)
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Size, tamano).Add(a => a.Src, "/a.webp"));

        cut.Find(".avatar").ShouldHaveClasses("avatar", clase).ShouldNotHaveClasses("avatar-m");
    }

    [Theory]
    [InlineData(AvatarShape.Rounded, "rounded-soft")]
    [InlineData(AvatarShape.Square, "rounded-none")]
    public void Render_WithShape_AppliesShapeToImage(AvatarShape forma, string clase)
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Src, "/a.webp").Add(a => a.Shape, forma));

        cut.Find("img").ShouldHaveClasses(clase).ShouldNotHaveClasses("rounded-circle");
    }

    [Fact]
    public void Render_WithName_ShowsInitialsWithAccessibleName()
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Name, "Ana María López").Add(a => a.Size, AvatarSize.ExtraLarge));

        var nombre = cut.Find(".avatar-name");
        nombre.ShouldHaveClasses("avatar-name", "rounded-circle").ShouldHaveRole("img").ShouldHaveAria("label", "Ana María López");
        var iniciales = nombre.QuerySelector("span")!;
        Assert.Equal("AL", iniciales.TextContent);
        Assert.Equal("true", iniciales.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Render_WithInitials_UsesGivenInitials()
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Name, "Ana López").Add(a => a.Initials, "A"));

        Assert.Equal("A", cut.Find(".avatar-name span").TextContent);
    }

    [Theory]
    [InlineData("Asif", "A")]
    [InlineData("ana lópez", "AL")]
    [InlineData("  Juan   Carlos  Pérez ", "JP")]
    [InlineData("jean-luc", "JL")]
    [InlineData("¡Hola!", "H")]
    [InlineData("!!", "")]
    public void GetInitials_Name_ReturnsFirstAndLastInitial(string nombre, string esperado)
    {
        Assert.Equal(esperado, Avatar.GetInitials(nombre));
    }

    [Fact]
    public void Render_WithText_ShowsReadableText()
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Text, "+2"));

        var nombre = cut.Find(".avatar-name");
        Assert.False(nombre.HasAttribute("role"));
        Assert.Equal("+2", nombre.TextContent.Trim());
    }

    [Fact]
    public void Render_WithEmoji_UsesEmojiAvatarWithRoleImg()
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Emoji, "🎁").Add(a => a.Alt, "Regalo"));

        cut.Find(".avatar-emoji").ShouldHaveClasses("avatar-emoji", "rounded-circle");
        cut.Find(".avatar-emoji span").ShouldHaveRole("img").ShouldHaveAria("label", "Regalo");
    }

    [Fact]
    public void Render_WithChildContent_ShowsInsideAvatarName()
    {
        var cut = Render<Avatar>(p => p.AddChildContent("<svg class=\"icono\"></svg>"));

        Assert.NotNull(cut.Find(".avatar-name span svg.icono"));
    }

    [Fact]
    public void Render_ImageTakesPriorityOverName()
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Src, "/a.webp").Add(a => a.Name, "Ana"));

        Assert.Empty(cut.FindAll(".avatar-name"));
        Assert.Single(cut.FindAll("img"));
    }

    [Theory]
    [InlineData(AvatarStatus.Online, "status-online", "En línea")]
    [InlineData(AvatarStatus.Offline, "status-offline", "Desconectado")]
    [InlineData(AvatarStatus.Away, "status-away", "Ausente")]
    [InlineData(AvatarStatus.DoNotDisturb, "status-do-not-disturb", "No molestar")]
    public void Render_WithStatus_AddsClassAndHiddenText(AvatarStatus estado, string clase, string texto)
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Src, "/a.webp").Add(a => a.Status, estado));

        cut.Find(".avatar").ShouldHaveClasses(clase);
        Assert.Equal(texto, cut.Find(".visually-hidden").TextContent);
    }

    [Fact]
    public void Render_StatusWithEmptyStatusLabel_DoesNotAnnounceStatus()
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Status, AvatarStatus.Online).Add(a => a.StatusLabel, ""));

        cut.Find(".avatar").ShouldHaveClasses("status-online");
        Assert.Empty(cut.FindAll(".visually-hidden"));
    }

    [Fact]
    public void Render_WithoutStatus_NoHiddenText()
    {
        var cut = Render<Avatar>(p => p.Add(a => a.Src, "/a.webp"));

        Assert.Empty(cut.FindAll(".visually-hidden"));
        Assert.DoesNotContain(cut.Find(".avatar").ClassList, c => c.StartsWith("status-", StringComparison.Ordinal));
    }

    [Fact]
    public void Render_WithBorderClassAndAttributes_MergesWithoutDuplicates()
    {
        var cut = Render<Avatar>(p => p
            .Add(a => a.Bordered, true)
            .Add(a => a.Class, "avatar me-4")
            .Add(a => a.Style, "z-index: 2")
            .AddUnmatched("title", "Ana"));

        var avatar = cut.Find("div");
        avatar.ShouldHaveClasses("avatar", "avatar-m", "avatar-bordered", "me-4").ShouldHaveNoDuplicateClasses();
        Assert.Equal("z-index: 2", avatar.GetAttribute("style"));
        Assert.Equal("Ana", avatar.GetAttribute("title"));
    }

    [Fact]
    public void Group_Default_IsGroupWithRoleGroup()
    {
        var cut = Render<AvatarGroup>(p => p
            .Add(g => g.Dense, true)
            .AddUnmatched("aria-label", "Equipo")
            .AddChildContent<Avatar>(a => a.Add(x => x.Src, "/1.webp"))
            .AddChildContent<Avatar>(a => a.Add(x => x.Src, "/2.webp")));

        cut.Find(".avatar-group").ShouldHaveClasses("avatar-group", "avatar-group-dense").ShouldHaveRole("group")
            .ShouldHaveAria("label", "Equipo");
        Assert.Equal(2, cut.FindAll(".avatar").Count);
    }

    [Fact]
    public void Group_WithSize_AppliesToAvatarsWithoutOwnSize()
    {
        var cut = Render<AvatarGroup>(p => p
            .Add(g => g.Size, AvatarSize.ExtraLarge3)
            .AddChildContent<Avatar>(a => a.Add(x => x.Src, "/1.webp"))
            .AddChildContent<Avatar>(a => a.Add(x => x.Src, "/2.webp").Add(x => x.Size, AvatarSize.Small)));

        var avatares = cut.FindAll(".avatar");
        avatares[0].ShouldHaveClasses("avatar-3xl");
        avatares[1].ShouldHaveClasses("avatar-s").ShouldNotHaveClasses("avatar-3xl");
    }

    [Fact]
    public void Group_WithMoreCount_AddsAccessibleMoreAvatar()
    {
        var cut = Render<AvatarGroup>(p => p
            .Add(g => g.Size, AvatarSize.Large)
            .Add(g => g.MoreCount, 3)
            .AddChildContent<Avatar>(a => a.Add(x => x.Src, "/1.webp")));

        var ultimo = cut.FindAll(".avatar")[^1];
        ultimo.ShouldHaveClasses("avatar-l");
        var nombre = ultimo.QuerySelector(".avatar-name")!;
        Assert.Equal("+3", nombre.TextContent.Trim());
        nombre.ShouldHaveRole("img").ShouldHaveAria("label", "3 más");
    }

    [Fact]
    public void Group_WithoutMoreCount_NoCounter()
    {
        var cut = Render<AvatarGroup>(p => p.AddChildContent<Avatar>(a => a.Add(x => x.Src, "/1.webp")));

        Assert.Empty(cut.FindAll(".avatar-name"));
    }
}
