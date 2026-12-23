using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Launches notifications (<see cref="Toast"/>) from code. They are painted by the <see cref="ToastHost"/>, which must be
/// once in the layout. It is registered by <c>AddPh4Blazor()</c> as scoped.
/// </summary>
/// <example>
/// <code>
/// @inject ToastService Toasts
///
/// Toasts.Show("Changes saved.", new ToastOptions { Title = "Ph4Blazor", Color = Color.Success });
/// var notice = Toasts.Show(@&lt;span&gt;Uploading &lt;strong&gt;@file&lt;/strong&gt;…&lt;/span&gt;, new ToastOptions { AutoHide = false });
/// notice.Close();
/// </code>
/// </example>
/// <remarks>
/// <para><b>Scope and render modes</b> (<c>docs/render-modes.md</c>): like <see cref="ModalService"/>, one per
/// circuit in Interactive Server and one per tab in WebAssembly; the <see cref="ToastHost"/> and the caller must be
/// in the same interactive boundary. Notifications are not persisted (in Auto, the move from Server to WebAssembly happens
/// when a new page loads).</para>
/// <para>Without an interactive <see cref="ToastHost"/> (Static SSR, prerendering, or no host) the service <b>does
/// nothing</b>: it returns an already closed notification.</para>
/// </remarks>
public sealed class ToastService
{
    private readonly List<ToastReference> _toasts = [];
    private int _hosts;

    /// <summary>Whether there is an interactive <see cref="ToastHost"/> to paint the notifications.</summary>
    public bool IsAvailable => _hosts > 0;

    internal IReadOnlyList<ToastReference> Toasts => _toasts;

    /// <summary>The notifications have changed (the <see cref="ToastHost"/> listens to this).</summary>
    internal event Action? Changed;

    /// <summary>Launches a notification with a text.</summary>
    public ToastReference Show(string message, ToastOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(message);
        return Add(new ToastReference(this, options ?? new ToastOptions(), message, content: null, componentType: null, parameters: null));
    }

    /// <summary>Launches a notification with inline content.</summary>
    public ToastReference Show(RenderFragment content, ToastOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(content);
        return Add(new ToastReference(this, options ?? new ToastOptions(), message: null, content, componentType: null, parameters: null));
    }

    /// <summary>Launches a notification whose body is <typeparamref name="TComponent"/> with <paramref name="parameters"/>.</summary>
    public ToastReference Show<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(
        IReadOnlyDictionary<string, object?>? parameters = null,
        ToastOptions? options = null)
        where TComponent : IComponent =>
        Add(new ToastReference(this, options ?? new ToastOptions(), message: null, content: null, typeof(TComponent), parameters));

    /// <summary>Closes all notifications.</summary>
    public void CloseAll()
    {
        foreach (var toast in _toasts.ToArray())
        {
            toast.Close();
        }
    }

    internal void AttachHost() => _hosts++;

    internal void DetachHost()
    {
        if (_hosts > 0 && --_hosts == 0)
        {
            var pendientes = _toasts.ToArray();
            _toasts.Clear();
            foreach (var toast in pendientes)
            {
                toast.Complete();
            }
        }
    }

    /// <summary>The notification has disappeared (called by the <see cref="ToastHost"/> after the animation).</summary>
    internal void Remove(ToastReference toast)
    {
        if (_toasts.Remove(toast))
        {
            toast.Complete();
            NotifyChanged();
        }
    }

    internal void NotifyChanged() => Changed?.Invoke();

    private ToastReference Add(ToastReference toast)
    {
        if (!IsAvailable)
        {
            toast.Complete();
            return toast;
        }

        _toasts.Add(toast);
        NotifyChanged();
        return toast;
    }
}
