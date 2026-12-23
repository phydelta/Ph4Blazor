using Microsoft.JSInterop;

namespace Phydelta.Ph4Blazor.Interop;

/// <summary>
/// Object of the support module (<see cref="OverlayJsModule"/>) that keeps a behavior alive in the
/// browser (position, event listening, <em>focus trap</em>…). <see cref="DisposeAsync"/> calls its
/// <c>dispose()</c> in JavaScript and releases the reference; it tolerates the circuit disconnecting and can be
/// called several times.
/// </summary>
internal sealed class OverlayJsHandle(IJSObjectReference reference) : IAsyncDisposable
{
    internal const string DisposeFunction = "dispose";
    internal const string UpdateFunction = "update";
    internal const string SetFunction = "set";

    private volatile bool _disposed;

    /// <summary>Recalculates the position with new options (only for handles of <see cref="OverlayJsModule.PositionAsync"/>).</summary>
    public async ValueTask UpdateAsync(FloatingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (_disposed)
        {
            return;
        }

        try
        {
            await reference.InvokeVoidAsync(UpdateFunction, options.ToJs());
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

    /// <summary>
    /// Changes the attributes of the annotated element (only for handles of <see cref="OverlayJsModule.AnnotateAsync"/>):
    /// <see langword="null"/> removes the value that was set.
    /// </summary>
    public async ValueTask SetAttributesAsync(IReadOnlyDictionary<string, string?> attributes)
    {
        ArgumentNullException.ThrowIfNull(attributes);
        if (_disposed)
        {
            return;
        }

        try
        {
            await reference.InvokeVoidAsync(SetFunction, attributes);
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

    // Carousel, Scrollspy and Lightbox (#18).

    /// <summary>
    /// Changes the options of a behavior that supports <c>update(options)</c> in JavaScript (handles of
    /// <see cref="OverlayJsModule.ScrollSpyAsync"/>: sections, offset, and smoothness).
    /// </summary>
    public async ValueTask UpdateAsync(IReadOnlyDictionary<string, object?> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (_disposed)
        {
            return;
        }

        try
        {
            await reference.InvokeVoidAsync(UpdateFunction, options);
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

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        try
        {
            try
            {
                await reference.InvokeVoidAsync(DisposeFunction);
            }
            catch (JSException)
            {
                // The JavaScript dispose() failed (element already out of the DOM): the reference is released anyway.
            }
            await reference.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit has already closed: the browser has released the objects.
        }
        catch (OperationCanceledException)
        {
            // TaskCanceledException: the circuit was closing while the response was being awaited.
        }
    }
}
