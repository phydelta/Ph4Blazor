using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Demo.Client.ModosDeRender;

/// <summary>Render mode the demo is served with (test bench of issue #60).</summary>
public enum ModoDemo
{
    /// <summary>Static SSR: no interactivity (<c>?modo=ssr</c>).</summary>
    Ssr,

    /// <summary>Interactive Server (<c>?modo=server</c>).</summary>
    Server,

    /// <summary>Interactive WebAssembly (<c>?modo=wasm</c>).</summary>
    WebAssembly,

    /// <summary>Interactive Auto: Server on the first visit and WebAssembly afterwards (<c>?modo=auto</c>).</summary>
    Auto,
}

/// <summary>
/// Render mode of the demo and whether it is prerendered. The user picks it with the header selector (cookie
/// <see cref="CookieName"/>) or the URL (<c>?modo=server&amp;prerender=false</c>); <c>App.razor</c> applies it to
/// <c>&lt;Routes&gt;</c> and <c>&lt;HeadOutlet&gt;</c>, so the whole page (layout included) is rendered in that mode.
/// </summary>
/// <param name="Modo">Render mode.</param>
/// <param name="Prerender">Whether it is prerendered on the server (does not apply to <see cref="ModoDemo.Ssr"/>).</param>
public readonly record struct ModoDeRenderDemo(ModoDemo Modo, bool Prerender = true)
{
    /// <summary>Cookie with the user's choice (<c>server</c>, <c>wasm:false</c>…).</summary>
    public const string CookieName = "p4b-demo-modo";

    /// <summary>URL parameter with the mode (<c>ssr</c>, <c>server</c>, <c>wasm</c>, <c>auto</c>).</summary>
    public const string ModoParameter = "modo";

    /// <summary>URL parameter to turn off prerendering (<c>prerender=false</c>).</summary>
    public const string PrerenderParameter = "prerender";

    /// <summary>Default mode of the demo: Auto with prerendering (the one of a new Blazor Web App).</summary>
    public static ModoDeRenderDemo PorDefecto { get; } = new(ModoDemo.Auto);

    /// <summary>All the combinations that can be tested (the ones the demo's tests go through).</summary>
    public static IReadOnlyList<ModoDeRenderDemo> Todos { get; } =
    [
        new(ModoDemo.Ssr),
        new(ModoDemo.Server), new(ModoDemo.Server, Prerender: false),
        new(ModoDemo.WebAssembly), new(ModoDemo.WebAssembly, Prerender: false),
        new(ModoDemo.Auto), new(ModoDemo.Auto, Prerender: false),
    ];

    /// <summary>Mode token in the URL and in the cookie.</summary>
    public string Token => Modo switch
    {
        ModoDemo.Ssr => "ssr",
        ModoDemo.Server => "server",
        ModoDemo.WebAssembly => "wasm",
        _ => "auto",
    };

    /// <summary>Whether it is an interactive mode.</summary>
    public bool EsInteractivo => Modo != ModoDemo.Ssr;

    /// <summary>Query string that forces this mode (<c>modo=wasm&amp;prerender=false</c>).</summary>
    public string Query => EsInteractivo && !Prerender
        ? $"{ModoParameter}={Token}&{PrerenderParameter}=false"
        : $"{ModoParameter}={Token}";

    /// <summary>
    /// Name of the mode for the UI, the same in all languages: "Static SSR", "Server"… (without the prerender:
    /// <see cref="EstadoDeRender"/> adds it translated).
    /// </summary>
    public string Nombre => Modo switch
    {
        ModoDemo.Ssr => "Static SSR",
        ModoDemo.Server => "Server",
        ModoDemo.WebAssembly => "WebAssembly",
        _ => "Auto",
    };

    /// <summary>
    /// The Blazor render mode: <see langword="null"/> for Static SSR (without <c>@rendermode</c>) or the mode
    /// interactive, with or without prerendering.
    /// </summary>
    public IComponentRenderMode? RenderMode => Modo switch
    {
        ModoDemo.Server => Prerender ? Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveServer : new InteractiveServerRenderMode(prerender: false),
        ModoDemo.WebAssembly => Prerender ? Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveWebAssembly : new InteractiveWebAssemblyRenderMode(prerender: false),
        ModoDemo.Auto => Prerender ? Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveAuto : new InteractiveAutoRenderMode(prerender: false),
        _ => null,
    };

    /// <summary>Cookie value: the token and, if it is not prerendered, <c>:false</c>.</summary>
    public string ValorDeCookie => EsInteractivo && !Prerender ? Token + ":false" : Token;

    /// <summary>Reads a mode from its tokens (<c>"wasm"</c> and <c>"false"</c>); <see langword="null"/> if it is not valid.</summary>
    public static ModoDeRenderDemo? Leer(string? modo, string? prerender = null)
    {
        ModoDemo? valor = modo?.Trim().ToLowerInvariant() switch
        {
            "ssr" or "static" => ModoDemo.Ssr,
            "server" => ModoDemo.Server,
            "wasm" or "webassembly" => ModoDemo.WebAssembly,
            "auto" => ModoDemo.Auto,
            _ => null,
        };
        if (valor is null)
        {
            return null;
        }

        var conPrerender = !string.Equals(prerender?.Trim(), "false", StringComparison.OrdinalIgnoreCase);
        return new ModoDeRenderDemo(valor.Value, valor == ModoDemo.Ssr || conPrerender);
    }

    /// <summary>Reads the cookie value (<see cref="ValorDeCookie"/>).</summary>
    public static ModoDeRenderDemo? LeerCookie(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        var partes = valor.Split(':', 2);
        return Leer(partes[0], partes.Length > 1 ? partes[1] : null);
    }

    /// <summary>
    /// Short name of an assigned mode (<see cref="ComponentBase"/>.<c>AssignedRenderMode</c>): "Server",
    /// "WebAssembly", "Auto" or "none" (Static SSR).
    /// </summary>
    public static string NombreDe(IComponentRenderMode? modo) => modo switch
    {
        null => "ninguno",
        InteractiveServerRenderMode m => "InteractiveServer" + (m.Prerender ? string.Empty : " (prerender: false)"),
        InteractiveWebAssemblyRenderMode m => "InteractiveWebAssembly" + (m.Prerender ? string.Empty : " (prerender: false)"),
        InteractiveAutoRenderMode m => "InteractiveAuto" + (m.Prerender ? string.Empty : " (prerender: false)"),
        _ => modo.GetType().Name,
    };
}
