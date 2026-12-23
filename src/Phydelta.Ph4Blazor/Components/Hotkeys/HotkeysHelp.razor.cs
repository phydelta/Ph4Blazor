using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Keyboard shortcut help: a <see cref="Modal"/> with the active shortcuts of <see cref="HotkeyService"/> (those that
/// have <see cref="HotkeyOptions.ShowInHelp"/>), grouped and with their description. It is opened with <see cref="Keys"/>
/// (default <c>?</c>), with <see cref="HotkeyService.ShowHelp"/>, with <see cref="ShowAsync"/>, or with
/// <c>@bind-Visible</c>.
/// </summary>
/// <example>
/// <code>
/// @* In the layout, once: *@
/// &lt;HotkeysHelp /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Put only one per page (usually in the layout). The list updates itself when shortcuts are registered or removed.
/// The texts (<see cref="Title"/>, <see cref="EmptyText"/>, headers…) are parameters so that they can be translated.
/// <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the <see cref="Modal"/>.</para>
/// <para>Render modes: requires interactivity. In Static SSR and in prerendering, when closed, it renders nothing (like
/// <see cref="Modal"/>) and its shortcut doesn't work; with <c>Visible="true"</c> in Static SSR it is shown static and without
/// shortcuts (the list is empty because there are no registrations without interactivity).</para>
/// </remarks>
public partial class HotkeysHelp
{
    private bool _visible;
    private bool _initialized;
    private bool _lastVisible;

    [Inject] private HotkeyService Service { get; set; } = default!;

    /// <summary>Whether it is open. Bind it with <c>@bind-Visible</c>.</summary>
    [Parameter] public bool Visible { get; set; }

    /// <summary>Fires when it is opened or closed.</summary>
    [Parameter] public EventCallback<bool> VisibleChanged { get; set; }

    /// <summary>Shortcut that opens the help (default <c>"?"</c>); empty or <see langword="null"/>, none.</summary>
    [Parameter] public string? Keys { get; set; } = "?";

    /// <summary>Description of the shortcut that opens the help. Without a value, the localized text (<see cref="Ph4TextKeys.HotkeysHelpHotkeyDescription"/>).</summary>
    [Parameter] public string? HotkeyDescription { get; set; }

    /// <summary>Group of the shortcut that opens the help.</summary>
    [Parameter] public string? HotkeyGroup { get; set; }

    /// <summary>Title of the modal. Without a value, the localized text (<see cref="Ph4TextKeys.HotkeysHelpTitle"/>).</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Text when there are no shortcuts. Without a value, the localized text (<see cref="Ph4TextKeys.HotkeysHelpEmpty"/>).</summary>
    [Parameter] public string? EmptyText { get; set; }

    /// <summary>Header (hidden, for screen readers) of the descriptions column. Without a value, the localized text (<see cref="Ph4TextKeys.HotkeysHelpDescriptionHeader"/>).</summary>
    [Parameter] public string? DescriptionHeader { get; set; }

    /// <summary>Header (hidden, for screen readers) of the keys column. Without a value, the localized text (<see cref="Ph4TextKeys.HotkeysHelpKeysHeader"/>).</summary>
    [Parameter] public string? KeysHeader { get; set; }

    /// <summary>Accessible name of the close (X) button. Without a value, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
    [Parameter] public string? CloseLabel { get; set; }

    /// <summary>Size of the modal.</summary>
    [Parameter] public ModalSize Size { get; set; }

    /// <summary>Whether it is open now.</summary>
    public bool IsVisible => _visible;

    /// <summary>Opens it and notifies with <see cref="VisibleChanged"/>.</summary>
    public Task ShowAsync() => SetVisibleAsync(true);

    /// <summary>Closes it and notifies with <see cref="VisibleChanged"/>.</summary>
    public Task HideAsync() => SetVisibleAsync(false);

    private IReadOnlyList<IGrouping<string?, HotkeyRegistration>> Groups =>
        [.. Service.Registrations.Where(r => r.Options.ShowInHelp).GroupBy(r => r.Group)];

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        Service.Changed += OnServiceChanged;
        Service.HelpRequested += OnHelpRequested;
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!_initialized || Visible != _lastVisible)
        {
            _initialized = true;
            _lastVisible = _visible = Visible;
        }
    }

    private async Task SetVisibleAsync(bool visible)
    {
        if (_visible == visible)
        {
            return;
        }

        _visible = visible;
        StateHasChanged();
        await VisibleChanged.InvokeAsync(visible);
    }

    private Task OnVisibleChangedAsync(bool visible) => SetVisibleAsync(visible);

    private void OnServiceChanged()
    {
        if (_visible)
        {
            _ = InvokeAsync(StateHasChanged);
        }
    }

    private void OnHelpRequested() => _ = InvokeAsync(ShowAsync);

    /// <inheritdoc />
    public void Dispose()
    {
        Service.Changed -= OnServiceChanged;
        Service.HelpRequested -= OnHelpRequested;
    }
}
