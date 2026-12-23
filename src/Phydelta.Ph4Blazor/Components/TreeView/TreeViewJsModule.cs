using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Access to the placed module <c>TreeView.razor.js</c> (#32): so that the tree's navigation keys do not scroll the page
/// (<see cref="TreeAsync"/>).
/// </summary>
/// <remarks>
/// One instance per tree; the module is imported on the first interactive render (never in prerendering or Static SSR).
/// If there is no JavaScript or the circuit has closed, <see cref="TreeAsync"/> returns <see langword="null"/>.
/// </remarks>
internal sealed class TreeViewJsModule(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/TreeView/TreeView.razor.js";
    internal const string TreeFunction = "tree";

    private IJSObjectReference? _module;
    private volatile bool _disposed;

    /// <summary>Cancels the page scrolling with the navigation keys over the nodes of <paramref name="tree"/>.</summary>
    public async ValueTask<OverlayJsHandle?> TreeAsync(ElementReference tree)
    {
        if (_disposed)
        {
            return null;
        }

        try
        {
            _module ??= await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
            var reference = await _module.InvokeAsync<IJSObjectReference>(TreeFunction, tree);
            var handle = new OverlayJsHandle(reference);
            if (_disposed)
            {
                await handle.DisposeAsync();
                return null;
            }

            return handle;
        }
        catch (JSDisconnectedException)
        {
            return null;
        }
        catch (JSException)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
        catch (OperationCanceledException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        var module = _module;
        _module = null;
        if (module is null)
        {
            return;
        }

        try
        {
            await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
    }
}
