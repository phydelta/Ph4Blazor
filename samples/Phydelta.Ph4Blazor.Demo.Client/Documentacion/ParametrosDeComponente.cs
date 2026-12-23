using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor.Demo.Client.Documentacion;

/// <summary>One parameter of a component, for the demo's parameter table (#38).</summary>
/// <param name="Nombre">Name of the property.</param>
/// <param name="Tipo">Type with the C# syntax (<c>string?</c>, <c>EventCallback&lt;MouseEventArgs&gt;</c>).</param>
/// <param name="PorDefecto">Default value as C# (<c>true</c>, <c>Color.Primary</c>, <c>"…"</c>) or
/// <see langword="null"/> if it has none or it is not a literal.</param>
/// <param name="DescripcionHtml">Summary of the XML documentation as HTML, or <see langword="null"/>.</param>
/// <param name="Obligatorio">It has <see cref="EditorRequiredAttribute"/>.</param>
/// <param name="CapturaAtributos">Collects the attributes that are not parameters (<c>CaptureUnmatchedValues</c>).</param>
/// <param name="Comun">It is one of the common parameters of <see cref="Ph4ComponentBase"/>.</param>
public sealed record ParametroDeComponente(
    string Nombre,
    string Tipo,
    string? PorDefecto,
    string? DescripcionHtml,
    bool Obligatorio,
    bool CapturaAtributos,
    bool Comun);

/// <summary>
/// Parameters of a component by reflection (the public <c>[Parameter]</c>, also the inherited ones), with their description
/// from <see cref="DocumentacionXml"/> (#38).
/// </summary>
public static class ParametrosDeComponente
{
    /// <summary>Members that reflection needs (so that the WebAssembly trimming keeps them).</summary>
    public const DynamicallyAccessedMemberTypes Miembros =
        DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor;

    // Per type: it does not depend on the culture or on the user. It is computed once (and the component is instantiated once) even if
    // several Server circuits ask for it at the same time.
    private static readonly ConcurrentDictionary<Type, Lazy<IReadOnlyList<ParametroDeComponente>>> Cache = new();

    /// <summary>
    /// Parameters of <paramref name="componente"/> in alphabetical order, without the obsolete or hidden ones
    /// (<c>[EditorBrowsable(Never)]</c>). For an open generic (<c>typeof(DataTable&lt;&gt;)</c>) there are no
    /// default values.
    /// </summary>
    public static IReadOnlyList<ParametroDeComponente> De([DynamicallyAccessedMembers(Miembros)] Type componente)
    {
        ArgumentNullException.ThrowIfNull(componente);
        return Cache.GetOrAdd(componente, t => new Lazy<IReadOnlyList<ParametroDeComponente>>(() => Calcular(componente))).Value;
    }

