namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Formularios;

// Models of the FileDropZone, Rating and RangeSlider pages (#23). A single public constructor (bound from
// forms in Static SSR, see docs/forms.md).

/// <summary>Opinion of the rating page.</summary>
public sealed class Opinion
{
    public decimal Estrellas { get; set; } = 3.5m;

    public int Servicio { get; set; } = 4;

    public int? Limpieza { get; set; }
}

/// <summary>Filters of the slider page.</summary>
public sealed class Filtros
{
    public int Volumen { get; set; } = 10;

    public int Desde { get; set; } = 20;

    public int Hasta { get; set; } = 80;

    public int Primario { get; set; } = 45;

    public int Exito { get; set; } = 35;

    public int Info { get; set; } = 40;

    public int Aviso { get; set; } = 70;

    public int Peligro { get; set; } = 65;

    public int Fino { get; set; } = 45;

    public int Medio { get; set; } = 45;

    public decimal PrecioDesde { get; set; } = 20;

    public decimal PrecioHasta { get; set; } = 150;
}
