using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Access to the colocated <c>DateCalendar.razor.js</c> module (#22): so that the calendar's keys do not scroll the page
/// (<see cref="GridAsync"/>) and Tab cycles within the dialog (<see cref="CycleFocusAsync"/>).
/// </summary>
/// <remarks>
/// One instance per component; the module is imported the first time it is needed (never in prerendering or Static
/// SSR: only from <c>OnAfterRenderAsync</c> with interactivity). If there is no JavaScript or the circuit has closed,
/// the methods return <see langword="null"/>.
/// </remarks>
internal sealed class DatePickerJsModule(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/Forms/DatePicker/DateCalendar.razor.js";
    internal const string GridFunction = "grid";
    internal const string CycleFocusFunction = "cycleFocus";

    private Task<IJSObjectReference>? _module;
    private volatile bool _disposed;

    /// <summary>Cancels the page scrolling with the navigation keys over the days of <paramref name="grid"/>.</summary>
    public ValueTask<OverlayJsHandle?> GridAsync(ElementReference grid) => CreateAsync(GridFunction, grid);

    /// <summary>Tab and Shift+Tab cycle within <paramref name="container"/>.</summary>
    public ValueTask<OverlayJsHandle?> CycleFocusAsync(ElementReference container) => CreateAsync(CycleFocusFunction, container);

    private async ValueTask<OverlayJsHandle?> CreateAsync(string identifier, ElementReference element)
    {
        if (_disposed)
        {
            return null;
        }

        try
        {
            _module ??= js.InvokeAsync<IJSObjectReference>("import", ModulePath).AsTask();
            var reference = await (await _module).InvokeAsync<IJSObjectReference>(identifier, element);
            if (_disposed)
            {
                await new OverlayJsHandle(reference).DisposeAsync();
                return null;
            }

            return new OverlayJsHandle(reference);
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
            _module = null;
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
            await (await module).DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (JSException)
        {
            // The browser side is already gone: nothing to release.
        }
        catch (InvalidOperationException)
        {
            // JavaScript is not available yet (prerendering).
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
    }
}
