using Phydelta.Ph4Blazor.Integrations.Maps;

namespace Phydelta.Ph4Blazor.Tests.IntegrationMaps;

/// <summary>
/// JS of <see cref="LeafletMap"/> (#37) in strict mode: the theme module (<see cref="ThemeState.InitializeAsync"/>), the
/// <c>LeafletMap.razor.js</c> module and the object returned by <c>create</c>, with all its functions.
/// </summary>
internal sealed class LeafletJs
{
    private LeafletJs(BunitJSModuleInterop modulo, BunitJSModuleInterop mapa)
    {
        Modulo = modulo;
        Mapa = mapa;
    }

    /// <summary>The <c>LeafletMap.razor.js</c> module.</summary>
    public BunitJSModuleInterop Modulo { get; }

    /// <summary>The object returned by <c>create</c> (the map in the browser).</summary>
    public BunitJSModuleInterop Mapa { get; }

    /// <summary>Arguments of the call to <c>create</c>: element, store, .NET reference and options.</summary>
    public IReadOnlyDictionary<string, object?> OpcionesDeCreate =>
        (IReadOnlyDictionary<string, object?>)Modulo.VerifyInvoke(LeafletMap.CreateFunction).Arguments[3]!;

    public static LeafletJs Configurar(BunitJSInterop js, ColorScheme esquemaGuardado = ColorScheme.Light, bool sistemaOscuro = false)
    {
        var tema = js.SetupModule(ThemeState.ModulePath);
        tema.Setup<string?>(ThemeState.ReadFunction, _ => true)
            .SetResult(ThemeSettingsSerializer.Serialize(new ThemeSettings { ColorScheme = esquemaGuardado }));
        tema.Setup<bool>(ThemeState.PrefersDarkFunction).SetResult(sistemaOscuro);
        tema.SetupVoid(ThemeState.WriteFunction, _ => true).SetVoidResult();
        tema.SetupModule(ThemeState.WatchFunction, _ => true).SetupVoid(ThemeState.DisposeFunction).SetVoidResult();

        var modulo = js.SetupModule(LeafletMap.ModulePath);
        var mapa = modulo.SetupModule(i => i.Identifier == LeafletMap.CreateFunction);
        foreach (var funcion in new[]
                 {
                     LeafletMap.SetMarkersFunction, LeafletMap.SetTileLayersFunction, LeafletMap.SetColorFilterFunction,
                     LeafletMap.SetViewFunction, LeafletMap.FitBoundsFunction, LeafletMap.InvalidateSizeFunction,
                     LeafletMap.DisposeFunction,
                 })
        {
            mapa.SetupVoid(funcion, _ => true).SetVoidResult();
        }

        return new LeafletJs(modulo, mapa);
    }

    /// <summary>Calls to <paramref name="funcion"/> of the map.</summary>
    public IReadOnlyList<JSRuntimeInvocation> Llamadas(string funcion) =>
        Mapa.Invocations[funcion];
}
