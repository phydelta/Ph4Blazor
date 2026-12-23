namespace Phydelta.Ph4Blazor;

/// <summary>How a <see cref="FileManager{TItem}"/> shows the files.</summary>
public enum FileManagerView
{
    /// <summary>Tiles with a large icon.</summary>
    Grid,

    /// <summary>Table with name, size and date of modification.</summary>
    List,
}

/// <summary>Column by which a <see cref="FileManager{TItem}"/> sorts the files (the folders always go first).</summary>
public enum FileManagerSortColumn
{
    /// <summary>By name, without case and with the culture's rules.</summary>
    Name,

    /// <summary>By size.</summary>
    Size,

    /// <summary>By date of modification.</summary>
    Modified,
}
