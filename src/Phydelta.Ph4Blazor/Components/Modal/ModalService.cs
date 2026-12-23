using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Opens components as modals from code and returns their result (<see cref="ModalResult"/>). They are painted by the
/// <see cref="ModalHost"/>, which must be placed once in the layout. <c>AddPh4Blazor()</c> registers it as scoped.
/// </summary>
/// <example>
/// <code>
/// @inject ModalService Modals
///
/// var result = await Modals.ShowAsync&lt;ConfirmDelete&gt;(
///     new Dictionary&lt;string, object?&gt; { ["Name"] = file.Name },
///     new ModalOptions { Title = "Delete", Centered = true });
/// if (!result.Cancelled) { … }
///
/// // ConfirmDelete.razor
/// &lt;ModalBody&gt;Delete @Name?&lt;/ModalBody&gt;
/// &lt;ModalFooter&gt;
///   &lt;Button Color="Color.Danger" OnClick="() =&gt; Modal!.Close(ModalResult.Ok(true))"&gt;Delete&lt;/Button&gt;
///   &lt;Button Variant="ButtonVariant.Outline" OnClick="() =&gt; Modal!.Cancel()"&gt;Cancel&lt;/Button&gt;
/// &lt;/ModalFooter&gt;
/// @code {
///     [CascadingParameter] public ModalReference? Modal { get; set; }
///     [Parameter] public string Name { get; set; } = "";
/// }
/// </code>
/// </example>
/// <remarks>
/// <para><b>Scope and render modes</b> (<c>docs/render-modes.md</c>): it is <b>scoped</b>, so there is one per
/// circuit in Interactive Server and one per tab (the application) in WebAssembly; the <see cref="ModalHost"/> and whoever
/// calls the service must be in the same circuit or the same WebAssembly (within the same interactive boundary:
/// with global interactivity, the layout). The state (the open modals) is not persisted: in Auto, the
/// switch from Server to WebAssembly happens when a new page loads, when there are no open modals.</para>
/// <para>Without an interactive <see cref="ModalHost"/> (Static SSR, prerendering, or no host in the layout) the service
/// <b>does nothing</b>: <see cref="Show{TComponent}"/> returns an already canceled modal and <see cref="ShowAsync{TComponent}"/>
/// finishes immediately with <see cref="ModalResult.Cancel"/>. If you open a modal when the page loads
/// (<c>OnInitializedAsync</c>), put the host <b>before</b> <c>@Body</c> in the layout so that it is already
/// registered.</para>
/// </remarks>
public sealed class ModalService
{
    private readonly List<ModalReference> _modals = [];
    private int _hosts;

    /// <summary>Whether there is an interactive <see cref="ModalHost"/> to paint the modals.</summary>
    public bool IsAvailable => _hosts > 0;

    internal IReadOnlyList<ModalReference> Modals => _modals;

    /// <summary>The open modals have changed (the <see cref="ModalHost"/> listens to this).</summary>
    internal event Action? Changed;

    /// <summary>
    /// Opens <typeparamref name="TComponent"/> in a modal with <paramref name="parameters"/> (by parameter name) and
    /// waits until it is closed.
    /// </summary>
    /// <returns>The result; <see cref="ModalResult.Cancel"/> if there is no interactive host.</returns>
    public Task<ModalResult> ShowAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(
        IReadOnlyDictionary<string, object?>? parameters = null,
        ModalOptions? options = null)
        where TComponent : IComponent =>
        Show<TComponent>(parameters, options).Result;

    /// <summary>
    /// Opens <typeparamref name="TComponent"/> in a modal and returns its <see cref="ModalReference"/> (to close it from
    /// outside or to await <see cref="ModalReference.Result"/>).
    /// </summary>
    public ModalReference Show<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(
        IReadOnlyDictionary<string, object?>? parameters = null,
        ModalOptions? options = null)
        where TComponent : IComponent =>
        Add(new ModalReference(this, options ?? new ModalOptions(), typeof(TComponent), parameters, content: null));

    /// <summary>
    /// Opens a modal with inline content: <paramref name="content"/> receives the <see cref="ModalReference"/> to
    /// close itself (<c>@(m =&gt; @&lt;ModalBody&gt;…&lt;Button OnClick="m.Close"&gt;…&lt;/ModalBody&gt;)</c>).
    /// </summary>
    public ModalReference Show(RenderFragment<ModalReference> content, ModalOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(content);
        return Add(new ModalReference(this, options ?? new ModalOptions(), componentType: null, parameters: null, content));
    }

    /// <summary>Cancels all open modals.</summary>
    public void CancelAll()
    {
        foreach (var modal in _modals.ToArray())
        {
            modal.Cancel();
        }
    }

    internal void AttachHost() => _hosts++;

    internal void DetachHost()
    {
        if (_hosts > 0 && --_hosts == 0)
        {
            // With nobody to paint them, the pending ones are cancelled so as not to leave waits dangling.
            var pendientes = _modals.ToArray();
            _modals.Clear();
            foreach (var modal in pendientes)
            {
                modal.Complete(ModalResult.Cancel());
            }
        }
    }

    /// <summary>The modal has finished closing (called by the <see cref="ModalHost"/> after the animation).</summary>
    internal void Remove(ModalReference modal)
    {
        if (_modals.Remove(modal))
        {
            modal.Complete();
            NotifyChanged();
        }
    }

    internal void NotifyChanged() => Changed?.Invoke();

    private ModalReference Add(ModalReference modal)
    {
        if (!IsAvailable)
        {
            modal.Complete(ModalResult.Cancel());
            return modal;
        }

        _modals.Add(modal);
        NotifyChanged();
        return modal;
    }
}
