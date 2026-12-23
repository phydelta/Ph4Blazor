using System.Diagnostics.CodeAnalysis;
using Microsoft.JSInterop;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Registry of the application's keyboard shortcuts (#71): combinations such as <c>Mod+K</c>, <c>Ctrl+S</c> or <c>?</c>,
/// global or limited to an element, with their description for the help (<see cref="HotkeysHelp"/>). It is registered by
/// <c>AddPh4Blazor()</c> (scoped). In Razor, normally use the <see cref="Hotkey"/> component.
/// </summary>
/// <example>
/// <code>
/// @inject HotkeyService Hotkeys
/// @implements IAsyncDisposable
/// @code {
///     private HotkeyRegistration? _save;
///
///     protected override async Task OnAfterRenderAsync(bool firstRender)
///     {
///         if (firstRender)
///         {
///             _save = await Hotkeys.RegisterAsync("Mod+S", SaveAsync,
///                 new HotkeyOptions { Description = "Save", AllowInInputs = true });
///         }
///     }
///
///     public async ValueTask DisposeAsync()
///     {
///         if (_save is not null) await _save.DisposeAsync();
///     }
/// }
/// </code>
/// </example>
/// <remarks>
/// <para>A single <c>keydown</c> listener on the document (module <c>Hotkey.razor.js</c>, loaded when the first shortcut is
/// registered) decides in the browser whether a keystroke is a shortcut, so that the browser's action can be canceled
/// right away (<see cref="HotkeyOptions.PreventDefault"/>), and only then notifies .NET. It does not fire with focus in
/// text fields (except <see cref="HotkeyOptions.AllowInInputs"/>), with the key held down (repeat), during character
/// composition (IME), or if another handler already canceled the event. If several shortcuts match, the one in the
/// innermost scope that contains the focus wins and, on a tie, the last one registered.</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): requires interactivity. Shortcuts are registered in
/// <c>OnAfterRenderAsync</c> or in an event, never in prerendering: without JavaScript (Static SSR, prerendering) the shortcut
/// stays in the list but is not listened to, and it is connected as soon as another one is registered with JavaScript available.
/// <see cref="IsMac"/> is <see langword="false"/> until the browser responds.</para>
/// </remarks>
public sealed class HotkeyService : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/Hotkeys/Hotkey.razor.js";
    internal const string IsMacFunction = "isMac";
    internal const string ListenFunction = "listen";
    internal const string UpdateFunction = "update";
    internal const string DisposeFunction = "dispose";

    private readonly IJSRuntime _js;
    private readonly List<HotkeyRegistration> _registrations = [];
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IJSObjectReference? _module;
    private IJSObjectReference? _listener;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private bool _platformKnown;
    private long _nextId;
    private volatile bool _disposed;

    /// <summary>Creates the service (dependency injection does it).</summary>
    public HotkeyService(IJSRuntime js)
    {
        ArgumentNullException.ThrowIfNull(js);
        _js = js;
    }

    /// <summary>Whether the browser is Apple's (<c>Mod</c> = <c>Cmd</c>). <see langword="false"/> until known.</summary>
    public bool IsMac { get; private set; }

    /// <summary>Registered shortcuts, in registration order.</summary>
    public IReadOnlyList<HotkeyRegistration> Registrations => [.. _registrations];

    /// <summary>Raised when the registered shortcuts change or the platform becomes known (<see cref="IsMac"/>).</summary>
    public event Action? Changed;

    /// <summary>Raised when help is requested (<see cref="ShowHelp"/>); <see cref="HotkeysHelp"/> opens it.</summary>
    public event Action? HelpRequested;

    /// <summary>Requests that the shortcut help be shown (if there is a <see cref="HotkeysHelp"/> on the page).</summary>
    public void ShowHelp() => HelpRequested?.Invoke();

    /// <summary>Registers a shortcut.</summary>
    /// <param name="keys">Combination (<see cref="HotkeyCombination.Parse"/>): <c>"Mod+K"</c>, <c>"Ctrl+Shift+S"</c>, <c>"?"</c>.</param>
    /// <param name="handler">What to do when it is pressed.</param>
    /// <param name="options">Description, scope, and behavior.</param>
    /// <returns>The registration: dispose it to remove the shortcut.</returns>
    /// <exception cref="FormatException">If <paramref name="keys"/> is not a valid combination.</exception>
    public ValueTask<HotkeyRegistration> RegisterAsync(string keys, Func<Task> handler, HotkeyOptions? options = null) =>
        RegisterAsync(HotkeyCombination.Parse(keys), handler, options);

    /// <inheritdoc cref="RegisterAsync(string, Func{Task}, HotkeyOptions?)"/>
    public ValueTask<HotkeyRegistration> RegisterAsync(string keys, Action handler, HotkeyOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(handler);
        return RegisterAsync(HotkeyCombination.Parse(keys), () =>
        {
            handler();
            return Task.CompletedTask;
        }, options);
    }

    /// <inheritdoc cref="RegisterAsync(string, Func{Task}, HotkeyOptions?)"/>
    public async ValueTask<HotkeyRegistration> RegisterAsync(HotkeyCombination combination, Func<Task> handler, HotkeyOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(combination);
        ArgumentNullException.ThrowIfNull(handler);
        ObjectDisposedException.ThrowIf(_disposed, this);

        var registro = new HotkeyRegistration(this, ++_nextId, combination, options ?? new HotkeyOptions(), handler);
        _registrations.Add(registro);
        Changed?.Invoke();
        await SyncAsync();
        return registro;
    }

    /// <summary>
    /// Asks the browser whether it is a Mac (<see cref="IsMac"/>) without registering any shortcut; notifies with
    /// <see cref="Changed"/> if it has just been learned. Requires interactivity (used by <see cref="KeyboardShortcut"/>).
    /// </summary>
    internal async ValueTask DetectPlatformAsync()
    {
        if (_platformKnown || _disposed)
        {
            return;
        }

        await _gate.WaitAsync();
        var avisar = false;
        try
        {
            avisar = await EnsurePlatformAsync();
        }
        catch (Exception e) when (IsJsUnavailable(e))
        {
            // JavaScript is not available (prerendering, or the circuit is closed): nothing else to do.
        }
        finally
        {
            _gate.Release();
        }

        if (avisar)
        {
            Changed?.Invoke();
        }
    }

    /// <summary>The shortcut <paramref name="id"/> was pressed (from JavaScript).</summary>
    internal async Task OnHotkey(long id)
    {
        var registro = _registrations.LastOrDefault(r => r.Id == id);
        if (registro is not null)
        {
            await registro.Handler();
        }
    }

    internal async ValueTask UnregisterAsync(HotkeyRegistration registration)
    {
        if (!_registrations.Remove(registration))
        {
            return;
        }

        registration.IsActive = false;
        Changed?.Invoke();
        await SyncAsync();
    }

    private async Task SyncAsync()
    {
        if (_disposed)
        {
            return;
        }

        await _gate.WaitAsync();
        var avisar = false;
        try
        {
            if (_disposed)
            {
                return;
            }

            if (_listener is null)
            {
                if (_registrations.Count == 0)
                {
                    return;
                }

                avisar = await EnsurePlatformAsync();
                _callbacks ??= DotNetObjectReference.Create(new JsCallbacks(this));
                _listener = await _module!.InvokeAsync<IJSObjectReference>(ListenFunction, _callbacks);
            }

            var entradas = _registrations.Select(ToJs).ToArray();
            await _listener.InvokeVoidAsync(UpdateFunction, [entradas]);
        }
        catch (Exception e) when (IsJsUnavailable(e))
        {
            // Without JavaScript (prerender, Static SSR or closed circuit): it will be connected on the next registration.
        }
        finally
        {
            _gate.Release();
        }

        if (avisar)
        {
            Changed?.Invoke();
        }
    }

    // Imports the module and reads the system if needed. Returns whether the system has just been determined.
    // BL0016 (.NET 11): the caller wraps the call in try/catch (JSDisconnectedException, InvalidOperationException, ...).
    [SuppressMessage("Usage", "BL0016", Justification = "Quien llama captura las excepciones de interop.")]
    private async Task<bool> EnsurePlatformAsync()
    {
        _module ??= await _js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        if (_platformKnown)
        {
            return false;
        }

        IsMac = await _module.InvokeAsync<bool>(IsMacFunction);
        _platformKnown = true;
        return IsMac;
    }

    private static Dictionary<string, object?> ToJs(HotkeyRegistration registration)
    {
        var entrada = registration.Combination.ToJs();
        entrada["id"] = registration.Id;
        entrada["preventDefault"] = registration.Options.PreventDefault;
        entrada["allowInInputs"] = registration.Options.AllowInInputs;
        entrada["scope"] = registration.Options.Scope;
        return entrada;
    }

    private static bool IsJsUnavailable(Exception e) =>
        e is JSDisconnectedException or OperationCanceledException or JSException
        // Prerender: "JavaScript interop calls cannot be issued at this time".
        || (e is InvalidOperationException && e.GetType() == typeof(InvalidOperationException));

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        foreach (var registro in _registrations)
        {
            registro.IsActive = false;
        }

        _registrations.Clear();
        try
        {
            if (_listener is not null)
            {
                await _listener.InvokeVoidAsync(DisposeFunction);
                await _listener.DisposeAsync();
            }

            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (Exception e) when (IsJsUnavailable(e))
        {
            // JavaScript is not available (prerendering, or the circuit is closed): nothing else to do.
        }

        _callbacks?.Dispose();
        _gate.Dispose();
    }

    /// <summary>What the JS module calls (outside the service's public API).</summary>
    internal sealed class JsCallbacks(HotkeyService owner)
    {
        /// <summary>The shortcut <paramref name="id"/> was pressed.</summary>
        [JSInvokable]
        public Task OnHotkey(long id) => owner.OnHotkey(id);
    }
}
