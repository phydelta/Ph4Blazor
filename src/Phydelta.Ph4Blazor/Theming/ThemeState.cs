using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// State of the application's theme and layout, without external configuration scripts. A <b>scoped</b> service: one
/// per request in Static SSR, per circuit in Server, and per tab in WebAssembly. It is registered by <c>AddPh4Blazor()</c>, which also publishes <see cref="Settings"/> as a
/// cascading value (<c>[CascadingParameter] ThemeSettings</c>) in any render mode.
/// </summary>
/// <remarks>
/// <para>Initial value, in priority order: the persisted state of the prerendering
/// (<c>PersistentComponentState</c>, when moving to Server or WebAssembly), the query string
/// <c>?theme-control=true&amp;…</c>, the cookie (<see cref="IThemeSettingsSource"/>, server only), and
/// <see cref="Ph4BlazorOptions.DefaultTheme"/>.</para>
/// <para>Once interactive, <see cref="InitializeAsync"/> syncs with the browser (<c>localStorage</c>
/// and <c>prefers-color-scheme</c>), and <see cref="SetAsync"/> saves to <c>localStorage</c> and the cookie and
/// applies the attributes of <c>&lt;html&gt;</c>. The first paint is resolved by <see cref="ThemeInitScript"/>.</para>
/// </remarks>
public sealed class ThemeState : IAsyncDisposable, IDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Theming/ThemeInitScript.razor.js";
    internal const string ReadFunction = "read";
    internal const string PrefersDarkFunction = "prefersDark";
    internal const string WriteFunction = "write";
    internal const string WatchFunction = "watch";
    internal const string DisposeFunction = "dispose";
    internal const string PersistenceKey = "Phydelta.Ph4Blazor.ThemeSettings";

    private readonly Ph4BlazorOptions _options;
    private readonly IJSRuntime _js;
    private readonly NavigationManager _navigation;
    private readonly IThemeSettingsSource? _source;
    private readonly PersistentComponentState? _persistentState;
    private readonly PersistingComponentStateSubscription? _persisting;

    private ThemeSettings? _settings;
    private Task? _initialization;
    private IJSObjectReference? _module;
    private IJSObjectReference? _watcher;
    private DotNetObjectReference<ClientCallbacks>? _callbacks;
    private volatile bool _disposed;

    /// <summary>Creates the state. Usually instantiated by the DI container.</summary>
    /// <param name="options">Ph4Blazor options (default values and storage key).</param>
    /// <param name="js">JavaScript runtime.</param>
    /// <param name="navigation">To read the <c>theme-control</c> parameters of the URL.</param>
    /// <param name="source">Configuration saved on the server, for example the cookie (optional).</param>
    /// <param name="persistentState">To keep the prerendering state when moving to interactive (optional).</param>
    public ThemeState(
        IOptions<Ph4BlazorOptions> options,
        IJSRuntime js,
        NavigationManager navigation,
        IThemeSettingsSource? source = null,
        PersistentComponentState? persistentState = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(js);
        ArgumentNullException.ThrowIfNull(navigation);
        _options = options.Value;
        _js = js;
        _navigation = navigation;
        _source = source;
        _persistentState = persistentState;

        // From a service the render mode must be given: Auto persists for Server and for WebAssembly.
        _persisting = persistentState?.RegisterOnPersisting(PersistAsync, RenderMode.InteractiveAuto);
    }

    /// <summary>Raised when <see cref="Settings"/> or the system preference changes.</summary>
    /// <remarks>It may be raised outside the renderer's dispatcher: use <c>InvokeAsync(StateHasChanged)</c>.</remarks>
    public event Action? Changed;

    /// <summary>Current configuration.</summary>
    public ThemeSettings Settings => _settings ??= LoadInitialSettings();

    /// <summary>Default values of the application (<see cref="Ph4BlazorOptions.DefaultTheme"/>).</summary>
    public ThemeSettings DefaultSettings => _options.DefaultTheme;

    /// <summary>
    /// Whether the system prefers dark mode (<c>prefers-color-scheme: dark</c>). It is only known after
    /// <see cref="InitializeAsync"/>; before that (prerendering) it is <see langword="false"/>.
    /// </summary>
    public bool SystemPrefersDark { get; private set; }

    /// <summary>Effective scheme: <see cref="ColorScheme.Auto"/> resolved with <see cref="SystemPrefersDark"/>.</summary>
    public ColorScheme EffectiveColorScheme => Settings.ColorScheme switch
    {
        ColorScheme.Auto => SystemPrefersDark ? ColorScheme.Dark : ColorScheme.Light,
        var esquema => esquema,
    };

    /// <summary>Whether the effective scheme is dark.</summary>
    public bool IsDark => EffectiveColorScheme == ColorScheme.Dark;

    /// <summary>
    /// Syncs the state with the browser: reads <c>localStorage</c> and <c>prefers-color-scheme</c> and starts
    /// listening to their changes (other tabs and the system). Idempotent; call it from
    /// <c>OnAfterRenderAsync(firstRender)</c>. Without JavaScript (prerendering) it does nothing and can be retried.
    /// </summary>
    public Task InitializeAsync() => _initialization ??= InitializeCoreAsync();

    /// <summary>Applies a configuration: notifies, saves it in the browser, and updates <c>&lt;html&gt;</c>.</summary>
    /// <remarks>Without JavaScript (prerendering, Static SSR) it only changes the in-memory state.</remarks>
    public async Task SetAsync(ThemeSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (settings == Settings)
        {
            return;
        }

        _settings = settings;
        Changed?.Invoke();
        await WriteToClientAsync(settings);
    }

    /// <summary>Applies a configuration derived from the current one (<c>s =&gt; s with { IsRtl = true }</c>).</summary>
    public Task UpdateAsync(Func<ThemeSettings, ThemeSettings> update)
    {
        ArgumentNullException.ThrowIfNull(update);
        return SetAsync(update(Settings));
    }

    /// <summary>Changes the color scheme.</summary>
    public Task SetColorSchemeAsync(ColorScheme colorScheme) =>
        SetAsync(Settings with { ColorScheme = colorScheme });

    /// <summary>
    /// Toggles between light and dark based on the <b>effective</b> scheme (like a usual theme switch: in
    /// <see cref="ColorScheme.Auto"/> with the system in dark, it switches to <see cref="ColorScheme.Light"/>).
    /// </summary>
    public Task ToggleColorSchemeAsync() =>
        SetColorSchemeAsync(IsDark ? ColorScheme.Light : ColorScheme.Dark);

    /// <summary>Returns to the default values (the <em>Reset</em> button of the customization panel).</summary>
    public Task ResetAsync() => SetAsync(DefaultSettings);

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            if (_watcher is not null)
            {
                await _watcher.InvokeVoidAsync(DisposeFunction);
                await _watcher.DisposeAsync();
            }
            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is already closed: the browser has released the objects.
        }
        Dispose();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _disposed = true;
        _persisting?.Dispose();
        _callbacks?.Dispose();
        _callbacks = null;
    }

    private ThemeSettings LoadInitialSettings()
    {
        var defaults = _options.DefaultTheme;
        if (TryTakePersisted() is { } persisted)
        {
            return ThemeSettingsSerializer.Deserialize(persisted, defaults);
        }

        return ReadQuery(defaults) ?? _source?.GetSettings(defaults) ?? defaults;
    }

    private ThemeSettings? ReadQuery(ThemeSettings defaults)
    {
        try
        {
            return ThemeSettingsSerializer.FromQuery(new Uri(_navigation.Uri).Query, defaults);
        }
        catch (InvalidOperationException)
        {
            // NavigationManager not yet initialized (outside a render).
            return null;
        }
    }

    // A string is persisted (ThemeSettingsSerializer format): its JSON serialization does not depend on
    // reflection over own types, so it is safe with trimming/AOT.
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Solo se serializa un string.")]
    private Task PersistAsync()
    {
        _persistentState?.PersistAsJson(PersistenceKey, ThemeSettingsSerializer.Serialize(Settings));
        return Task.CompletedTask;
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Solo se deserializa un string.")]
    private string? TryTakePersisted() =>
        _persistentState is not null && _persistentState.TryTakeFromJson<string>(PersistenceKey, out var value)
            ? value
            : null;

    private async Task InitializeCoreAsync()
    {
        try
        {
            var module = await GetModuleAsync();
            var stored = await module.InvokeAsync<string?>(ReadFunction, _options.ThemeStorageKey);
            var prefersDark = await module.InvokeAsync<bool>(PrefersDarkFunction);
            _callbacks ??= DotNetObjectReference.Create(new ClientCallbacks(this));
            _watcher = await module.InvokeAsync<IJSObjectReference>(WatchFunction, _callbacks, _options.ThemeStorageKey);
            ApplyClientState(stored, prefersDark);
        }
        catch (InvalidOperationException)
        {
            // Without JavaScript (prerendering): it will be retried on the next call.
            _initialization = null;
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
    }

    private async Task WriteToClientAsync(ThemeSettings settings)
    {
        try
        {
            var module = await GetModuleAsync();
            await module.InvokeVoidAsync(WriteFunction, _options.ThemeStorageKey, ThemeSettingsSerializer.Serialize(settings));
        }
        catch (InvalidOperationException)
        {
            // Without JavaScript: the change stays only in memory.
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
    }

    // BL0016 (.NET 11): the caller wraps the call in try/catch (JSDisconnectedException, InvalidOperationException, ...).
    [SuppressMessage("Usage", "BL0016", Justification = "Quien llama captura las excepciones de interop.")]
    private async Task<IJSObjectReference> GetModuleAsync() =>
        _module ??= await _js.InvokeAsync<IJSObjectReference>("import", ModulePath);

    internal void ApplyClientState(string? stored, bool prefersDark)
    {
        var changed = false;
        if (!string.IsNullOrWhiteSpace(stored))
        {
            var settings = ThemeSettingsSerializer.Deserialize(stored, _options.DefaultTheme);
            if (settings != Settings)
            {
                _settings = settings;
                changed = true;
            }
        }

        if (prefersDark != SystemPrefersDark)
        {
            SystemPrefersDark = prefersDark;
            changed |= Settings.ColorScheme == ColorScheme.Auto;
        }

        if (changed)
        {
            Changed?.Invoke();
        }
    }

    /// <summary>Target of the browser notifications (another tab, system preference change).</summary>
    internal sealed class ClientCallbacks(ThemeState owner)
    {
        /// <summary>Called by the JS module with the saved value and the system preference.</summary>
        [JSInvokable]
        public void OnClientChanged(string? stored, bool prefersDark) => owner.ApplyClientState(stored, prefersDark);
    }
}
