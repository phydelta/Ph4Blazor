using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Keyboard shortcut declared in Razor: while the component is on the page, <see cref="Keys"/> fires
/// <see cref="OnPressed"/>. Inside a <see cref="HotkeyScope"/> it only works with focus in its content (except
/// <see cref="Global"/>). It renders nothing.
/// </summary>
/// <example>
/// <code>
/// &lt;Hotkey Keys="Mod+K" Description="Search" OnPressed="OpenSearch" /&gt;
/// &lt;Hotkey Keys="Mod+S" Description="Save" Group="Editing" AllowInInputs="true" OnPressed="SaveAsync" /&gt;
/// &lt;HotkeysHelp /&gt; @* "?" opens the list of shortcuts *@
/// </code>
/// </example>
/// <remarks>
/// <para>Registered in <see cref="HotkeyService"/> after the first interactive render and removed when leaving the page
/// (dispose) or when <see cref="Enabled"/> is <see langword="false"/>. Changing the parameters registers it again.</para>
/// <para>Render modes: requires interactivity. In <b>Static SSR</b> and in <b>prerendering</b> it does nothing (there is no
/// JavaScript or events); as soon as interactivity arrives the shortcut works. If the shortcut is the only way to do
/// something, also offer a button or a link.</para>
/// <para>An invalid combination throws <see cref="FormatException"/> when rendering, in any mode.</para>
/// </remarks>
public partial class Hotkey : ComponentBase, IAsyncDisposable
{
    private HotkeyCombination _combination = default!;
    private HotkeyRegistration? _registration;
    private Signature? _registered;
    private bool _syncing;
    private bool _resync;
    private volatile bool _disposed;

    [Inject] private HotkeyService Service { get; set; } = default!;

    [CascadingParameter] private HotkeyScope? Scope { get; set; }

    /// <summary>Combination: <c>"Mod+K"</c>, <c>"Ctrl+Shift+S"</c>, <c>"?"</c>, <c>"Escape"</c>… (see <see cref="HotkeyCombination.Parse"/>).</summary>
    [Parameter, EditorRequired] public string Keys { get; set; } = "";

    /// <summary>What it does; the help (<see cref="HotkeysHelp"/>) displays it.</summary>
    [Parameter] public string? Description { get; set; }

    /// <summary>Group in the help.</summary>
    [Parameter] public string? Group { get; set; }

    /// <summary>Fires when the combination is pressed.</summary>
    [Parameter, EditorRequired] public EventCallback OnPressed { get; set; }

    /// <summary>Whether the browser's action is canceled (default: yes).</summary>
    [Parameter] public bool PreventDefault { get; set; } = true;

    /// <summary>Whether it also works with focus in text fields (default: no).</summary>
    [Parameter] public bool AllowInInputs { get; set; }

    /// <summary>Whether it is active (default: yes). When <see langword="false"/> it is removed from the registry and the help.</summary>
    [Parameter] public bool Enabled { get; set; } = true;

    /// <summary>Global even if it is inside a <see cref="HotkeyScope"/>.</summary>
    [Parameter] public bool Global { get; set; }

    /// <summary>Whether it appears in the help (default: yes).</summary>
    [Parameter] public bool ShowInHelp { get; set; } = true;

    /// <summary>The active registration in <see cref="HotkeyService"/>, or <see langword="null"/>.</summary>
    public HotkeyRegistration? Registration => _registration;

    /// <inheritdoc />
    protected override void OnParametersSet() => _combination = HotkeyCombination.Parse(Keys);

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed)
        {
            return;
        }

        if (_syncing)
        {
            _resync = true;
            return;
        }

        _syncing = true;
        try
        {
            do
            {
                _resync = false;
                await SyncAsync();
            }
            while (_resync && !_disposed);
        }
        finally
        {
            _syncing = false;
        }
    }

    private async Task SyncAsync()
    {
        var scope = Global ? null : Scope;
        Signature? deseada = Enabled
            ? new Signature(_combination, Description, Group, PreventDefault, AllowInInputs, ShowInHelp, scope)
            : null;
        if (deseada == _registered)
        {
            return;
        }

        if (_registration is not null)
        {
            var anterior = _registration;
            _registration = null;
            await anterior.DisposeAsync();
        }

        _registered = deseada;
        if (deseada is null)
        {
            return;
        }

        var registro = await Service.RegisterAsync(_combination, PressedAsync, new HotkeyOptions
        {
            Description = Description,
            Group = Group,
            PreventDefault = PreventDefault,
            AllowInInputs = AllowInInputs,
            ShowInHelp = ShowInHelp,
            Scope = scope?.Element,
        });

        if (_disposed)
        {
            await registro.DisposeAsync();
            return;
        }

        _registration = registro;
    }

    private Task PressedAsync() => InvokeAsync(() => OnPressed.InvokeAsync());

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_registration is not null)
        {
            await _registration.DisposeAsync();
            _registration = null;
        }

        GC.SuppressFinalize(this);
    }

    private sealed record Signature(
        HotkeyCombination Combination,
        string? Description,
        string? Group,
        bool PreventDefault,
        bool AllowInInputs,
        bool ShowInHelp,
        HotkeyScope? Scope);
}
