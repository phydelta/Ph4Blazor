using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Paints the notifications launched by <see cref="ToastService"/> in a fixed <see cref="ToastContainer"/>
/// (<see cref="Position"/>, bottom end by default). Put it <b>once</b> in the
/// layout, inside the same interactive boundary as the pages that use the service.
/// </summary>
/// <example><code>&lt;ToastHost Position="ToastPosition.TopEnd" /&gt;</code></example>
/// <remarks>
/// <para>Notifications are stacked in the order they are launched; entry is animated (they are painted hidden and
/// shown on the next render), and they disappear on their own according to their <see cref="ToastOptions"/>.</para>
/// <para>Render modes: the container is painted in all of them (empty), but it is only registered with the service with
/// interactivity; in Static SSR and in prerendering the service launches nothing.</para>
/// </remarks>
public partial class ToastHost : IDisposable
{
    private bool _attached;

    [Inject] private ToastService Service { get; set; } = default!;

    /// <summary>Position of the container (default <see cref="ToastPosition.BottomEnd"/>).</summary>
    [Parameter] public ToastPosition Position { get; set; } = ToastPosition.BottomEnd;

    /// <summary>Fixed to the window (default) or absolute in its positioned container.</summary>
    [Parameter] public bool Fixed { get; set; } = true;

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
        foreach (var toast in Service.Toasts.ToArray())
        {
            if (toast.Started)
            {
                continue;
            }

            if (toast.IsClosing)
            {
                Service.Remove(toast);
                continue;
            }

            toast.Started = true;
            toast.Visible = true;
            cambios = true;
        }

        if (cambios)
        {
            StateHasChanged();
        }
    }

    private void OnServiceChanged() => _ = InvokeAsync(StateHasChanged);

    private static void OnVisibleChanged(ToastReference toast, bool visible)
    {
        if (!visible)
        {
            toast.MarkClosing();
        }
    }

    // Like DynamicComponent, but with the type annotated for trimming (IsTrimmable/IsAotCompatible).
    private static RenderFragment RenderComponent(ToastReference toast) => builder =>
    {
        builder.OpenComponent(0, toast.ComponentType!);
        if (toast.Parameters is not null)
        {
            foreach (var (nombre, valor) in toast.Parameters)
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
