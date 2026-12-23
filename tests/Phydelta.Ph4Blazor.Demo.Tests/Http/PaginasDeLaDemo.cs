using System.Reflection;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Demo.Client.ModosDeRender;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// Pages of the demo and the modes they are tested in. The routes are discovered by reflection in the client project, so
/// a new page (e.g. the ones from #14 or #15) is automatically included in the tests of all the modes.
/// </summary>
public static class PaginasDeLaDemo
{
    /// <summary>Assembly with the pages (all of them live in the client so they can run in WebAssembly).</summary>
    public static Assembly Ensamblado { get; } = typeof(ModoDeRenderDemo).Assembly;

    /// <summary>Page types (components with <c>@page</c>).</summary>
    public static IReadOnlyList<Type> Tipos { get; } =
    [
        .. Ensamblado.GetExportedTypes()
            .Where(t => typeof(IComponent).IsAssignableFrom(t) && t.GetCustomAttributes<RouteAttribute>().Any())
            .OrderBy(t => t.FullName, StringComparer.Ordinal),
    ];

    /// <summary>Routes without parameters of all the pages (relative to the base, without a leading <c>/</c>).</summary>
    public static IReadOnlyList<string> Rutas { get; } =
    [
        .. Tipos.SelectMany(t => t.GetCustomAttributes<RouteAttribute>())
            .Select(r => r.Template.TrimStart('/'))
            .Where(r => !r.Contains('{', StringComparison.Ordinal))
            .Distinct()
            .Order(StringComparer.Ordinal),
    ];

    /// <summary>Each route in each mode (Static SSR and the three interactive ones, with and without prerender).</summary>
    public static TheoryData<string, string> RutasPorModo
    {
        get
        {
            var datos = new TheoryData<string, string>();
            foreach (var ruta in Rutas)
            {
                foreach (var modo in ModoDeRenderDemo.Todos)
                {
                    datos.Add(ruta, modo.Query);
                }
            }
            return datos;
        }
    }
}
