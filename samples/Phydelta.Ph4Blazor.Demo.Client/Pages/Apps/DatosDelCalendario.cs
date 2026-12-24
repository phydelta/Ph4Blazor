using Phydelta.Ph4Blazor.Demo.Client.Textos;
using System.ComponentModel.DataAnnotations;
using Phydelta.Ph4Blazor.Integrations.Calendar;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Apps;

/// <summary>Demo event with the data shown in the details (description, place, organizer, schedule).</summary>
public sealed class EventoDeDemo : CalendarEvent
{
    public string? Descripcion { get; set; }

    public string? Lugar { get; set; }

    public string? Organizador { get; set; }

    /// <summary>Schedule items, which are also shown as events.</summary>
    public IReadOnlyList<string> Programa { get; set; } = [];
}

/// <summary>Form for creating an event.</summary>
public sealed class AltaDeEvento
{
    public string Tipo { get; set; } = "evento";

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeTitulo))]
    public string? Titulo { get; set; }

    public Color Etiqueta { get; set; } = Color.Primary;

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EligeCuandoEmpieza))]
    public DateTime? Inicio { get; set; }

    public DateTime? Fin { get; set; }

    public bool TodoElDia { get; set; }

    public string? Descripcion { get; set; }
}

/// <summary>
/// Sample events invented for the demo, relative to the current month. The texts are keys of the resources of
/// <c>Calendario</c> (ADR-018): they are translated when created, with the <see cref="TextosLocales"/> of the page.
/// </summary>
public static class DatosDelCalendario
{
    /// <summary>Form labels: color and name key (in the resources of <c>Calendario</c>).</summary>
    public static IReadOnlyList<(Color Color, string Clave)> Etiquetas { get; } =
    [
        (Color.Primary, "Trabajo"),
        (Color.Secondary, "Personal"),
        (Color.Success, "Reunion"),
        (Color.Danger, "Cumpleanos"),
        (Color.Info, "Informe"),
        (Color.Warning, "Imprescindible"),
    ];

    public static List<CalendarEvent> Eventos(DateOnly hoy, TextosLocales t)
    {
        var mes = new DateOnly(hoy.Year, hoy.Month, 1);
        DateTime Dia(int dia, int hora = 0, DateOnly? base_ = null)
        {
            var referencia = base_ ?? mes;
            var d = Math.Min(dia, DateTime.DaysInMonth(referencia.Year, referencia.Month));
            return new DateOnly(referencia.Year, referencia.Month, d).ToDateTime(new TimeOnly(hora, 0));
        }

        var hoyConHora = hoy.ToDateTime(TimeOnly.MinValue);
        var eventos = new List<CalendarEvent>
        {
            new EventoDeDemo
            {
                Id = "taller",
                Title = t["TallerDeBlazor"],
                Start = Dia(1, 10),
                End = Dia(3, 16),
                Color = Color.Success,
                Descripcion = t["TallerDeBlazorDescripcion"],
                Lugar = t["AulaDeFormacion"],
                Organizador = t["EquipoDeFormacion"],
            },
            new EventoDeDemo
            {
                Title = t["Boletin"],
                Start = Dia(11),
                AllDay = true,
                Color = Color.Primary,
                Descripcion = t["BoletinDescripcion"],
            },
            new EventoDeDemo
            {
                Id = "conferencia",
                Title = t["Conferencia"],
                Start = hoyConHora,
                AllDay = true,
                Color = Color.Success,
                Descripcion = t["ConferenciaDescripcion"],
                Programa = [t["Acreditacion"], t["Comida"], t["Concurso"], t["Cena"]],
            },
            new EventoDeDemo { Title = t["Acreditacion"], Start = hoyConHora.AddHours(11), Color = Color.Success, Descripcion = t["AcreditacionDescripcion"] },
            new EventoDeDemo { Title = t["Comida"], Start = hoyConHora.AddHours(14), Color = Color.Info, Descripcion = t["ComidaDescripcion"] },
            new EventoDeDemo { Title = t["Concurso"], Start = hoyConHora.AddHours(16), Color = Color.Success, Descripcion = t["ConcursoProgramacionDescripcion"] },
            new EventoDeDemo { Title = t["Cena"], Start = hoyConHora.AddHours(22), Color = Color.Success, Descripcion = t["CenaDescripcion"] },
            new EventoDeDemo
            {
                Title = t["FeriaDeComponentes", hoy.Year],
                Start = Dia(16),
                End = Dia(19),
                AllDay = true,
                Color = Color.Warning,
                Descripcion = t["FeriaDeComponentesDescripcion", hoy.Year],
            },
            new EventoDeDemo
            {
                Title = t["Reunion"],
                Start = Dia(7, 10),
                Color = Color.Info,
                Descripcion = t["ReunionDescripcion"],
            },
            new EventoDeDemo
            {
                Title = t["DemoParaCliente"],
                Start = Dia(14, 10),
                Color = Color.Info,
                Descripcion = t["DemoParaClienteDescripcion"],
            },
            new EventoDeDemo
            {
                Title = t["EventoConEnlace"],
                Start = Dia(23),
                AllDay = true,
                Color = Color.Success,
                Url = "https://fullcalendar.io/",
                Descripcion = t["EventoConEnlaceDescripcion"],
            },
            new EventoDeDemo
            {
                Title = t["EntregaDeVersion"],
                Start = Dia(26),
                AllDay = true,
                Color = Color.Danger,
                Descripcion = t["EntregaDeVersionDescripcion"],
            },
            new EventoDeDemo
            {
                Title = t["FiestaDeCumpleanos"],
                Start = Dia(5, 0, mes.AddMonths(1)),
                AllDay = true,
                Color = Color.Primary,
                Descripcion = t["FiestaDeCumpleanosDescripcion"],
            },
            new EventoDeDemo
            {
                Title = t["DiaDeLaDocumentacion"],
                Start = Dia(10, 0, mes.AddMonths(-1)),
                AllDay = true,
                Color = Color.Primary,
                Url = "https://fullcalendar.io/docs",
                Descripcion = t["DiaDeLaDocumentacionDescripcion"],
            },
        };
        return eventos;
    }

    /// <summary>
    /// "Server" events for a range (example of <c>EventsProvider</c>): two meetings per working day,
    /// generated deterministically from the date.
    /// </summary>
    public static async ValueTask<IEnumerable<CalendarEvent>> CargarAsync(CalendarEventsRequest peticion, TextosLocales t)
    {
        await Task.Delay(250, peticion.CancellationToken);
        var eventos = new List<CalendarEvent>();
        for (var dia = peticion.StartDate; dia < peticion.EndDate; dia = dia.AddDays(1))
        {
            if (dia.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                continue;
            }

            var semilla = dia.DayNumber;
            var hora = 9 + (semilla % 3);
            eventos.Add(new CalendarEvent
            {
                Id = $"diaria-{dia:yyyyMMdd}",
                Title = t["ReunionDiaria"],
                Start = dia.ToDateTime(new TimeOnly(hora, 0)),
                End = dia.ToDateTime(new TimeOnly(hora, 30)),
                Color = Color.Info,
            });
            if (semilla % 2 == 0)
            {
                eventos.Add(new CalendarEvent
                {
                    Id = $"revision-{dia:yyyyMMdd}",
                    Title = t["RevisionDeCodigo"],
                    Start = dia.ToDateTime(new TimeOnly(15, 0)),
                    End = dia.ToDateTime(new TimeOnly(16, 30)),
                    Color = Color.Warning,
                });
            }
        }

        return eventos;
    }
}
