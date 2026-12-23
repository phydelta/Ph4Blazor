namespace Phydelta.Ph4Blazor.Tests.Components;

public class LockScreenFormTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithUserAndAvatar_GreetingDecorativeAvatarAndPassword()
    {
        var cut = Render<LockScreenForm>(p => p
            .Add(x => x.UserName, "Juan Pérez")
            .Add(x => x.AvatarSrc, "img/30.webp"));

        var avatar = cut.Find("div.avatar");
        avatar.ShouldHaveClasses("avatar-4xl", "mb-4");
        Assert.Equal("", avatar.QuerySelector("img")!.GetAttribute("alt"));
        var titulo = cut.Find("h1");
        Assert.Equal("Hola", titulo.QuerySelector("span.fw-normal")!.TextContent.Trim());
        Assert.Contains("Juan Pérez", titulo.TextContent, StringComparison.Ordinal);
        Assert.Equal("Escribe tu contraseña para volver a entrar", cut.Find("p.text-body-tertiary").TextContent);
        var clave = cut.Find("#lock-screen-password");
        Assert.Equal("Input.Password", clave.GetAttribute("name"));
        Assert.True(clave.HasAttribute("autofocus"));
        Assert.Equal("Desbloquear", cut.Find("button[type=submit]").TextContent);
    }

    [Fact]
    public void Render_WithoutUser_TitleWithoutAvatar()
    {
        var cut = Render<LockScreenForm>(p => p.Add(x => x.Greeting, ""));

        Assert.Empty(cut.FindAll(".avatar"));
        Assert.Equal("Sesión bloqueada", cut.Find("h1").TextContent.Trim());
    }

    [Fact]
    public void Render_UserWithoutImage_AvatarWithInitials()
    {
        var cut = Render<LockScreenForm>(p => p.Add(x => x.UserName, "Juan Pérez"));

        Assert.Equal("JP", cut.Find(".avatar [aria-hidden=true]").TextContent);
    }

    [Fact]
    public void Render_WithOwnAvatarAndHeader_UsesThem()
    {
        var cut = Render<LockScreenForm>(p => p.Add(x => x.Avatar, "<span id=\"mio\"></span>"));
        Assert.NotNull(cut.Find("#mio"));

        cut.Render(p => p.Add(x => x.HeaderContent, "<h1 id=\"cabecera\">Otra</h1>"));
        Assert.NotNull(cut.Find("#cabecera"));
        Assert.Empty(cut.FindAll("#mio"));
    }

    [Fact]
    public void Submit_WithPassword_CallsOnValidSubmit()
    {
        LockScreenModel? recibido = null;
        var cut = Render<LockScreenForm>(p => p.Add(x => x.OnValidSubmit, (LockScreenModel m) => recibido = m));

        cut.Find("#lock-screen-password").Change("clave");
        cut.Find("form").Submit();

        Assert.Equal("clave", recibido?.Password);
    }
}
