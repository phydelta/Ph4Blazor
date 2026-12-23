using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

// Internal pieces of DataTable<TItem> (#31). The columns are child components that register when created; so that
// the table paints its headers and cells with the parameters already updated, the table markup is painted in
// DataTableDefer, which the renderer processes after the columns (it goes behind them in the render queue). The first time,
// DataTableColumnsCollected reports that all of them are there: the table then loads the data and the renderer waits for
// that task (also in Static SSR and in prerendering), as QuickGrid does.

/// <summary>Paints its content when its turn comes in the render queue (after the columns).</summary>
internal sealed class DataTableDefer : ComponentBase
{
    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, ChildContent);
}

/// <summary>Notifies, only once and on its first <c>SetParametersAsync</c>, that the columns have already been registered.</summary>
internal sealed class DataTableColumnsCollected : IComponent
{
    private bool _notified;

    [Parameter] public Func<Task>? OnCollected { get; set; }

    public void Attach(RenderHandle renderHandle)
    {
    }

    public Task SetParametersAsync(ParameterView parameters)
    {
        if (_notified)
        {
            return Task.CompletedTask;
        }

        _notified = true;
        parameters.SetParameterProperties(this);
        return OnCollected?.Invoke() ?? Task.CompletedTask;
    }
}
