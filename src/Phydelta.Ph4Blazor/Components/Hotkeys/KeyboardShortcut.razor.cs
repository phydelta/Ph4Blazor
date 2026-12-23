using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Shows a key combination as keys (<c>&lt;kbd&gt;&lt;kbd&gt;Ctrl&lt;/kbd&gt;+&lt;kbd&gt;K&lt;/kbd&gt;&lt;/kbd&gt;</c>),
/// with each platform's labels: <c>Ctrl+K</c> on PC and <c>⌘K</c> on Mac for <c>Mod+K</c>.
/// </summary>
/// <example><c>&lt;Button&gt;Search &lt;KeyboardShortcut Keys="Mod+K" /&gt;&lt;/Button&gt;</c></example>
/// <remarks>
/// <para>Render modes: works in all of them. Without interactivity (Static SSR, prerendering) it shows the PC labels;
/// with interactivity, if the combination uses <c>Mod</c> or <c>Meta</c>, it asks the browser for the system
/// and switches to the Mac labels if needed.</para>
/// </remarks>
public partial class KeyboardShortcut
{
    private HotkeyCombination? _combination;
    private bool _renderedMac;

    [Inject] private HotkeyService Service { get; set; } = default!;

    /// <summary>Combination (<see cref="HotkeyCombination.Parse"/>). <see cref="Combination"/> takes precedence.</summary>
    [Parameter] public string? Keys { get; set; }

    /// <summary>Combination already read; replaces <see cref="Keys"/>.</summary>
    [Parameter] public HotkeyCombination? Combination { get; set; }

    /// <summary>Text between keys on PC (default <c>"+"</c>).</summary>
    [Parameter] public string Separator { get; set; } = "+";

    /// <summary>Text between keys on Mac (default none: <c>⌘K</c>).</summary>
    [Parameter] public string MacSeparator { get; set; } = "";

    /// <summary>Forces the Mac labels (<see langword="true"/>) or the PC labels (<see langword="false"/>); without a value, the browser's.</summary>
    [Parameter] public bool? Mac { get; set; }

    private bool IsMac => Mac ?? Service.IsMac;

    private string CurrentSeparator => IsMac ? MacSeparator : Separator;

    private IReadOnlyList<string> Labels
    {
        get
        {
            _renderedMac = IsMac;
            return _combination?.GetKeyLabels(_renderedMac) ?? [];
        }
    }

    /// <inheritdoc />
    protected override void OnInitialized() => Service.Changed += OnServiceChanged;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _combination = Combination ?? (Keys is null ? null : HotkeyCombination.Parse(Keys));
        if (_combination is null)
        {
            throw new InvalidOperationException($"{nameof(KeyboardShortcut)} requires {nameof(Keys)} or {nameof(Combination)}.");
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive && Mac is null && _combination is { } c && (c.Mod || c.Meta))
        {
            await Service.DetectPlatformAsync();
        }
    }

    // It only changes something once it is known to be a Mac.
    private void OnServiceChanged()
    {
        if (IsMac != _renderedMac)
        {
            _ = InvokeAsync(StateHasChanged);
        }
    }

    /// <inheritdoc />
    public void Dispose() => Service.Changed -= OnServiceChanged;
}
