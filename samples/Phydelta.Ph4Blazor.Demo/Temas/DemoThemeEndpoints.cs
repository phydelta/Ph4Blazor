using Phydelta.Ph4Blazor.Demo.Client.Temas;

namespace Phydelta.Ph4Blazor.Demo.Temas;

/// <summary>
/// Theme of the demo on the server: the <see cref="CookieName"/> cookie (the user's choice) or, if there is none,
/// <c>Demo:Theme</c> from the configuration (<c>appsettings.json</c> or the <c>Demo__Theme</c> environment variable).
/// </summary>
public sealed class CookieDemoThemeSource(IHttpContextAccessor accessor, IConfiguration configuration) : IDemoThemeSource
{
    /// <summary>Cookie with the user's choice.</summary>
    public const string CookieName = "p4b-demo-theme";

    /// <summary>Configuration key of the default theme.</summary>
    public const string ConfigurationKey = "Demo:Theme";

    public DemoTheme GetTheme() =>
        Parse(accessor.HttpContext?.Request.Cookies[CookieName])
        ?? Parse(configuration[ConfigurationKey])
        ?? DemoTheme.Phoenix;

    internal static DemoTheme? Parse(string? value) =>
        Enum.TryParse<DemoTheme>(value, ignoreCase: true, out var theme) && Enum.IsDefined(theme) ? theme : null;
}

public static class DemoThemeEndpoints
{
    /// <summary>
    /// <c>GET /demo/tema/{tema}?volver=/ruta</c>: saves the theme in the cookie and redirects to <c>volver</c> (local paths
    /// only). It is called with a normal link and a full reload (<c>data-enhance-nav="false"</c>), so it works
    /// the same from Static SSR, Server or WebAssembly. <c>/demo/tema/config</c> deletes the cookie (it goes back to the
    /// configuration).
    /// </summary>
    public static IEndpointRouteBuilder MapDemoThemeEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/demo/tema/{tema}", (string tema, string? volver, HttpContext context) =>
        {
            if (string.Equals(tema, "config", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.Cookies.Delete(CookieDemoThemeSource.CookieName);
            }
            else if (CookieDemoThemeSource.Parse(tema) is { } theme)
            {
                context.Response.Cookies.Append(CookieDemoThemeSource.CookieName, theme.ToString(), new CookieOptions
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
