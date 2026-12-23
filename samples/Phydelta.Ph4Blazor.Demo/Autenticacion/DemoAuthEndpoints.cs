using Microsoft.AspNetCore.Mvc;

namespace Phydelta.Ph4Blazor.Demo.Autenticacion;

public static class DemoAuthEndpoints
{
    /// <summary>
    /// <c>POST /demo/cerrar-sesion</c> (#30): the target of the <c>SignOutForm Action="demo/cerrar-sesion"</c> of
    /// <c>/autenticacion</c>, like the <c>Account/Logout</c> of the Identity template. It validates the antiforgery token
    /// (minimal endpoints with a form do it on their own with <c>UseAntiforgery</c>), it signs nothing out (the demo has no
    /// session) and redirects to the signed-out screen.
    /// </summary>
    public static IEndpointRouteBuilder MapDemoAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/demo/cerrar-sesion", ([FromForm] string? returnUrl) =>
            Results.LocalRedirect("~/autenticacion/simple/cerrar-sesion"));
        return endpoints;
    }
}
