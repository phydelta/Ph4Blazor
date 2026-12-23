using Phydelta.Ph4Blazor.Demo.Client.ModosDeRender;

namespace Phydelta.Ph4Blazor.Demo.ModosDeRender;

/// <summary>
/// Render mode of the demo on the server (issue #60): it is resolved on each request from the URL
/// (<c>?modo=server&amp;prerender=false</c>), from the <see cref="ModoDeRenderDemo.CookieName"/> cookie or, if there is none,
/// <see cref="ModoDeRenderDemo.PorDefecto"/>. <c>App.razor</c> applies it to <c>&lt;Routes&gt;</c>.
/// </summary>
public static class ModoDeRenderEndpoints
{
    /// <summary>
    /// Mode of this request. A valid <c>?modo=</c> in the URL takes priority over the cookie (links and tests).
    /// </summary>
    public static ModoDeRenderDemo Resolver(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var query = context.Request.Query;
        return ModoDeRenderDemo.Leer(query[ModoDeRenderDemo.ModoParameter], query[ModoDeRenderDemo.PrerenderParameter])
            ?? ModoDeRenderDemo.LeerCookie(context.Request.Cookies[ModoDeRenderDemo.CookieName])
            ?? ModoDeRenderDemo.PorDefecto;
    }

    /// <summary>
    /// <c>GET /demo/modo/{modo}?prerender=false&amp;volver=/ruta</c>: saves the mode in the cookie and redirects to
    /// <c>volver</c> (local paths only). Full reload: it is the only way to change the root's mode. It is used by the
    /// header selector; from an interactive mode the router does not know this route and forces the reload.
    /// <c>/demo/modo/defecto</c> deletes the cookie.
    /// </summary>
    public static IEndpointRouteBuilder MapModoDeRenderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/demo/modo/{modo}", (string modo, string? prerender, string? volver, HttpContext context) =>
        {
            if (string.Equals(modo, "defecto", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.Cookies.Delete(ModoDeRenderDemo.CookieName);
            }
            else if (ModoDeRenderDemo.Leer(modo, prerender) is { } elegido)
            {
                context.Response.Cookies.Append(ModoDeRenderDemo.CookieName, elegido.ValorDeCookie, new CookieOptions
                {
                    Path = "/",
                    MaxAge = TimeSpan.FromDays(365),
                    SameSite = SameSiteMode.Lax,
                    Secure = context.Request.IsHttps,
                    IsEssential = true,
                });
            }
            else
            {
                return Results.NotFound();
            }

            // Local paths only ("/x", not "//host" nor "/\host"): avoids an open redirect. With control characters
            // LocalRedirect would throw an exception (500).
            var destino = volver is { Length: > 0 } && volver[0] == '/' && (volver.Length == 1 || volver[1] is not ('/' or '\\'))
                && !volver.Any(char.IsControl)
                ? volver
                : "/";
            return Results.LocalRedirect(destino);
        });
        return endpoints;
    }
}
