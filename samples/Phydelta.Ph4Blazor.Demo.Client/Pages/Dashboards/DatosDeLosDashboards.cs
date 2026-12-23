namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Dashboards;

// Fictitious data for the sample dashboards (#39): no backend, deterministic (the series come from a Random with
// seed) so that the page is the same in the prerender and in interactive mode. The texts are resource keys
// of each page (ADR-018); the names of people are invented and are not translated. The dates are days relative to
// today, so that the data does not go stale.

/// <summary>State of a review of the e-commerce dashboard.</summary>
public enum EstadoDeResena
{
    Aprobada,
    Pendiente,
    Rechazada,
}

/// <summary>Review of a product: <see cref="Producto"/> and <see cref="Texto"/> are resource keys.</summary>
public sealed record Resena(string Producto, string Cliente, string? Avatar, decimal Estrellas, string Texto, EstadoDeResena Estado, int HaceHoras);

/// <summary>Sales of a region: <see cref="Pais"/> is a resource key.</summary>
public sealed record VentasDeRegion(string Pais, int Usuarios, int Transacciones, decimal Ingresos, double Conversion);

/// <summary>New CRM contact (the personal data are invented).</summary>
public sealed record ContactoNuevo(string Nombre, string? Avatar, string Email, string Telefono, string Empresa, int HaceDias);

/// <summary>Stage of the deal forecast: <see cref="Etapa"/> is a resource key.</summary>
public sealed record EtapaDeAcuerdos(string Etapa, decimal Importe, Color Tono);

/// <summary>State of a project of the projects dashboard.</summary>
public enum EstadoDeProyecto
{
    EnCurso,
    Retrasado,
    Terminado,
    EnPausa,
}

/// <summary>Project in the summary: <see cref="Nombre"/> is a resource key.</summary>
public sealed record Proyecto(string Nombre, string[] Equipo, int Progreso, EstadoDeProyecto Estado, int VenceEnDias, int Tareas);

/// <summary>Task on the to-do list (it is checked on the page, so each page creates its own).</summary>
public sealed class TareaPendiente(string titulo, string persona, int venceEnDias, Color tono, string etiqueta, bool hecha = false)
{
    /// <summary>Title key.</summary>
    public string Titulo { get; } = titulo;

    /// <summary>Assigned person (invented name).</summary>
    public string Persona { get; } = persona;

    /// <summary>Days until the due date (negative: overdue).</summary>
    public int VenceEnDias { get; } = venceEnDias;

    /// <summary>Color of the label.</summary>
    public Color Tono { get; } = tono;

    /// <summary>Label key.</summary>
    public string Etiqueta { get; } = etiqueta;

    /// <summary>Whether it is done.</summary>
    public bool Hecha { get; set; } = hecha;
}

/// <summary>Item of the recent activity: <see cref="Texto"/> is a key with a gap for the project.</summary>
public sealed record Actividad(string Persona, string Texto, string Proyecto, int HaceMinutos, Color Tono);

/// <summary>Data for the three dashboards.</summary>
public static class DatosDeLosDashboards
{
    // First: the data below uses it when it is initialized (static fields are initialized in order).
    private static readonly string[] Avatares =
        [Layout.DemoImagenes.Avatar1, Layout.DemoImagenes.Avatar2, Layout.DemoImagenes.Avatar3, Layout.DemoImagenes.Avatar4];

    // --- Comercio ---------------------------------------------------------------------------------------------------

    /// <summary>Daily sales of this month and the previous one (30 days).</summary>
    public static (double[] EsteMes, double[] MesAnterior) VentasDiarias { get; } =
        (Serie(30, 9_000, 3_500, semilla: 39), Serie(30, 7_500, 3_000, semilla: 38));

    /// <summary>Orders of the last 7 days.</summary>
    public static double[] PedidosDeLaSemana { get; } = [2_180, 2_460, 1_940, 2_710, 2_390, 2_880, 2_620];

