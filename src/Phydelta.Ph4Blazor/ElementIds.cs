namespace Phydelta.Ph4Blazor;

/// <summary>
/// Generates unique <c>id</c> values to link elements through <c>aria-controls</c>/<c>aria-labelledby</c> when the
/// consumer does not set one. An atomic counter: it stores nothing else and is thread-safe.
/// </summary>
internal static class ElementIds
{
    private static long _siguiente;

    /// <summary>A new <c>id</c> with the given prefix: <c>p4b-tab-17</c>.</summary>
    public static string Next(string prefix) => $"p4b-{prefix}-{Interlocked.Increment(ref _siguiente)}";
}
