namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// Expected JS calls (strict mode) of <see cref="HotkeyService"/> (#71): the <c>Hotkey.razor.js</c> module,
/// <c>isMac</c> and the listener returned by <c>listen</c> with <c>update</c> and <c>dispose</c>.
/// </summary>
internal sealed class AtajosJs
{
    private AtajosJs(BunitJSModuleInterop modulo, bool mac)
    {
        Modulo = modulo;
        modulo.Setup<bool>(HotkeyService.IsMacFunction).SetResult(mac);
        Escucha = modulo.SetupModule(HotkeyService.ListenFunction, _ => true);
        Escucha.SetupVoid(HotkeyService.UpdateFunction, _ => true).SetVoidResult();
        Escucha.SetupVoid(HotkeyService.DisposeFunction).SetVoidResult();
    }

    /// <summary>The module.</summary>
    public BunitJSModuleInterop Modulo { get; }

    /// <summary>The object returned by <c>listen</c>.</summary>
    public BunitJSModuleInterop Escucha { get; }

    /// <summary>Configures the context's JS interop for the shortcuts.</summary>
    public static AtajosJs Configurar(BunitJSInterop js, bool mac = false)
    {
        ArgumentNullException.ThrowIfNull(js);
        return new AtajosJs(js.SetupModule(HotkeyService.ModulePath), mac);
    }

    /// <summary>The entries of the last <c>update</c> (what the browser listens to).</summary>
    public IReadOnlyList<Dictionary<string, object?>> Entradas()
    {
        var llamadas = Escucha.Invocations[HotkeyService.UpdateFunction];
        Assert.NotEmpty(llamadas);
        return [.. Assert.IsType<Dictionary<string, object?>[]>(llamadas[^1].Arguments[0])];
    }

    /// <summary>Number of calls to a listener function.</summary>
    public int Llamadas(string funcion) => Escucha.Invocations[funcion].Count;
}
