using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Phydelta.Ph4Blazor.Demo.Client.Textos;

namespace Phydelta.Ph4Blazor.Demo.Idiomas;

/// <summary>
/// Language of the demo (#81, docs/localization.md): the browser's (<c>Accept-Language</c>) until another one is chosen
/// in the top bar selector, which saves it in the <c>.AspNetCore.Culture</c> cookie. It sets the culture of Static
/// SSR, of the prerender and of the Interactive Server circuits; WebAssembly takes the one from <c>&lt;html lang&gt;</c>
/// (<c>Phydelta.Ph4Blazor.Demo.Client.lib.module.js</c>).
/// </summary>
public static class IdiomaEndpoints
{
    /// <summary>
    /// <c>UseRequestLocalization</c> with the demo's languages (in order: <c>?culture=</c>, the cookie and
    /// <c>Accept-Language</c>; otherwise, English) and, if the request has no cookie, a session cookie with the language
    /// resolved: the Interactive Server circuit connection does not always carry <c>Accept-Language</c> and would start in
    /// the default language even though the prerender came out in the browser's.
    /// </summary>
    public static IApplicationBuilder UseIdiomaDeLaDemo(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.UseRequestLocalization(opciones =>
        {
            var codigos = IdiomasDeLaDemo.Codigos.ToArray();
            opciones.SetDefaultCulture(IdiomasDeLaDemo.PorDefecto).AddSupportedCultures(codigos).AddSupportedUICultures(codigos);
            // es-MX → es, en-GB → en (it is what it does by default; explicit because the demo depends on it).
            opciones.FallBackToParentCultures = true;
            opciones.FallBackToParentUICultures = true;
        });
        return app.Use((context, next) =>
        {
            if (EsUnaPagina(context.Request) && !context.Request.Cookies.ContainsKey(CookieRequestCultureProvider.DefaultCookieName))
            {
                context.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture)),
                    new CookieOptions { Path = "/", SameSite = SameSiteMode.Lax, Secure = context.Request.IsHttps, HttpOnly = true, IsEssential = true });
            }
            return next(context);
        });
    }

    // Page requests: neither static files (with an extension), nor the Blazor runtime or circuit, nor the
    // selector's own endpoint (which writes its cookie).
    private static bool EsUnaPagina(HttpRequest request)
    {
        var ruta = request.Path;
        return HttpMethods.IsGet(request.Method)
            && !Path.HasExtension(ruta.Value)
            && !ruta.StartsWithSegments("/_framework", StringComparison.OrdinalIgnoreCase)
            && !ruta.StartsWithSegments("/_blazor", StringComparison.OrdinalIgnoreCase)
            && !ruta.StartsWithSegments("/demo", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// <c>GET /demo/idioma/{idioma}?volver=/ruta</c>: saves the language in the cookie (one year) and redirects to
    /// <c>volver</c> (local paths only) with a full reload, because WebAssembly loads the satellite assemblies at
    /// startup. <c>/demo/idioma/navegador</c> deletes the cookie and returns to the browser's language.
    /// </summary>
    public static IEndpointRouteBuilder MapIdiomaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/demo/idioma/{idioma}", (string idioma, string? volver, HttpContext context) =>
        {
            if (string.Equals(idioma, "navegador", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.Cookies.Delete(CookieRequestCultureProvider.DefaultCookieName);
            }
            else if (IdiomasDeLaDemo.Codigos.FirstOrDefault(c => string.Equals(c, idioma, StringComparison.OrdinalIgnoreCase)) is { } elegido)
            {
                context.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(elegido)), new CookieOptions
                    {
                        Path = "/",
                        MaxAge = TimeSpan.FromDays(365),
                        SameSite = SameSiteMode.Lax,
                        Secure = context.Request.IsHttps,
                        HttpOnly = true,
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
