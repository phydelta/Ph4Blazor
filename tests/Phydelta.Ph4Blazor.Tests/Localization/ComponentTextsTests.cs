using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Tests.Components;

namespace Phydelta.Ph4Blazor.Tests.Localization;

/// <summary>
/// Internal texts of the components in Spanish and English (#74): all the close buttons and at least one
/// component of each family. Without text parameters, each component uses the text of its culture.
/// </summary>
/// <remarks>
/// Most are rendered in <b>prerender</b> (same markup as interactive and without JS); those that only paint the
/// text with the dialog open (Lightbox, shortcut help) are opened with the simulated JS, as in their own tests.
/// </remarks>
public class ComponentTextsTests : Ph4BlazorTestContext
{
    private IRenderedComponent<TComponent> Prerender<TComponent>(
        Action<ComponentParameterCollectionBuilder<TComponent>>? parametros = null)
        where TComponent : IComponent
    {
        UsarPrerender();
        return Render<TComponent>(p =>
        {
            p.SetAssignedRenderMode(RenderMode.InteractiveServer);
            parametros?.Invoke(p);
        });
    }

    // -----------------------------------------------------------------------------------------------------
    // Close buttons
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("es-ES", "Cerrar")]
    [InlineData("en-US", "Close")]
    public void CloseButton_WithoutAriaLabel_UsesCultureText(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<CloseButton>();

        cut.Find("button").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar")]
    [InlineData("en-US", "Close")]
    public void Alert_Dismissible_CrossWithCultureText(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<Alert>(p => p.Add(x => x.Dismissible, true).AddChildContent("Aviso"));

        cut.Find(".btn-close").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar")]
    [InlineData("en-US", "Close")]
    public void ModalHeader_Cross_WithCultureText(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<ModalDePrueba>(p => p.Add(c => c.Visible, true));

        cut.Find(".modal-header button.btn-close").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar")]
    [InlineData("en-US", "Close")]
    public void ModalHeader_CloseLinkInStaticSsr_WithCultureText(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);
        UsarStaticSsr();

        var cut = Render<ModalDePrueba>(p => p.Add(c => c.Visible, true).Add(c => c.CloseHref, "/"));

        cut.Find(".modal-header a").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar")]
    [InlineData("en-US", "Close")]
    public void OffcanvasHeader_Cross_WithCultureText(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<OffcanvasDePrueba>(p => p.Add(c => c.Visible, true));

        cut.Find(".offcanvas-header button.btn-close").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar")]
    [InlineData("en-US", "Close")]
    public void OffcanvasHeader_CloseLinkInStaticSsr_WithCultureText(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);
        UsarStaticSsr();

        var cut = Render<OffcanvasDePrueba>(p => p.Add(c => c.Visible, true).Add(c => c.CloseHref, "/"));

        cut.Find(".offcanvas-header a").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar")]
    [InlineData("en-US", "Close")]
    public void Toast_Cross_WithCultureText(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<ToastDePrueba>(p => p.Add(c => c.Visible, true));

        cut.Find(".btn-close").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar", "Galería: 2 / 3", "Galería", "2 de 3", "Anterior", "Siguiente")]
    [InlineData("en-US", "Close", "Gallery: 2 / 3", "Gallery", "2 of 3", "Previous", "Next")]
    public void Lightbox_Open_CultureTexts(
        string cultura, string cerrar, string titulo, string carrusel, string diapositiva, string anterior, string siguiente)
    {
        using var _ = new CulturaDePrueba(cultura);
        CarruselJs.Configurar(SuperposicionJs.Configurar(JSInterop));
        var cut = Render<LightboxDePrueba>();

        cut.FindAll("[data-prueba=galeria] a")[1].Click();

        cut.Find(".modal-header .btn-close").ShouldHaveAria("label", cerrar);
        Assert.Equal(titulo, cut.Find(".modal-title").TextContent);
        cut.Find(".modal .carousel").ShouldHaveAria("label", carrusel);
        cut.Find(".modal .carousel-item.active").ShouldHaveAria("label", diapositiva);
        Assert.Equal(anterior, cut.Find(".modal .carousel-control-prev .visually-hidden").TextContent);
        Assert.Equal(siguiente, cut.Find(".modal .carousel-control-next .visually-hidden").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "¿Seguro que quieres continuar?", "Cancelar", "Confirmar", "Escribe slug para confirmar.")]
    [InlineData("en-US", "Are you sure you want to continue?", "Cancel", "Confirm", "Type slug to confirm.")]
    public async Task ConfirmDialog_Open_CultureTexts(string cultura, string titulo, string cancelar, string confirmar, string etiqueta)
    {
        using var culturaDePrueba = new CulturaDePrueba(cultura);
        SuperposicionJs.Configurar(JSInterop);
        var cut = Render<ModalHost>();
        var servicio = Services.GetRequiredService<ConfirmService>();

        await cut.InvokeAsync(() => { _ = servicio.ConfirmAsync(new ConfirmOptions { RequireTypedText = "slug" }, Xunit.TestContext.Current.CancellationToken); });
        cut.WaitForElement(".modal.show");

        Assert.Equal(titulo, cut.Find(".modal-title").TextContent);
        Assert.Equal(cancelar, cut.Find("[id$='-cancel']").TextContent);
        Assert.Equal(confirmar, cut.Find("[id$='-confirm']").TextContent);
        Assert.Equal(etiqueta, cut.Find("label").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar", "Atajos de teclado", "Mostrar los atajos de teclado")]
    [InlineData("en-US", "Close", "Keyboard shortcuts", "Show keyboard shortcuts")]
    public async Task HotkeysHelp_Open_CultureTexts(string cultura, string cerrar, string titulo, string descripcion)
    {
        using var _ = new CulturaDePrueba(cultura);
        AtajosJs.Configurar(JSInterop);
        SuperposicionJs.Configurar(JSInterop);
        var cut = Render<HotkeysHelp>();
        var servicio = Services.GetRequiredService<HotkeyService>();

        var ayuda = Assert.Single(servicio.Registrations);
        await cut.InvokeAsync(() => servicio.OnHotkey(ayuda.Id));

        Assert.Equal(descripcion, ayuda.Description);
        Assert.Equal(titulo, cut.Find(".modal-title").TextContent);
        cut.Find(".modal-header .btn-close").ShouldHaveAria("label", cerrar);
    }

    [Theory]
    [InlineData("es-ES", "Cerrar", "Personalizar el tema", "Claro", "Restablecer")]
    [InlineData("en-US", "Close", "Theme customizer", "Light", "Reset")]
    public void SettingsPanel_Open_CultureTexts(string cultura, string cerrar, string titulo, string claro, string restablecer)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<SettingsPanel>(p => p.Add(x => x.Visible, true));

        cut.Find(".offcanvas-header button[aria-label]").ShouldHaveAria("label", cerrar);
        Assert.Equal(titulo, cut.Find(".offcanvas-title").TextContent.Trim());
        Assert.Equal(claro, cut.Find("[data-p4b-setting-section='color-scheme'] input[value='light']").ParentElement!.TextContent.Trim());
        Assert.Contains(restablecer, cut.Find("[data-p4b-theme-reset]").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void SettingsPanel_WithPartialLabels_MixesOwnWithLocalized()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Prerender<SettingsPanel>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Apariencia"));

        Assert.Equal("Apariencia", cut.Find(".offcanvas-title").TextContent.Trim());
        Assert.Contains("Reset", cut.Find("[data-p4b-theme-reset]").TextContent, StringComparison.Ordinal);
    }

    // -----------------------------------------------------------------------------------------------------
    // Navigation and content
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("es-ES", "Ruta de navegación")]
    [InlineData("en-US", "Breadcrumb")]
    public void Breadcrumb_AccessibleName_FromCulture(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<Breadcrumb>();

        cut.Find("nav").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "Paginación", "Página anterior", "Página 2", "Página siguiente")]
    [InlineData("en-US", "Pagination", "Previous page", "Page 2", "Next page")]
    public void Pagination_Labels_FromCulture(string cultura, string nav, string anterior, string pagina, string siguiente)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<Pagination>(p => p.Add(x => x.TotalPages, 3).Add(x => x.CurrentPage, 2));

        cut.Find("nav").ShouldHaveAria("label", nav);
        var etiquetas = cut.FindAll(".page-link").Select(b => b.GetAttribute("aria-label")).ToArray();
        Assert.Equal([anterior, pagina.Replace('2', '1'), pagina, pagina.Replace('2', '3'), siguiente], etiquetas);
    }

    [Theory]
    [InlineData("es-ES", "Carrusel", "carrusel", "diapositiva", "1 de 3", "Diapositiva 2", "Anterior", "Siguiente")]
    [InlineData("en-US", "Carousel", "carousel", "slide", "1 of 3", "Slide 2", "Previous", "Next")]
    public void Carousel_Texts_FromCulture(
        string cultura, string region, string rol, string rolDiapositiva, string diapositiva, string indicador, string anterior, string siguiente)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<CarruselDePrueba>(p => p.Add(c => c.AriaLabel, null));

        cut.Find(".carousel").ShouldHaveAria("label", region).ShouldHaveAria("roledescription", rol);
        cut.Find(".carousel-item").ShouldHaveAria("roledescription", rolDiapositiva).ShouldHaveAria("label", diapositiva);
        cut.FindAll(".carousel-indicators button")[1].ShouldHaveAria("label", indicador);
        Assert.Equal(anterior, cut.Find(".carousel-control-prev .visually-hidden").TextContent);
        Assert.Equal(siguiente, cut.Find(".carousel-control-next .visually-hidden").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Mostrar menú")]
    [InlineData("en-US", "Toggle dropdown")]
    public void DropdownToggle_Split_HiddenLabelFromCulture(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<Dropdown>(p => p.Add(c => c.Group, true)
            .AddChildContent<DropdownToggle>(t => t.Add(c => c.Split, true)));

        Assert.Equal(esperado, cut.Find("button > span.visually-hidden").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Cargando...")]
    [InlineData("en-US", "Loading...")]
    public void Spinner_HiddenText_FromCulture(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<Spinner>();

        Assert.Equal(esperado, cut.Find(".visually-hidden").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "En línea", "2 más")]
    [InlineData("en-US", "Online", "2 more")]
    public void Avatar_StatusAndMore_FromCulture(string cultura, string estado, string mas)
    {
        using var _ = new CulturaDePrueba(cultura);

        var avatar = Render<Avatar>(p => p.Add(x => x.Name, "Ana López").Add(x => x.Status, AvatarStatus.Online));
        var grupo = Render<AvatarGroup>(p => p.Add(x => x.MoreCount, 2));

        Assert.Equal(estado, avatar.Find(".visually-hidden").TextContent);
        Assert.Contains($"\"{mas}\"", grupo.Markup, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("es-ES", "Cambiar el tamaño de los paneles")]
    [InlineData("en-US", "Resize panels")]
    public void SplitPane_Separator_FromCulture(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<SplitPaneDePrueba>();

        cut.Find("[role=separator]").ShouldHaveAria("label", esperado);
    }

    // -----------------------------------------------------------------------------------------------------
    // Layout and top bar
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("es-ES", "Menú principal", "Vista contraída")]
    [InlineData("en-US", "Main menu", "Collapsed view")]
    public void NavbarVertical_Texts_FromCulture(string cultura, string nombre, string contraer)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<NavbarVertical>(p => p.Add(x => x.Menu, new NavMenu(new NavMenuSection([new NavMenuItem { Title = "Inicio", Href = "" }]))));

        cut.Find("nav").ShouldHaveAria("label", nombre);
        Assert.Equal(contraer, cut.Find(".navbar-vertical-footer-text").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Barra superior", "Mostrar u ocultar el menú")]
    [InlineData("en-US", "Top bar", "Toggle navigation")]
    public void NavbarTopAndNavbarToggler_Texts_FromCulture(string cultura, string barra, string toggler)
    {
        using var _ = new CulturaDePrueba(cultura);

        var top = Prerender<NavbarTop>();
        var boton = Prerender<NavbarToggler>();

        top.Find("nav").ShouldHaveAria("label", barra);
        boton.Find("button").ShouldHaveAria("label", toggler);
    }

    [Theory]
    [InlineData("es-ES", "Notificaciones", "Notificaciones (1 sin leer)", "Marcar todas como leídas", "Historial de notificaciones")]
    [InlineData("en-US", "Notifications", "Notifications (1 unread)", "Mark all as read", "Notification history")]
    public void NotificationDropdown_Texts_FromCulture(string cultura, string titulo, string campana, string todas, string historial)
    {
        using var _ = new CulturaDePrueba(cultura);
        NotificationItem[] avisos = [new() { Id = "1", Title = "Elena Castro", Message = "Hola" }];

        var cut = Prerender<NotificationDropdown>(p => p
            .Add(x => x.Items, avisos)
            .Add(x => x.HistoryHref, "/notificaciones")
            .Add(x => x.OnMarkAllAsRead, () => { }));

        Assert.Equal(titulo, cut.Find("h5").TextContent);
        cut.Find(".dropdown > .nav-link").ShouldHaveAria("label", campana);
        Assert.Equal(todas, cut.Find("h5 + button").TextContent);
        Assert.Equal(historial, cut.Find("a[href='/notificaciones']:not(.nav-link)").TextContent);
    }

    [Theory]
    [InlineData("es-ES")]
    [InlineData("en-US")]
    public void NotificationDropdown_WithTimestamp_FormatsTimeAndDateWithCulture(string cultura)
    {
        using var _ = new CulturaDePrueba(cultura);
        var momento = new DateTimeOffset(2021, 8, 7, 10, 41, 0, TimeSpan.FromHours(2));
        NotificationItem[] avisos = [new() { Id = "1", Title = "Elena Castro", Message = "Hola", Timestamp = momento }];

        var cut = Prerender<NotificationDropdown>(p => p.Add(x => x.Items, avisos));

        var hora = momento.ToString("t", CultureInfo.GetCultureInfo(cultura));
        var fecha = momento.ToString("D", CultureInfo.GetCultureInfo(cultura));
        Assert.Equal(hora, cut.Find("strong").TextContent);
        Assert.Equal($"{hora} {fecha}", cut.Find("strong").ParentElement!.TextContent.Trim());
        Assert.Contains(cultura == "es-ES" ? "agosto" : "August", fecha, StringComparison.Ordinal);
    }

    [Fact]
    public void NotificationDropdown_WithTimeAndDate_DoesNotReplaceThem()
    {
        using var _ = new CulturaDePrueba("en-US");
        NotificationItem[] avisos =
        [
            new() { Id = "1", Title = "Jane", Time = "ayer", Date = "7/8", Timestamp = DateTimeOffset.UnixEpoch },
        ];

        var cut = Prerender<NotificationDropdown>(p => p.Add(x => x.Items, avisos));

        Assert.Equal("ayer 7/8", cut.Find("strong").ParentElement!.TextContent.Trim());
    }

    [Theory]
    [InlineData("es-ES", "Buscar…", "Buscar")]
    [InlineData("en-US", "Search…", "Search")]
    public void SearchBox_Texts_FromCulture(string cultura, string ejemplo, string nombre)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<SearchBox<string>>(p => p
            .Add(x => x.Search, (q, ct) => Task.FromResult(Enumerable.Empty<SearchResultGroup<string>>())));

        var entrada = cut.Find("input");
        Assert.Equal(ejemplo, entrada.GetAttribute("placeholder"));
        entrada.ShouldHaveAria("label", nombre);
    }

    [Theory]
    [InlineData("es-ES", "Cuenta de Ana", "Cerrar sesión", "Aplicaciones")]
    [InlineData("en-US", "Account: Ana", "Sign out", "Apps")]
    public void UserDropdownAndAppLauncher_Texts_FromCulture(string cultura, string cuenta, string salir, string apps)
    {
        using var _ = new CulturaDePrueba(cultura);

        var usuario = Prerender<UserDropdown>(p => p.Add(x => x.Name, "Ana").Add(x => x.SignOutHref, "/salir"));
        var lanzador = Prerender<AppLauncher>(p => p.Add(x => x.Items, [new AppLauncherItem { Title = "Correo", Href = "/correo" }]));

        usuario.Find(".dropdown > .nav-link").ShouldHaveAria("label", cuenta);
        Assert.Equal(salir, usuario.Find("a[href='/salir']").TextContent.Trim());
        lanzador.Find(".dropdown > .nav-link").ShouldHaveAria("label", apps);
    }

    [Theory]
    [InlineData("es-ES", "Modo oscuro", "Tema", "Claro", "Oscuro", "Automático")]
    [InlineData("en-US", "Dark mode", "Theme", "Light", "Dark", "Auto")]
    public void ThemeToggleAndInputColorScheme_Texts_FromCulture(
        string cultura, string interruptor, string grupo, string claro, string oscuro, string automatico)
    {
        using var _ = new CulturaDePrueba(cultura);

        var toggle = Prerender<ThemeToggle>();
        var esquema = Prerender<InputColorScheme>();

        toggle.Find("button").ShouldHaveAria("label", interruptor);
        esquema.Find("[role=radiogroup]").ShouldHaveAria("label", grupo);
        Assert.Equal([claro, oscuro, automatico], esquema.FindAll("label").Select(l => l.TextContent));
    }

    // -----------------------------------------------------------------------------------------------------
    // Authentication and errors
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("es-ES", "Iniciar sesión", "Contraseña", "nombre@ejemplo.com", "Escribe tu email.")]
    [InlineData("en-US", "Sign in", "Password", "name@example.com", "Enter your email.")]
    public void SignInForm_TextsAndValidation_FromCulture(string cultura, string titulo, string contrasena, string ejemplo, string error)
    {
        using var _ = new CulturaDePrueba(cultura);
        var cut = Render<SignInForm>();

        cut.Find("form").Submit();

        Assert.Equal(titulo, cut.Find("h1").TextContent);
        Assert.Equal(titulo, cut.Find("button[type=submit]").TextContent);
        Assert.Equal(contrasena, cut.Find("label[for=signin-password]").TextContent);
        Assert.Equal(ejemplo, cut.Find("#signin-email").GetAttribute("placeholder"));
        Assert.Equal(error, cut.Find("#signin-email-error").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Te hemos enviado un código de 4 dígitos por email.", "Dígito 1 de 4", "Verificar")]
    [InlineData("en-US", "We've sent you a 4-digit code by email.", "Digit 1 of 4", "Verify")]
    public void TwoFactorForm_Texts_FromCultureWithCodeLength(string cultura, string subtitulo, string digito, string enviar)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<TwoFactorForm>(p => p.Add(x => x.Model, TwoFactorModel.WithLength(4)));

        Assert.Equal(subtitulo, cut.Find("h1 + p").TextContent);
        cut.Find("#two-factor-digits-0").ShouldHaveAria("label", digito);
        Assert.Equal(enviar, cut.Find("button[type=submit]").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "¡Página no encontrada!", "Ir al inicio")]
    [InlineData("en-US", "Page not found!", "Go to home")]
    public void ErrorPage_Texts_FromCulture(string cultura, string titulo, string inicio)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<ErrorPage>(p => p.Add(x => x.StatusCode, 404));

        Assert.Contains(titulo, cut.Markup, StringComparison.Ordinal);
        Assert.Equal(inicio, cut.Find("a").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Pasos del formulario", "Paso 2 de 3: Perfil, opcional", "Opcional", "Siguiente", "Saltar", "Anterior", "Finalizar")]
    [InlineData("en-US", "Form steps", "Step 2 of 3: Perfil, optional", "Optional", "Next", "Skip", "Previous", "Finish")]
    public void Wizard_Texts_FromCulture(
        string cultura, string progreso, string paso, string opcional, string siguiente, string saltar, string anterior, string finalizar)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<Wizard>(p => p.Add(x => x.ActiveIndex, 1).Add(x => x.ChildContent, (RenderFragment)(b =>
        {
            b.OpenComponent<WizardStep>(0);
            b.AddComponentParameter(1, nameof(WizardStep.Title), "Cuenta");
            b.CloseComponent();
            b.OpenComponent<WizardStep>(2);
            b.AddComponentParameter(3, nameof(WizardStep.Title), "Perfil");
            b.AddComponentParameter(4, nameof(WizardStep.Optional), true);
            b.CloseComponent();
            b.OpenComponent<WizardStep>(5);
            b.AddComponentParameter(6, nameof(WizardStep.Title), "Pago");
            b.CloseComponent();
        })));

        cut.Find("ol").ShouldHaveAria("label", progreso);
        cut.FindAll("ol button")[1].ShouldHaveAria("label", paso);
        Assert.Equal(opcional, cut.Find("ol .fs-10").TextContent);
        Assert.Equal(siguiente, cut.Find(".card-footer .btn-primary").TextContent.Trim());
        Assert.Equal(saltar, cut.Find(".card-footer .me-2").TextContent.Trim());
        Assert.Equal(anterior, cut.Find(".card-footer .ps-0").TextContent.Trim());

        cut.Render(p => p.Add(x => x.ActiveIndex, 2));

        Assert.Equal(finalizar, cut.Find(".card-footer .btn-primary").TextContent.Trim());
    }

    [Theory]
    [InlineData("es-ES", "Volver a empezar")]
    [InlineData("en-US", "Start over")]
    public void WizardResetButton_Text_FromCulture(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<Wizard>(p => p.Add(x => x.ChildContent, (RenderFragment)(b =>
        {
            b.OpenComponent<WizardStep>(0);
            b.AddComponentParameter(1, nameof(WizardStep.Title), "Hecho");
            b.AddComponentParameter(2, nameof(WizardStep.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<WizardResetButton>(0);
                c.CloseComponent();
            }));
            b.CloseComponent();
        })));

        Assert.Equal(esperado, cut.Find(".tab-pane button").TextContent.Trim());
    }

    // -----------------------------------------------------------------------------------------------------
    // App components (#42)
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("es-ES", "Tablero", "Tarjetas: 1")]
    [InlineData("en-US", "Board", "Cards: 1")]
    public void Kanban_Texts_FromCulture(string cultura, string nombre, string contador)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<Kanban<string, string>>(p => p
            .Add(x => x.Columns, ["A"])
            .Add(x => x.ColumnItems, _ => new List<string> { "t" })
            .Add(x => x.ItemTemplate, t => $"<b>{t}</b>"));

        cut.Find("[role=region]").ShouldHaveAria("label", nombre);
        Assert.Contains(contador, cut.Find("h3").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Conversaciones", "Mensajes", "Mensaje", "Enviar")]
    [InlineData("en-US", "Conversations", "Messages", "Message", "Send")]
    public void Chat_Texts_FromCulture(string cultura, string conversaciones, string mensajes, string campo, string enviar)
    {
        using var _ = new CulturaDePrueba(cultura);

        var lista = Prerender<ChatConversationList>();
        var hilo = Prerender<ChatThread>();
        var compositor = Prerender<ChatComposer>();

        lista.Find("nav").ShouldHaveAria("label", conversaciones);
        hilo.Find("[role=log]").ShouldHaveAria("label", mensajes);
        compositor.Find("input").ShouldHaveAria("label", campo);
        compositor.Find("button[type=submit]").ShouldHaveAria("label", enviar);
    }

    [Theory]
    [InlineData("es-ES", "Insertar emoji")]
    [InlineData("en-US", "Insert emoji")]
    public void EmojiPicker_Text_FromCulture(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<EmojiPicker>();

        cut.Find(".p4b-emoji-picker-toggle").ShouldHaveAria("label", esperado);
    }

    [Theory]
    [InlineData("es-ES", "No hay mensajes", "Adjuntos")]
    [InlineData("en-US", "No messages", "Attachments")]
    public void EmailListAndEmailView_Texts_FromCulture(string cultura, string vacio, string adjuntos)
    {
        using var _ = new CulturaDePrueba(cultura);

        var lista = Prerender<EmailList<string>>(p => p
            .Add(x => x.Items, Array.Empty<string>()).Add(x => x.ItemSender, s => s));
        var vista = Prerender<EmailView>(p => p.Add(x => x.Attachments, "<li>x</li>"));

        Assert.Equal(vacio, lista.Find(".text-center").TextContent);
        Assert.Equal(adjuntos, vista.Find("section h3").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Archivos", "Esta carpeta está vacía")]
    [InlineData("en-US", "Files", "This folder is empty")]
    public void FileManager_Texts_FromCulture(string cultura, string nombre, string vacio)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Prerender<FileManager<string>>(p => p
            .Add(x => x.Items, Array.Empty<string>()).Add(x => x.ItemName, s => s));

        cut.Find("[role=region]").ShouldHaveAria("label", nombre);
        Assert.Equal(vacio, cut.Find(".text-center").TextContent);
    }
}
