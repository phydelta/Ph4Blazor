namespace Phydelta.Ph4Blazor.Demo.Client.Layout;

/// <summary>
/// Paths of the demo's own images (<c>wwwroot/img/demo</c>, #120): backgrounds, illustrations and avatars
/// drawn for the demo in SVG, with no third-party material. Source and license in <c>samples/Phydelta.Ph4Blazor.Demo/IMAGES.md</c>.
/// Illustrations have a variant for the dark theme (<c>-oscuro</c>).
/// </summary>
public static class DemoImagenes
{
    private const string Base = "img/demo/";

    /// <summary>Mountain range in the mist (1920×1080, light): background of the card variant and photo of the viewer.</summary>
    public const string FondoMontanas = Base + "fondos/montanas.svg";

    /// <summary>Sea at night (dark, vertical): background of the split variant of the sign-in page.</summary>
    public const string FondoMar = Base + "fondos/mar.svg";

    /// <summary>Soft curves: background of the side panel of the card variant.</summary>
    public const string FondoCurvas = Base + "fondos/curvas.svg";

    /// <summary>Sign-in illustration (shield with a padlock).</summary>
    public const string Acceso = Base + "ilustraciones/acceso.svg";

    /// <inheritdoc cref="Acceso" path="/summary"/>
    public const string AccesoOscuro = Base + "ilustraciones/acceso-oscuro.svg";

    /// <summary>Task-done illustration (signed out, sign-up completed).</summary>
    public const string Hecho = Base + "ilustraciones/hecho.svg";

    /// <inheritdoc cref="Hecho" path="/summary"/>
    public const string HechoOscuro = Base + "ilustraciones/hecho-oscuro.svg";

    /// <summary>Illustration of the error page <paramref name="codigo"/> (403, 404 or 500).</summary>
    public static string Error(int codigo, bool oscuro = false) =>
        $"{Base}ilustraciones/error-{codigo}{(oscuro ? "-oscuro" : "")}.svg";

    /// <summary>Sample avatar (long hair, blue background).</summary>
    public const string Avatar1 = Base + "avatares/avatar-1.svg";

    /// <summary>Sample avatar (short hair, yellow background).</summary>
    public const string Avatar2 = Base + "avatares/avatar-2.svg";

    /// <summary>Sample avatar (long hair, green background).</summary>
    public const string Avatar3 = Base + "avatares/avatar-3.svg";

    /// <summary>Sample avatar (short hair, pink background).</summary>
    public const string Avatar4 = Base + "avatares/avatar-4.svg";

    /// <summary>Avatar for users without a photo (grey silhouette).</summary>
    public const string SinFoto = Base + "avatares/sin-foto.svg";
}
