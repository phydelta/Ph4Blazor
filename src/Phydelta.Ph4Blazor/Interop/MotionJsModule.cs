using Microsoft.JSInterop;

namespace Phydelta.Ph4Blazor.Interop;

/// <summary>
/// Access to the <c>js/motion.js</c> module (#32): if the user prefers reduced motion, so that
/// <see cref="CountUp"/> and <see cref="TypedText"/> show the final value without animating.
/// </summary>
/// <remarks>
/// Only from <c>OnAfterRenderAsync</c> with interactivity (never during prerendering or Static SSR). Without JavaScript or
/// with the circuit closed, <see cref="PrefersReducedMotionAsync"/> returns <see langword="false"/> instead of throwing.
/// </remarks>
internal sealed class MotionJsModule(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/js/motion.js";
    internal const string PrefersReducedMotionFunction = "prefersReducedMotion";

    private IJSObjectReference? _module;

    /// <summary>Whether the browser requests reduced motion (<c>prefers-reduced-motion: reduce</c>).</summary>
    public async ValueTask<bool> PrefersReducedMotionAsync()
    {
        try
        {
            _module ??= await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
            return await _module.InvokeAsync<bool>(PrefersReducedMotionFunction);
        }
        catch (JSDisconnectedException)
        {
            return false;
        }
        catch (JSException)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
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
