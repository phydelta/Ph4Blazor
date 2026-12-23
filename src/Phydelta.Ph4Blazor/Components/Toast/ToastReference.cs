using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// A notification launched with <see cref="ToastService"/>: used to close it from code (<see cref="Close"/>) or
/// wait for it to disappear (<see cref="Closed"/>). A component shown as a notification receives it as a cascading value
/// (<c>[CascadingParameter] public ToastReference? Toast { get; set; }</c>).
/// </summary>
public sealed class ToastReference
{
    private readonly TaskCompletionSource _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly ToastService? _service;

    internal ToastReference(
        ToastService? service,
        ToastOptions options,
        string? message,
        RenderFragment? content,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type? componentType,
        IReadOnlyDictionary<string, object?>? parameters)
    {
        _service = service;
        Options = options;
        Message = message;
        Content = content;
        ComponentType = componentType;
        Parameters = parameters;
    }

    /// <summary>Options it was launched with.</summary>
    public ToastOptions Options { get; }

    /// <summary>Completes when the notification has disappeared (after the exit animation).</summary>
    public Task Closed => _closed.Task;

    /// <summary>Whether it has already been requested to close, or has disappeared.</summary>
    public bool IsClosing { get; private set; }

    internal string? Message { get; }

    internal RenderFragment? Content { get; }

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    internal Type? ComponentType { get; }

    internal IReadOnlyDictionary<string, object?>? Parameters { get; }

    /// <summary>What the <see cref="ToastHost"/> paints: starts as <see langword="false"/> so that the entry is animated.</summary>
    internal bool Visible { get; set; }

    /// <summary>Whether the <see cref="ToastHost"/> has already painted it and made it visible.</summary>
    internal bool Started { get; set; }

    /// <summary>Closes the notification (with its exit animation).</summary>
    public void Close()
    {
        if (IsClosing)
        {
            return;
        }

        IsClosing = true;
        Visible = false;
        _service?.NotifyChanged();
    }

    /// <summary>Closed by the user or by auto-hide (the <see cref="Toast"/> is already hiding).</summary>
    internal void MarkClosing()
    {
        IsClosing = true;
        Visible = false;
    }

    internal void Complete()
    {
        IsClosing = true;
        Visible = false;
        _closed.TrySetResult();
    }
}
