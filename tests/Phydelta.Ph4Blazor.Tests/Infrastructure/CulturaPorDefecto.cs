using System.Globalization;
using System.Runtime.CompilerServices;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// The tests expect the internal texts in Spanish (#74): they set the default UI culture to <c>es</c>
/// so they do not depend on the machine's language. The localization tests change the culture with
/// <see cref="CulturaDePrueba"/>.
/// </summary>
internal static class CulturaPorDefecto
{
    [ModuleInitializer]
    internal static void Fijar() => CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("es");
}
