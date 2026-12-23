namespace Phydelta.Ph4Blazor.Tests.IntegrationQuickGrid;

/// <summary>
/// JS of QuickGrid in strict mode (#88): after the first render, QuickGrid imports its module, calls <c>init</c> (which
/// returns an object with <c>stop</c>) and, when opening the options of a column, <c>checkColumnOptionsPosition</c>.
/// </summary>
internal sealed class QuickGridJs
{
    public const string ModulePath = "./_content/Microsoft.AspNetCore.Components.QuickGrid/QuickGrid.razor.js";

    private QuickGridJs(BunitJSModuleInterop modulo, BunitJSModuleInterop escuchas)
    {
        Modulo = modulo;
        Escuchas = escuchas;
    }

    /// <summary>The <c>QuickGrid.razor.js</c> module.</summary>
    public BunitJSModuleInterop Modulo { get; }

    /// <summary>The object returned by <c>init</c> (the document listeners).</summary>
    public BunitJSModuleInterop Escuchas { get; }

    public static QuickGridJs Configurar(BunitJSInterop js)
    {
        var modulo = js.SetupModule(ModulePath);
        var escuchas = modulo.SetupModule(i => i.Identifier == "init");
        escuchas.SetupVoid("stop");
        modulo.SetupVoid("checkColumnOptionsPosition", _ => true);
        return new QuickGridJs(modulo, escuchas);
    }
}
