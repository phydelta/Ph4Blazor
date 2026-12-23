using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Phydelta.Ph4Blazor.Demo.Client.Textos;
using Phydelta.Ph4Blazor.Icons;

namespace Phydelta.Ph4Blazor.Demo.Client.Layout;

/// <summary>
/// Sample data for the top bar widgets (#28), the same as the top bar of the reference template
/// (notifications, applications and user menu), and the demo's search, which looks through the pages
/// of the menu.
/// </summary>
public static class DemoBarraSuperior
{
    /// <summary>
    /// Initial notifications (today and yesterday). <see cref="NotificationItem.Message"/> is the message's <b>key</b> in
    /// <see cref="TextosDeLaBarraSuperior"/>: it is translated when painted with <see cref="Traducir(IEnumerable{NotificationItem}, TextosLocales)"/> (ADR-018). With
    /// <see cref="NotificationItem.Timestamp"/> the time and date come from the current culture (#74).
    /// </summary>
    public static IReadOnlyList<NotificationItem> Notificaciones(string avatar) =>
    [
        new() { Id = "1", Title = "Laura Ortega", Message = "NotificacionMencion", Ago = "10m", Timestamp = Momento(7, 10, 41), AvatarSrc = avatar, IsRead = true },
        new() { Id = "2", Title = "Elena Castro", Message = "NotificacionEvento", Ago = "20m", Timestamp = Momento(7, 10, 20) },
        new() { Id = "3", Title = "Laura Ortega", Message = "NotificacionMeGusta", Ago = "1h", Timestamp = Momento(7, 9, 30), AvatarStatus = AvatarStatus.Away },
        new() { Id = "4", Title = "Irene Navarro", Message = "NotificacionMencion", Timestamp = Momento(6, 9, 11), AvatarSrc = avatar },
        new() { Id = "5", Title = "Hugo Vidal", Message = "NotificacionEtiqueta", Timestamp = Momento(6, 22, 58) },
        new() { Id = "6", Title = "Diego Serrano", Message = "NotificacionMeGusta", Timestamp = Momento(6, 10, 18), IsRead = true },
    ];

    /// <summary>
    /// The notifications with the message (a key of <see cref="TextosDeLaBarraSuperior"/>) translated with
    /// <paramref name="textos"/>. The state (read…) is stored with the keys and translated on each render, so a
    /// language change does not lose the state.
    /// </summary>
    public static IReadOnlyList<NotificationItem> Traducir(IEnumerable<NotificationItem> notificaciones, TextosLocales textos) =>
        notificaciones.Select(n => n.Message is { } clave ? n with { Message = textos[clave] } : n).ToList();

    /// <summary>
    /// The applications with the title translated with <paramref name="textos"/>: those that are keys of
    /// <see cref="TextosDeLaBarraSuperior"/> (<c>AppCorreo</c>…); proper names stay as they are.
    /// </summary>
    public static IReadOnlyList<AppLauncherItem> Traducir(IEnumerable<AppLauncherItem> aplicaciones, TextosLocales textos) =>
        aplicaciones.Select(a => a with { Title = Traducir(a.Title, textos) }).ToList();

    /// <summary>The profile links with the title (a key of <see cref="TextosDeLaBarraSuperior"/>) translated.</summary>
    public static IReadOnlyList<NavMenuItem> Traducir(IEnumerable<NavMenuItem> enlaces, TextosLocales textos) =>
        enlaces.Select(e => new NavMenuItem
        {
            Title = textos[e.Title],
            Href = e.Href,
            Match = e.Match,
            Icon = e.Icon,
            Badge = e.Badge,
            BadgeColor = e.BadgeColor,
            Target = e.Target,
            Disabled = e.Disabled,
        }).ToList();

    private static string Traducir(string titulo, TextosLocales textos) =>
        titulo.StartsWith("App", StringComparison.Ordinal) ? textos[titulo] : titulo;

    private static DateTimeOffset Momento(int dia, int hora, int minuto) => new(2021, 8, dia, hora, minuto, 0, TimeSpan.FromHours(2));

    /// <summary>
    /// Applications of the <i>app launcher</i> (the reference template's ones, with Feather icons instead of
    /// logos). The titles that start with <c>App</c> are keys of <see cref="TextosDeLaBarraSuperior"/>: they are
    /// painted with <see cref="Traducir(IEnumerable{AppLauncherItem}, TextosLocales)"/>.
    /// </summary>
    public static IReadOnlyList<AppLauncherItem> Aplicaciones { get; } =
    [
        App("AppCorreo", FeatherIcons.Mail),
        App("AppCalendario", FeatherIcons.Calendar),
        App("Slack", FeatherIcons.Slack),
        App("Gitlab", FeatherIcons.Gitlab),
        App("GitHub", FeatherIcons.Github),
        App("Drive", FeatherIcons.HardDrive),
        App("Trello", FeatherIcons.Trello),
        App("Figma", FeatherIcons.Figma),
        App("Twitter", FeatherIcons.Twitter),
        App("Linkedin", FeatherIcons.Linkedin),
        App("AppMapas", FeatherIcons.MapPin),
        App("AppFotos", FeatherIcons.Image),
        App("AppMusica", FeatherIcons.Music),
        App("AppNube", FeatherIcons.Cloud),
    ];