    /// <summary>New customers of the last 7 days.</summary>
    public static double[] ClientesDeLaSemana { get; } = [38, 52, 41, 60, 47, 71, 47];

    /// <summary>Coupon usage (key, percentage, theme color).</summary>
    public static IReadOnlyList<(string Cupon, double Porcentaje, string Tono)> Cupones { get; } =
    [
        ("CuponPorcentaje", 64, "primary"),
        ("CuponImporteFijo", 22, "info"),
        ("CuponEnvioGratis", 14, "success"),
    ];

    /// <summary>Percentage of paying customers.</summary>
    public const double ClientesDePago = 34;

    /// <summary>Recent reviews.</summary>
    public static IReadOnlyList<Resena> Resenas { get; } =
    [
        new("ProductoAuriculares", "Nora Valle", AvatarDe("Nora Valle"), 5, "ResenaAuriculares", EstadoDeResena.Aprobada, 2),
        new("ProductoReloj", "Hugo Serra", AvatarDe("Hugo Serra"), 4, "ResenaReloj", EstadoDeResena.Pendiente, 5),
        new("ProductoMochila", "Alba Prieto", AvatarDe("Alba Prieto"), 4.5m, "ResenaMochila", EstadoDeResena.Aprobada, 9),
        new("ProductoLampara", "Dario Caballero", AvatarDe("Dario Caballero"), 2, "ResenaLampara", EstadoDeResena.Rechazada, 20),
        new("ProductoTeclado", "Vera Rubio", AvatarDe("Vera Rubio"), 5, "ResenaTeclado", EstadoDeResena.Aprobada, 26),
        new("ProductoCafetera", "Marco Lozano", AvatarDe("Marco Lozano"), 3.5m, "ResenaCafetera", EstadoDeResena.Pendiente, 31),
        new("ProductoZapatillas", "Iris Mendez", AvatarDe("Iris Mendez"), 4, "ResenaZapatillas", EstadoDeResena.Aprobada, 47),
        new("ProductoAltavoz", "Teo Rivas", AvatarDe("Teo Rivas"), 1.5m, "ResenaAltavoz", EstadoDeResena.Rechazada, 52),
    ];

    /// <summary>Sales by region.</summary>
    public static IReadOnlyList<VentasDeRegion> Regiones { get; } =
    [
        new("PaisEspana", 92_896, 67_400, 1_385_120m, 3.8),
        new("PaisFrancia", 61_204, 41_550, 902_330m, 3.1),
        new("PaisAlemania", 55_870, 39_120, 871_900m, 3.3),
        new("PaisItalia", 40_335, 26_480, 512_440m, 2.7),
        new("PaisPortugal", 21_118, 15_090, 268_710m, 3.5),
        new("PaisPaisesBajos", 17_643, 11_870, 240_050m, 2.9),
    ];

    /// <summary>Expected and actual revenue per month (in thousands), 12 months.</summary>
    public static (double[] Prevision, double[] Real) PrevisionFrenteAReal { get; } =
        (Serie(12, 60, 12, semilla: 12), Serie(12, 55, 18, semilla: 13));

    /// <summary>Rate of customers who repeat (2nd, 3rd and 4th purchase), 12 months, in %.</summary>
    public static (double[] Segunda, double[] Tercera, double[] Cuarta) ClientesQueRepiten { get; } =
        (Serie(12, 48, 6, semilla: 2), Serie(12, 31, 5, semilla: 3), Serie(12, 19, 4, semilla: 4));

    // --- CRM ------------------------------------------------------------------------------------------------------

    /// <summary>Contacts created in the last 7 days.</summary>
    public static double[] ContactosDeLaSemana { get; } = [24, 31, 18, 42, 37, 12, 9];

