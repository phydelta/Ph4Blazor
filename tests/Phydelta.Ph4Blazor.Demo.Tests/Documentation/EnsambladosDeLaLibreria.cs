using System.Reflection;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Demo.Client.Documentacion;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>Components the code of the examples can cite: the library's and ASP.NET Core's.</summary>
public static class EnsambladosDeLaLibreria
{
    /// <summary>Assembly of the demo with the pages.</summary>
    public static Assembly Demo { get; } = typeof(DocumentacionXml).Assembly;

    /// <summary><c>Phydelta.Ph4Blazor*</c> assemblies that the demo references (without the demo's own).</summary>
    public static IReadOnlyList<Assembly> Libreria { get; } =
    [
        .. Demo.GetReferencedAssemblies()
            .Where(n => n.Name!.StartsWith("Phydelta.Ph4Blazor", StringComparison.Ordinal) &&
                        !n.Name.StartsWith("Phydelta.Ph4Blazor.Demo", StringComparison.Ordinal))
            .Select(Assembly.Load),
    ];

    /// <summary>Public components of the library.</summary>
    public static IReadOnlyList<Type> Componentes { get; } =
    [
        .. Libreria.SelectMany(a => a.GetExportedTypes())
            .Where(t => typeof(IComponent).IsAssignableFrom(t) && !t.IsAbstract),
    ];

    /// <summary>Public enums of the library by name (<c>Color</c>, <c>ButtonVariant</c>…).</summary>
    public static ILookup<string, Type> Enums { get; } =
        Libreria.SelectMany(a => a.GetExportedTypes()).Where(t => t.IsEnum).ToLookup(t => t.Name, StringComparer.Ordinal);

    /// <summary>
    /// Components by tag name (<c>DataTable</c> for <c>DataTable`1</c>): the library's ones, the
    /// ASP.NET Core ones used in the markup (<c>EditForm</c>, <c>PageTitle</c>, <c>QuickGrid</c>…) and the demo's
    /// (an example can use its own, such as a validator). A name can have several (the <c>ThemeHead</c> of each
    /// theme).
    /// </summary>
    public static ILookup<string, Type> PorEtiqueta { get; } =
        Componentes
            .Concat(Demo.GetTypes().Where(t => typeof(IComponent).IsAssignableFrom(t) && !t.IsAbstract))
            .Concat(Microsoft().SelectMany(a => a.GetExportedTypes())
                .Where(t => typeof(IComponent).IsAssignableFrom(t) && !t.IsAbstract))
            .Distinct()
            .ToLookup(t => t.IsGenericType ? t.Name[..t.Name.IndexOf('`', StringComparison.Ordinal)] : t.Name, StringComparer.Ordinal);

    private static IEnumerable<Assembly> Microsoft() =>
        Libreria.Append(Demo)
            .SelectMany(a => a.GetReferencedAssemblies())
            .Where(n => n.Name!.StartsWith("Microsoft.AspNetCore.Components", StringComparison.Ordinal))
            .Select(n => n.FullName)
            .Distinct()
            .Select(Assembly.Load)
            // ImportMap and ResourcePreloader (App.razor) belong to the server.
            .Append(typeof(global::Microsoft.AspNetCore.Components.ImportMap).Assembly)
            .Distinct();
}
