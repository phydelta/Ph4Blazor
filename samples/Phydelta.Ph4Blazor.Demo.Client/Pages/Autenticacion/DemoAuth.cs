using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Autenticacion;

/// <summary>
/// Routes of the demo's authentication pages (#30), one per variant and screen:
/// <c>autenticacion/{variante}/{pantalla}</c>. Each page declares its three routes (one per variant) without
/// parameters, so the demo's HTTP tests go through all of them in each render mode.
/// </summary>
public static class DemoAuth
{
    /// <summary>URL segment of each variant and its name: a key of the <c>Indice</c> resources (ADR-018).</summary>
    public static IReadOnlyList<(AuthLayoutVariant Variante, string Segmento, string Nombre)> Variantes { get; } =
    [
        (AuthLayoutVariant.Simple, "simple", "VarianteSimple"),
        (AuthLayoutVariant.Card, "tarjeta", "VarianteTarjeta"),
        (AuthLayoutVariant.Split, "dividido", "VarianteDividido"),
    ];

    /// <summary>Screens: segment, name (key of the <c>Indice</c> resources) and the component it shows.</summary>
    public static IReadOnlyList<(string Segmento, string Nombre, string Componente)> Pantallas { get; } =
    [
        ("login", "PantallaIniciarSesion", "SignInForm"),
        ("registro", "PantallaRegistro", "SignUpForm"),
        ("olvido", "PantallaOlvido", "ForgotPasswordForm"),
        ("restablecer", "PantallaRestablecer", "ResetPasswordForm"),
        ("verificacion", "PantallaVerificacion", "TwoFactorForm"),
        ("bloqueo", "PantallaBloqueo", "LockScreenForm"),
        ("cerrar-sesion", "PantallaCerrarSesion", "SignOutForm"),
    ];

    /// <summary>Variant of the current URL (<c>autenticacion/{variante}/…</c>); simple if it is not recognized.</summary>
    public static AuthLayoutVariant Variante(NavigationManager navigation) =>
        Variantes.FirstOrDefault(v => v.Segmento == Segmento(navigation, 1)).Variante;

    /// <summary>Screen of the current URL (<c>autenticacion/…/{pantalla}</c>).</summary>
    public static string Pantalla(NavigationManager navigation) => Segmento(navigation, 2) ?? "";

    /// <summary>Route of another screen of the same variant.</summary>
    public static string Ruta(NavigationManager navigation, string pantalla) =>
        $"autenticacion/{Segmento(navigation, 1) ?? "simple"}/{pantalla}";

    private static string? Segmento(NavigationManager navigation, int indice)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        var ruta = navigation.ToBaseRelativePath(navigation.Uri).Split('?', '#')[0];
        var partes = ruta.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return partes.Length > indice ? partes[indice] : null;
    }
}
