using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Paints the modals that <see cref="ModalService"/> opens. Place it <b>once</b> in the layout, inside the same
/// interactive boundary as the pages that use the service (with global interactivity, in the layout of
/// <c>Routes</c>); if modals are opened when a page loads, before <c>@Body</c>.
/// </summary>
/// <example><code>&lt;ModalHost /&gt;</code></example>
/// <remarks>
/// <para>Each modal is a <see cref="Modal"/> with the <see cref="ModalOptions"/> of the call; the component receives
/// the <see cref="ModalReference"/> as a cascading value. The entry is animated: the modal is painted closed and opens
/// on the next render.</para>
/// <para>Render modes: it is only registered in the service with interactivity. In Static SSR and in prerendering it does not
/// paint anything and the service does not open modals (it returns <see cref="ModalResult.Cancel"/>). When it is released (circuit
/// close, layout change), pending modals are canceled.</para>
/// </remarks>
public partial class ModalHost : ComponentBase, IDisposable
{
    private bool _attached;

    [Inject] private ModalService Service { get; set; } = default!;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (RendererInfo.IsInteractive)
        {
            _attached = true;
            Service.Changed += OnServiceChanged;
            Service.AttachHost();
        }
    }

    /// <inheritdoc />
    protected override void OnAfterRender(bool firstRender)
    {
        var cambios = false;
        foreach (var modal in Service.Modals.ToArray())
        {
            if (modal.Started)
            {
                continue;
            }

            if (modal.IsClosing)
            {
                // Closed before it was ever shown: there is no animation to wait for.
                Service.Remove(modal);
                continue;
            }

            // It is first painted closed (Visible = false) and opened here, so the entrance is animated.
            modal.Started = true;
            modal.Visible = true;
            cambios = true;
        }

        if (cambios)
        {
            StateHasChanged();
        }
    }

    private void OnServiceChanged() => _ = InvokeAsync(StateHasChanged);

    private static void OnVisibleChanged(ModalReference modal, bool visible)
    {
        if (!visible)
        {
            // Close icon, Escape or backdrop: cancelled. If the component closed it, it already has its result.
            modal.Cancel();
        }
    }

    private void OnHidden(ModalReference modal) => Service.Remove(modal);

    // Like DynamicComponent, but with the type annotated for trimming (IsTrimmable/IsAotCompatible).
    private static RenderFragment RenderComponent(ModalReference modal) => builder =>
    {
        builder.OpenComponent(0, modal.ComponentType!);
        if (modal.Parameters is not null)
        {
            foreach (var (nombre, valor) in modal.Parameters)
            {
                builder.AddComponentParameter(1, nombre, valor);
            }
        }
        builder.CloseComponent();
    };

    /// <inheritdoc />
    public void Dispose()
    {
        if (_attached)
        {
            _attached = false;
            Service.Changed -= OnServiceChanged;
            Service.DetachHost();
        }
        GC.SuppressFinalize(this);
    }
}
