namespace Phydelta.Ph4Blazor;

/// <summary>
/// Link of a <see cref="NavItem"/> or a <see cref="ListGroupItem"/> that follows a <see cref="Scrollspy"/> (#18). If its
/// <c>href</c> is an anchor (<c>#section</c>) inside the scrollspy, it registers with its section and knows whether it is
/// active. The component updates it in <c>OnParametersSet</c> and releases it in <c>Dispose</c>.
/// </summary>
internal sealed class ScrollspyLink(Action refresh)
{
    private Scrollspy? _scrollspy;

    /// <summary>Id of the section it points to (the anchor without <c>#</c>), or none.</summary>
    public string? Section { get; private set; }

    /// <summary>Whether its section is the active one of the scrollspy.</summary>
    public bool IsActive => Section is not null && _scrollspy?.IsActive(Section) == true;

    /// <summary>Re-renders the link's component (called by the scrollspy when the section changes).</summary>
    public void Refresh() => refresh();

    /// <summary>Registers (or unregisters) according to the cascaded scrollspy and the current <c>href</c>.</summary>
    public void Update(Scrollspy? scrollspy, string? href)
    {
        var seccion = scrollspy is null ? null : SectionOf(href);
        if (ReferenceEquals(scrollspy, _scrollspy) && seccion == Section)
        {
            return;
        }

        Release();
        _scrollspy = scrollspy;
        Section = seccion;
        if (seccion is not null)
        {
            _scrollspy!.Register(this);
        }
    }

    /// <summary>Unregisters from the scrollspy.</summary>
    public void Release()
    {
        if (Section is not null)
        {
            _scrollspy?.Unregister(this);
        }
        Section = null;
        _scrollspy = null;
    }

    /// <summary>Id of the section of an <c>#id</c> anchor (unescaped), or <see langword="null"/> if it is not an anchor.</summary>
    internal static string? SectionOf(string? href) =>
        href is { Length: > 1 } && href[0] == '#' ? Uri.UnescapeDataString(href[1..]) : null;
}