    /// <summary>Contacts by origin (key, number, theme color).</summary>
    public static IReadOnlyList<(string Origen, double Contactos, string Tono)> ContactosPorOrigen { get; } =
    [
        ("OrigenBusquedaOrganica", 340, "primary"),
        ("OrigenBusquedaDePago", 210, "info"),
        ("OrigenDirecto", 165, "success"),
        ("OrigenRedesSociales", 280, "warning"),
        ("OrigenRecomendaciones", 120, "danger"),
    ];

    /// <summary>New contacts.</summary>
    public static IReadOnlyList<ContactoNuevo> Contactos { get; } =
    [
        new("Nora Valle", AvatarDe("Nora Valle"), "nora.valle@example.com", "+1 202 555 0101", "Lumen Labs", 0),
        new("Hugo Serra", AvatarDe("Hugo Serra"), "hugo@example.org", "+1 202 555 0102", "Brisa Studio", 1),
        new("Alba Prieto", AvatarDe("Alba Prieto"), "alba.prieto@example.com", "+1 202 555 0103", "Norte Logistic", 1),
        new("Dario Caballero", AvatarDe("Dario Caballero"), "dario@example.net", "+1 202 555 0104", "Cobalto", 2),
        new("Vera Rubio", AvatarDe("Vera Rubio"), "vera.rubio@example.com", "+1 202 555 0105", "Pixel Forge", 3),
        new("Marco Lozano", AvatarDe("Marco Lozano"), "marco@example.org", "+1 202 555 0106", "Atlas Foods", 4),
        new("Iris Mendez", AvatarDe("Iris Mendez"), "iris.mendez@example.com", "+1 202 555 0107", "Lumen Labs", 5),
        new("Teo Rivas", AvatarDe("Teo Rivas"), "teo.rivas@example.net", "+1 202 555 0108", "Ondas Media", 6),
        new("Lia Fuentes", AvatarDe("Lia Fuentes"), "lia@example.com", "+1 202 555 0109", "Cobalto", 6),
    ];

    /// <summary>Ad clicks per month (12 months): search and social campaigns.</summary>
    public static (double[] Busqueda, double[] Redes) ClicsEnAnuncios { get; } =
        (Serie(12, 1_800, 500, semilla: 21), Serie(12, 1_200, 450, semilla: 22));

    /// <summary>Deal forecast by stage.</summary>
    public static IReadOnlyList<EtapaDeAcuerdos> Acuerdos { get; } =
    [
        new("EtapaCita", 21_400m, Color.Primary),
        new("EtapaCualificado", 34_900m, Color.Info),
        new("EtapaPropuesta", 18_250m, Color.Warning),
        new("EtapaGanado", 27_600m, Color.Success),
    ];

    /// <summary>Lead conversion funnel (key, number).</summary>
    public static IReadOnlyList<(string Etapa, double Leads)> Embudo { get; } =
    [
        ("EmbudoContactados", 1_240),
        ("EmbudoInteresados", 860),
        ("EmbudoReunion", 470),
        ("EmbudoPropuesta", 260),
        ("EmbudoCerrados", 148),
    ];

    /// <summary>Target and revenue per country (in thousands; key, target, actual).</summary>
    public static IReadOnlyList<(string Pais, double Objetivo, double Real)> ObjetivoDeIngresos { get; } =
    [
        ("PaisEspana", 420, 386),
        ("PaisFrancia", 310, 328),
        ("PaisAlemania", 290, 241),
        ("PaisItalia", 180, 167),
        ("PaisPortugal", 120, 131),
    ];

    // --- Proyectos ------------------------------------------------------------------------------------------------

