namespace Phydelta.Ph4Blazor;

/// <summary>
/// Keyboard shortcut registered with <see cref="HotkeyService.RegisterAsync(string, Func{Task}, HotkeyOptions?)"/>.
/// <see cref="DisposeAsync"/> removes it (call it in the <c>DisposeAsync</c> of the component that registered it).
/// </summary>
public sealed class HotkeyRegistration : IAsyncDisposable
{
    private readonly HotkeyService _service;

    internal HotkeyRegistration(HotkeyService service, long id, HotkeyCombination combination, HotkeyOptions options, Func<Task> handler)
    {
        _service = service;
        Id = id;
        Combination = combination;
        Options = options;
        Handler = handler;
    }

    /// <summary>Key combination.</summary>
    public HotkeyCombination Combination { get; }

    /// <summary>Options it was registered with.</summary>
    public HotkeyOptions Options { get; }

    /// <summary>What it does (<see cref="HotkeyOptions.Description"/>).</summary>
    public string? Description => Options.Description;

    /// <summary>Group in the help (<see cref="HotkeyOptions.Group"/>).</summary>
    public string? Group => Options.Group;

    /// <summary>Whether it is limited to an element (<see cref="HotkeyOptions.Scope"/>).</summary>
    public bool IsScoped => Options.Scope.HasValue;

    /// <summary>Whether it is still registered.</summary>
    public bool IsActive { get; internal set; } = true;

    internal long Id { get; }

    internal Func<Task> Handler { get; }

    /// <inheritdoc />
    public ValueTask DisposeAsync() => _service.UnregisterAsync(this);
}
