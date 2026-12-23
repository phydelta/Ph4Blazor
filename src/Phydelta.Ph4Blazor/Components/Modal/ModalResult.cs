namespace Phydelta.Ph4Blazor;

/// <summary>
/// Result of a modal opened with <see cref="ModalService"/>: accepted (<see cref="Ok"/>, with optional data) or
/// canceled (<see cref="Cancel"/>: close X, Escape, click on the backdrop, or no interactive <see cref="ModalHost"/>).
/// </summary>
public sealed class ModalResult
{
    private static readonly ModalResult Cancelado = new(cancelled: true, data: null);

    private ModalResult(bool cancelled, object? data)
    {
        Cancelled = cancelled;
        Data = data;
    }

    /// <summary>Whether it was closed without accepting.</summary>
    public bool Cancelled { get; }

    /// <summary>Data the component returned when accepting, or <see langword="null"/>.</summary>
    public object? Data { get; }

    /// <summary>Accepted result, with optional data.</summary>
    public static ModalResult Ok(object? data = null) => new(cancelled: false, data);

    /// <summary>Canceled result.</summary>
    public static ModalResult Cancel() => Cancelado;

    /// <summary>The data as <typeparamref name="T"/>, or <see langword="default"/> if it is not.</summary>
    public T? GetData<T>() => Data is T valor ? valor : default;
}
