using System.Globalization;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// Sets <see cref="CultureInfo.CurrentCulture"/> and <see cref="CultureInfo.CurrentUICulture"/> for its lifetime (#74) and
/// restores the previous ones when released: <c>using var _ = new CulturaDePrueba("en-US");</c>. bUnit renders on the
/// test thread, so the components see the culture that was set.
/// </summary>
public sealed class CulturaDePrueba : IDisposable
{
    private readonly CultureInfo _cultura = CultureInfo.CurrentCulture;
    private readonly CultureInfo _culturaUi = CultureInfo.CurrentUICulture;

    public CulturaDePrueba(string nombre)
    {
        var cultura = CultureInfo.GetCultureInfo(nombre);
        CultureInfo.CurrentCulture = cultura;
        CultureInfo.CurrentUICulture = cultura;
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = _cultura;
        CultureInfo.CurrentUICulture = _culturaUi;
    }
}