    /// <summary>
    /// Profile links (those of <c>ProfileDropdown</c>); the titles are keys of <see cref="TextosDeLaBarraSuperior"/>
    /// (<see cref="Traducir(IEnumerable{NavMenuItem}, TextosLocales)"/>).
    /// </summary>
    public static IReadOnlyList<NavMenuItem> EnlacesDelPerfil { get; } =
    [
        new() { Title = "PerfilPerfil", Href = "layout/barra-superior#perfil", Icon = Icono(FeatherIcons.User) },
        new() { Title = "PerfilPanel", Href = "", Icon = Icono(FeatherIcons.PieChart) },
        new() { Title = "PerfilActividad", Href = "layout/barra-superior#actividad", Icon = Icono(FeatherIcons.Lock) },
        new() { Title = "PerfilAjustes", Href = "layout/personalizacion", Icon = Icono(FeatherIcons.Settings) },
        new() { Title = "PerfilAyuda", Href = "layout/barra-superior#ayuda", Icon = Icono(FeatherIcons.HelpCircle) },
        new() { Title = "PerfilIdioma", Href = "layout/barra-superior#idioma", Icon = Icono(FeatherIcons.Globe), Disabled = true },
    ];

    /// <summary>Profile footer links (with keys, like <see cref="EnlacesDelPerfil"/>).</summary>
    public static IReadOnlyList<NavMenuItem> EnlacesDelPie { get; } =
    [
        new() { Title = "PerfilOtraCuenta", Href = "layout/barra-superior#cuentas", Icon = Icono(FeatherIcons.UserPlus) },
    ];

    /// <summary>Sample avatar of the top bar user.</summary>
    public const string Avatar = DemoImagenes.Avatar4;

    /// <summary>
    /// Demo search: the pages of <see cref="DemoMenu.Menu"/> (translated with <paramref name="textos"/>) whose
    /// title contains the text, grouped by menu section. Simulates the latency of an API (cancelable).
    /// </summary>
    public static async Task<IEnumerable<SearchResultGroup<NavMenuItem>>> BuscarPaginasAsync(
        string texto, IStringLocalizer<TextosDelMenu> textos, CancellationToken cancellationToken)
    {
        var resultados = BuscarPaginas(texto, textos);
        await Task.Delay(150, cancellationToken);
        return resultados;
    }

    /// <summary>The same as <see cref="BuscarPaginasAsync"/>, without waiting (results page in Static SSR).</summary>
    public static IReadOnlyList<SearchResultGroup<NavMenuItem>> BuscarPaginas(string? texto, IStringLocalizer<TextosDelMenu> textos)
    {
        ArgumentNullException.ThrowIfNull(textos);
        if (string.IsNullOrWhiteSpace(texto))
        {
            return [];
        }

        return DemoMenu.Traducir(DemoMenu.Menu, textos).Sections
            .Select(seccion => new SearchResultGroup<NavMenuItem>(
                seccion.Label ?? textos["General"],
                Hojas(seccion.Items)
                    .Where(i => i.Title.Contains(texto.Trim(), StringComparison.CurrentCultureIgnoreCase))
                    .DistinctBy(i => i.Href)
                    .ToList()))
            .Where(g => g.Items.Count > 0)
            .ToList();
    }

    private static IEnumerable<NavMenuItem> Hojas(IEnumerable<NavMenuItem> elementos) =>
        elementos.SelectMany(i => i.HasChildren ? Hojas(i.Children) : i.Href is null ? [] : [i]);

    // The ones with a proper name (Slack, GitHub…) are not translated: their title is not a resource key.
    private static AppLauncherItem App(string titulo, IconSource icono) =>
        new() { Title = titulo, Href = $"layout/barra-superior#{Uri.EscapeDataString(Ancla(titulo))}", Icon = Icono(icono, IconSize.Large) };

    private static string Ancla(string titulo) => (titulo.StartsWith("App", StringComparison.Ordinal) ? titulo[3..] : titulo).ToLowerInvariant();

    private static RenderFragment Icono(IconSource source) => Icono(source, IconSize.Inherit);

    private static RenderFragment Icono(IconSource source, IconSize size) => builder =>
    {
        builder.OpenComponent<Icon>(0);
        builder.AddComponentParameter(1, nameof(Icon.Source), source);
        builder.AddComponentParameter(2, nameof(Icon.Size), size);
        builder.CloseComponent();
    };
}