    private static IReadOnlyList<ParametroDeComponente> Calcular([DynamicallyAccessedMembers(Miembros)] Type componente)
    {
        var instancia = Instancia(componente);
        // NullabilityInfoContext is not thread-safe: one per computation.
        var nulabilidad = new NullabilityInfoContext();

        return
        [
            .. componente.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetCustomAttribute<ParameterAttribute>() is not null && EsVisible(p))
                .GroupBy(p => p.Name, StringComparer.Ordinal)
                .Select(g => g.First()) // A property redeclared with new: the most derived one.
                .OrderBy(p => p.Name, StringComparer.Ordinal)
                .Select(p => new ParametroDeComponente(
                    p.Name,
                    NombreDelTipo(p, nulabilidad),
                    instancia is null ? null : PorDefecto(p, instancia),
                    DocumentacionXml.ResumenEnHtml(p),
                    p.GetCustomAttribute<EditorRequiredAttribute>() is not null,
                    p.GetCustomAttribute<ParameterAttribute>()!.CaptureUnmatchedValues,
                    p.DeclaringType == typeof(Ph4ComponentBase))),
        ];
    }

    /// <summary>Name of <paramref name="tipo"/> with the C# syntax (<c>DataTable&lt;TItem&gt;</c>).</summary>
    public static string NombreDelTipo(Type tipo)
    {
        ArgumentNullException.ThrowIfNull(tipo);
        return Nombre(tipo, null);
    }

    private static bool EsVisible(PropertyInfo propiedad) =>
        propiedad.GetCustomAttribute<ObsoleteAttribute>() is null &&
        propiedad.GetCustomAttribute<EditorBrowsableAttribute>()?.State != EditorBrowsableState.Never;

    private static object? Instancia([DynamicallyAccessedMembers(Miembros)] Type componente)
    {
        if (componente.ContainsGenericParameters || componente.IsAbstract)
        {
            return null;
        }
        try
        {
            return Activator.CreateInstance(componente);
        }
        catch (Exception e) when (e is MissingMethodException or TargetInvocationException or MemberAccessException)
        {
            return null;
        }
    }

    private static string? PorDefecto(PropertyInfo propiedad, object instancia)
    {
        object? valor;
        try
        {
            valor = propiedad.GetValue(instancia);
        }
        catch (TargetInvocationException)
        {
            return null;
        }

        return valor switch
        {
            null => null,
            bool b => b ? "true" : "false",
            string { Length: 0 } => null,
            string s => $"\"{s}\"",
            Enum e => Enum.IsDefined(e.GetType(), e) ? $"{e.GetType().Name}.{e}" : $"({e.GetType().Name}){Convert.ToInt64(e, CultureInfo.InvariantCulture)}",
            TimeSpan t => $"TimeSpan.Parse(\"{t.ToString("c", CultureInfo.InvariantCulture)}\")",
            decimal m => m.ToString(CultureInfo.InvariantCulture) + "m",
            float f => f.ToString(CultureInfo.InvariantCulture) + "f",
            double d => d.ToString(CultureInfo.InvariantCulture) is var t && t.Contains('.', StringComparison.Ordinal) ? t : t + ".0",
            IFormattable f when valor.GetType().IsPrimitive => f.ToString(null, CultureInfo.InvariantCulture),
            _ => null,
        };
    }

    private static string NombreDelTipo(PropertyInfo propiedad, NullabilityInfoContext nulabilidad)
    {
        NullabilityInfo? info;
        try
        {
            info = nulabilidad.Create(propiedad);
        }
        catch (InvalidOperationException)
        {
            info = null; // NullabilityInfoContext disabled (trimming without NullabilityInfoContextSupport).
        }
        return Nombre(propiedad.PropertyType, info);
    }

    private static string Nombre(Type tipo, NullabilityInfo? info)
    {
        if (Nullable.GetUnderlyingType(tipo) is { } subyacente)
        {
            return Nombre(subyacente, null) + "?";
        }

        var nombre = new StringBuilder();
        if (tipo.IsArray)
        {
            nombre.Append(Nombre(tipo.GetElementType()!, info?.ElementType)).Append("[]");
        }
        else if (Alias(tipo) is { } alias)
        {
            nombre.Append(alias);
        }
        else if (tipo.IsGenericType)
        {
            var definicion = tipo.Name;
            nombre.Append(definicion[..definicion.IndexOf('`', StringComparison.Ordinal)]).Append('<');
            var argumentos = tipo.GetGenericArguments();
            for (var i = 0; i < argumentos.Length; i++)
            {
                if (i > 0)
                {
                    nombre.Append(", ");
                }
                var infoDelArgumento = info is not null && i < info.GenericTypeArguments.Length ? info.GenericTypeArguments[i] : null;
                nombre.Append(Nombre(argumentos[i], infoDelArgumento));
            }
            nombre.Append('>');
        }
        else
        {
            nombre.Append(tipo.Name);
        }

        if (!tipo.IsValueType && !tipo.IsGenericParameter && info?.ReadState == NullabilityState.Nullable)
        {
            nombre.Append('?');
        }
        return nombre.ToString();
    }

    private static string? Alias(Type tipo) => tipo.IsEnum ? null : Type.GetTypeCode(tipo) switch
    {
        _ when tipo == typeof(object) => "object",
        TypeCode.Boolean => "bool",
        TypeCode.Byte => "byte",
        TypeCode.Char => "char",
        TypeCode.Decimal => "decimal",
        TypeCode.Double => "double",
        TypeCode.Int16 => "short",
        TypeCode.Int32 => "int",
        TypeCode.Int64 => "long",
        TypeCode.SByte => "sbyte",
        TypeCode.Single => "float",
        TypeCode.String => "string",
        TypeCode.UInt16 => "ushort",
        TypeCode.UInt32 => "uint",
        TypeCode.UInt64 => "ulong",
        _ => null,
    };
}
