namespace Phydelta.Ph4Blazor;

/// <summary>
/// Open modals, in order of opening (#17), to stack them: each one receives a level and, from the second on, a
/// <c>z-index</c> above the previous one and its backdrop. Scoped (per circuit in Server, per application in
/// WebAssembly, per request in Static SSR) and without JavaScript; the Escape order is handled by <c>overlay.js</c>.
/// </summary>
internal sealed class ModalStack
{
    // Bootstrap 5.3 z-index ($zindex-modal-backdrop, $zindex-modal): 1050 and 1055. Each level adds 10
    // so that a modal's backdrop stays above the previous modal.
    internal const int BackdropZIndex = 1050;
    internal const int ModalZIndex = 1055;
    internal const int LevelStep = 10;

    private readonly List<object> _modals = [];

    /// <summary>Adds the modal (if not already there) and returns its level: 0 for the first.</summary>
    public int Push(object modal)
    {
        if (!_modals.Contains(modal))
        {
            _modals.Add(modal);
        }
        return _modals.IndexOf(modal);
    }

    /// <summary>Removes the modal.</summary>
    public void Remove(object modal) => _modals.Remove(modal);

    /// <summary>Number of open modals.</summary>
    public int Count => _modals.Count;
}
