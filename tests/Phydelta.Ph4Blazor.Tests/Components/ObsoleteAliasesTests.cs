using System.Reflection;
using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Tests.Components;

// A rename in a minor version leaves the old name as an [Obsolete] alias until the next major version
// (docs/components.md). When it is published, all of them are removed: #131 removed those of 1.x (#124, phase 1).
public sealed partial class ObsoleteAliasesTests
{
    // One type from each publishable package.
    private static readonly Assembly[] Ensamblados = new[]
    {
        typeof(Ph4ComponentBase), typeof(global::Phydelta.Ph4Blazor.Charts.EChart), typeof(global::Phydelta.Ph4Blazor.Icons.Icon),
        typeof(Integrations.Calendar.EventCalendar), typeof(Integrations.CodeEditor.CodeEditor),
        typeof(Integrations.Diagrams.MermaidDiagram), typeof(Integrations.Editor.TinyMceEditor),
        typeof(Integrations.Maps.LeafletMap), typeof(Integrations.QuickGrid.ThemedQuickGrid<>),
        typeof(global::Phydelta.Ph4Blazor.Themes.Bootstrap.BootstrapThemeOptions),
        typeof(global::Phydelta.Ph4Blazor.Themes.Phoenix.PhoenixThemeOptions),
    }.Select(t => t.Assembly).ToArray();

    [GeneratedRegex(@"^Use (?<nuevo>\w+)\. This alias will be removed in (?<mayor>\d+)\.0\.$")]
    private static partial Regex MensajeDeAlias();

    [Fact]
    public void Obsolete_AllAliases_PointToCurrentMemberAndAreRemovedInFutureMajor()
    {
        var alias = Ensamblados
            .SelectMany(a => a.GetExportedTypes())
            .SelectMany(t => t.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(m => (Tipo: t, Miembro: m, Obsoleto: m.GetCustomAttribute<ObsoleteAttribute>())))
            .Where(x => x.Obsoleto is not null && x.Miembro.MemberType != MemberTypes.Constructor)
            .ToList();

        var mayorActual = typeof(Ph4ComponentBase).Assembly.GetName().Version!.Major;
        foreach (var (tipo, miembro, obsoleto) in alias)
        {
            var coincidencia = MensajeDeAlias().Match(obsoleto!.Message ?? "");
            Assert.True(coincidencia.Success, $"{tipo.Name}.{miembro.Name}: mensaje inesperado «{obsoleto.Message}».");
            Assert.True(int.Parse(coincidencia.Groups["mayor"].Value) > mayorActual,
                $"{tipo.Name}.{miembro.Name}: el alias debía quitarse en la {coincidencia.Groups["mayor"].Value}.0.");
            var nuevos = tipo.GetMember(coincidencia.Groups["nuevo"].Value, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            Assert.True(nuevos.Length > 0, $"{tipo.Name}.{miembro.Name}: no existe {coincidencia.Groups["nuevo"].Value}.");
            Assert.All(nuevos, n => Assert.Null(n.GetCustomAttribute<ObsoleteAttribute>()));
        }
    }
}
