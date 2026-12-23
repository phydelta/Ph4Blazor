using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Demo.Client.Temas;

/// <summary>Visual theme of the demo.</summary>
public enum DemoTheme
{
    /// <summary><c>Phydelta.Ph4Blazor.Themes.Phoenix</c> (default).</summary>
    Phoenix,

    /// <summary><c>Phydelta.Ph4Blazor.Themes.Bootstrap</c>: Bootstrap 5.3 unmodified + compatibility layer.</summary>
    Bootstrap,
}

/// <summary>
/// Source of the theme chosen on the server (cookie and <c>appsettings.json</c>). Only the server registers it; in
/// WebAssembly the theme comes from the prerender through <see cref="PersistentComponentState"/>.
/// </summary>
public interface IDemoThemeSource
{
    /// <summary>The chosen theme.</summary>
    DemoTheme GetTheme();
}

/// <summary>
/// Theme of the demo in this scope (request in Static SSR, circuit in Server, application in WebAssembly). It is
/// read by <see cref="DemoStyleProvider"/> (the components' classes) and <c>App.razor</c> (which
/// <c>&lt;ThemeHead /&gt;</c> gets rendered).
/// </summary>
/// <remarks>
/// <para>Same scheme as <c>ThemeState</c> in the core: the server reads it from <see cref="IDemoThemeSource"/> and
/// persists it in the prerender (<see cref="RenderMode.InteractiveAuto"/>, for Server and WebAssembly); the client
/// takes it from there. Without persisted state or source, <see cref="DemoTheme.Phoenix"/>.</para>
/// <para>It does not change on the fly: switching the theme saves a cookie on the server (<c>/demo/tema/{tema}</c>) and
/// reloads the whole page, because the <c>&lt;head&gt;</c> stylesheets change too.</para>
/// </remarks>
public sealed class DemoThemeSelection : IDisposable
{
    private const string PersistenceKey = "Phydelta.Ph4Blazor.Demo.Theme";

    private readonly IDemoThemeSource? _source;
    private readonly PersistentComponentState? _persistentState;
    private readonly PersistingComponentStateSubscription? _persisting;
    private DemoTheme? _current;

    public DemoThemeSelection(IDemoThemeSource? source = null, PersistentComponentState? persistentState = null)
    {
        _source = source;
        _persistentState = persistentState;
        _persisting = persistentState?.RegisterOnPersisting(PersistAsync, RenderMode.InteractiveAuto);
    }

    /// <summary>Active theme. It is resolved on first use (already during a render, with the persisted state ready).</summary>
    public DemoTheme Current => _current ??= TryTakePersisted() ?? _source?.GetTheme() ?? DemoTheme.Phoenix;

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Solo se serializa un string.")]
    private Task PersistAsync()
    {
        _persistentState?.PersistAsJson(PersistenceKey, Current.ToString());
        return Task.CompletedTask;
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Solo se deserializa un string.")]
    private DemoTheme? TryTakePersisted() =>
        _persistentState is not null
        && _persistentState.TryTakeFromJson<string>(PersistenceKey, out var value)
        && Enum.TryParse<DemoTheme>(value, ignoreCase: true, out var theme)
            ? theme
            : null;

    public void Dispose() => _persisting?.Dispose();
}