    /// <summary>Project summary.</summary>
    public static IReadOnlyList<Proyecto> Proyectos { get; } =
    [
        new("ProyectoTienda", ["Nora Valle", "Hugo Serra", "Alba Prieto"], 72, EstadoDeProyecto.EnCurso, 18, 64),
        new("ProyectoAppMovil", ["Dario Caballero", "Vera Rubio"], 45, EstadoDeProyecto.Retrasado, 6, 88),
        new("ProyectoMigracion", ["Marco Lozano", "Iris Mendez", "Teo Rivas", "Lia Fuentes"], 100, EstadoDeProyecto.Terminado, -12, 41),
        new("ProyectoIntranet", ["Alba Prieto", "Teo Rivas"], 28, EstadoDeProyecto.EnCurso, 40, 53),
        new("ProyectoMarca", ["Lia Fuentes"], 10, EstadoDeProyecto.EnPausa, 75, 17),
        new("ProyectoInformes", ["Hugo Serra", "Iris Mendez"], 86, EstadoDeProyecto.EnCurso, 9, 36),
        new("ProyectoSoporte", ["Nora Valle", "Marco Lozano", "Vera Rubio"], 61, EstadoDeProyecto.Retrasado, 3, 72),
    ];

    /// <summary>Issues by type (key, number, color).</summary>
    public static IReadOnlyList<(string Tipo, double Incidencias, string Color)> IncidenciasPorTipo { get; } =
    [
        ("IncidenciaError", 38, Charts.ChartColors.Danger),
        ("IncidenciaFuncionalidad", 54, Charts.ChartColors.Primary),
        ("IncidenciaMejora", 27, Charts.ChartColors.Info),
        ("IncidenciaDocumentacion", 12, Charts.ChartColors.Warning),
    ];

    /// <summary>Pending tasks at the end of each day of a 10-day sprint (the ideal line is computed).</summary>
    public static double[] Burndown { get; } = [60, 57, 55, 49, 46, 40, 37, 29, 22, 15, 8];

    /// <summary>Creates the to-do list (each page its own: it is checked).</summary>
    public static List<TareaPendiente> CrearPendientes() =>
    [
        new("PendienteRevisarDiseno", "Nora Valle", 0, Color.Info, "EtiquetaDiseno"),
        new("PendientePruebasPago", "Dario Caballero", 1, Color.Danger, "EtiquetaUrgente"),
        new("PendienteDocumentarApi", "Iris Mendez", 3, Color.Secondary, "EtiquetaDocumentacion"),
        new("PendientePlanificarSprint", "Hugo Serra", -1, Color.Warning, "EtiquetaReunion"),
        new("PendienteActualizarDependencias", "Teo Rivas", 5, Color.Primary, "EtiquetaMantenimiento", hecha: true),
        new("PendientePresentacion", "Alba Prieto", 7, Color.Success, "EtiquetaCliente"),
    ];

    /// <summary>Recent activity.</summary>
    public static IReadOnlyList<Actividad> ActividadReciente { get; } =
    [
        new("Nora Valle", "ActividadCompletoTarea", "ProyectoTienda", 12, Color.Success),
        new("Dario Caballero", "ActividadAbrioIncidencia", "ProyectoAppMovil", 48, Color.Danger),
        new("Iris Mendez", "ActividadComento", "ProyectoInformes", 130, Color.Info),
        new("Marco Lozano", "ActividadCerroProyecto", "ProyectoMigracion", 300, Color.Primary),
        new("Lia Fuentes", "ActividadPausoProyecto", "ProyectoMarca", 1_440, Color.Warning),
    ];

    /// <summary>Sample avatar of a person: one of the four in the demo, always the same for the same name.</summary>
    public static string AvatarDe(string persona) =>
        Avatares[(int)((uint)persona.Aggregate(17, (h, c) => unchecked((h * 31) + c)) % (uint)Avatares.Length)];

    // Smooth pseudo-random series around a base: base ± amplitude, with a wave and some noise.
    private static double[] Serie(int puntos, double baseValor, double amplitud, int semilla)
    {
        var azar = new Random(semilla);
        return
        [
            .. Enumerable.Range(0, puntos).Select(i =>
                Math.Round(baseValor + (amplitud * 0.6 * Math.Sin(i / 2.5)) + (amplitud * 0.4 * ((azar.NextDouble() * 2) - 1)))),
        ];
    }
}
