using System.Globalization;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// File manager (#42): the contents of a folder as tiles (<see cref="FileManagerView.Grid"/>) or as a table with name,
/// size and date (<see cref="FileManagerView.List"/>), with icons by type, sorting, selection and a toolbar.
/// </summary>
/// <typeparam name="TItem">Type of the files and folders.</typeparam>
/// <remarks>
/// <para>The data comes from the accessors <c>Item*</c>; the component does not navigate: opening an item
/// (<see cref="OnItemOpen"/> or the link of <see cref="ItemHref"/>) is the consumer's, who changes <see cref="Items"/>
/// (and the <see cref="Breadcrumb"/> of <see cref="ToolbarContent"/>, if there is one) when entering a folder.</para>
/// <para>The folders go first; then the files by the column chosen in the header of the list (by name, by default).
/// With <see cref="Sortable"/> set to <see langword="false"/>, the order of <see cref="Items"/> is kept as it is. The icon is a folder or depends on the extension (image, video, audio, archive, code, document);
/// <see cref="ItemIcon"/> replaces it.</para>
/// <para>Render modes: in Static SSR the links of <see cref="ItemHref"/> work; the change of view, the sorting, the check
/// boxes and the items that only have <see cref="OnItemOpen"/> are rendered disabled.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container (<c>role="region"</c>).</para>
/// </remarks>
public partial class FileManager<TItem>
{
    private static readonly string[] Imagenes = [".png", ".jpg", ".jpeg", ".gif", ".svg", ".webp", ".bmp", ".avif"];
    private static readonly string[] Videos = [".mp4", ".mov", ".avi", ".mkv", ".webm"];
    private static readonly string[] Audios = [".mp3", ".wav", ".ogg", ".flac", ".m4a"];
    private static readonly string[] Comprimidos = [".zip", ".rar", ".7z", ".tar", ".gz"];
    private static readonly string[] Codigo = [".cs", ".razor", ".js", ".ts", ".json", ".html", ".css", ".scss", ".xml", ".py", ".sql"];
    private static readonly string[] Documentos = [".txt", ".md", ".pdf", ".doc", ".docx", ".odt", ".rtf", ".csv", ".xls", ".xlsx"];

    private FileManagerSortColumn _sortBy = FileManagerSortColumn.Name;
    private bool _descending;

    /// <summary>Files and folders of the current folder.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<TItem> Items { get; set; } = default!;

    /// <summary>Name of an item (with its extension, which decides the icon).</summary>
    [Parameter, EditorRequired] public Func<TItem, string> ItemName { get; set; } = default!;

    /// <summary>Whether an item is a folder.</summary>
    [Parameter] public Func<TItem, bool>? ItemIsFolder { get; set; }

    /// <summary>Size of a file in bytes.</summary>
    [Parameter] public Func<TItem, long?>? ItemSize { get; set; }

    /// <summary>Date of modification of an item.</summary>
    [Parameter] public Func<TItem, DateTimeOffset?>? ItemModified { get; set; }

    /// <summary>Destination of an item (a link; also in Static SSR). Validate it if it comes from outside (no <c>javascript:</c>).</summary>
    [Parameter] public Func<TItem, string?>? ItemHref { get; set; }

    /// <summary>Icon of an item; replaces the one by type.</summary>
    [Parameter] public RenderFragment<TItem>? ItemIcon { get; set; }

    /// <summary>Stable and unique key of an item (<c>@key</c> and selection). Without it, the item itself.</summary>
    [Parameter] public Func<TItem, object>? ItemKey { get; set; }

    /// <summary>Raised when an item is opened (click on its name).</summary>
    [Parameter] public EventCallback<TItem> OnItemOpen { get; set; }

    /// <summary>How the items are shown (<c>@bind-View</c>; tiles by default).</summary>
    [Parameter] public FileManagerView View { get; set; }

    /// <summary>Raised when the view is changed with the buttons of the toolbar.</summary>
    [Parameter] public EventCallback<FileManagerView> ViewChanged { get; set; }

    /// <summary>Whether the toolbar has the buttons to change the view (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowViewToggle { get; set; } = true;

    /// <summary>
    /// Whether the items are sorted (folders first, then by the column chosen in the headers of the list; default
    /// <see langword="true"/>). With <see langword="false"/>, the order of <see cref="Items"/>.
    /// </summary>
    [Parameter] public bool Sortable { get; set; } = true;

    /// <summary>Whether the items have a check box (and the list, one to select all).</summary>
    [Parameter] public bool Selectable { get; set; }

    /// <summary>Selected items (<c>@bind-SelectedItems</c>).</summary>
    [Parameter] public IReadOnlyCollection<TItem>? SelectedItems { get; set; }

    /// <summary>Raised when the selection changes.</summary>
    [Parameter] public EventCallback<IReadOnlyCollection<TItem>> SelectedItemsChanged { get; set; }

    /// <summary>Left part of the toolbar (a <see cref="Breadcrumb"/> with the path, buttons to upload or create a folder…).</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>Text of an empty folder. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerEmpty"/>).</summary>
    [Parameter] public string? EmptyText { get; set; }

    /// <summary>Content of an empty folder; replaces <see cref="EmptyText"/>.</summary>
    [Parameter] public RenderFragment? EmptyContent { get; set; }

    /// <summary>Formats the date of modification; by default, the culture's general format (<c>g</c>).</summary>
    [Parameter] public Func<DateTimeOffset, string>? ModifiedFormatter { get; set; }

    /// <summary>Accessible name of the container. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Accessible name of the group of view buttons. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerViewLabel"/>).</summary>
    [Parameter] public string? ViewLabel { get; set; }

    /// <summary>Name of the tiles button. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerGridView"/>).</summary>
    [Parameter] public string? GridViewLabel { get; set; }

    /// <summary>Name of the list button. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerListView"/>).</summary>
    [Parameter] public string? ListViewLabel { get; set; }

    /// <summary>Accessible name of the check box to select all. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerSelectAll"/>).</summary>
    [Parameter] public string? SelectAllLabel { get; set; }

    /// <summary>Header of the name column. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerName"/>).</summary>
    [Parameter] public string? NameText { get; set; }

    /// <summary>Header of the size column. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerSize"/>).</summary>
    [Parameter] public string? SizeText { get; set; }

    /// <summary>Header of the date column. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerModified"/>).</summary>
    [Parameter] public string? ModifiedText { get; set; }

    /// <summary>Detail of a folder in the tiles. Without it, the localized one (<see cref="Ph4TextKeys.FileManagerFolder"/>).</summary>
    [Parameter] public string? FolderText { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        ArgumentNullException.ThrowIfNull(Items);
        ArgumentNullException.ThrowIfNull(ItemName);
    }

    private bool IsFolder(TItem item) => ItemIsFolder?.Invoke(item) ?? false;

    private object KeyOf(TItem item) => ItemKey?.Invoke(item) ?? (object?)item ?? string.Empty;

    private string? SizeOf(TItem item) => ItemSize?.Invoke(item) is { } tamano ? FileSizes.Format(tamano, Culture) : null;

    private string? DetailOf(TItem item) => IsFolder(item) ? FolderText ?? GetText(Ph4TextKeys.FileManagerFolder) : SizeOf(item);

    private string FormatModified(DateTimeOffset fecha) => ModifiedFormatter?.Invoke(fecha) ?? fecha.ToString("g", Culture);

    private bool IsSelected(TItem item)
    {
        if (SelectedItems is null || SelectedItems.Count == 0)
        {
            return false;
        }

        var clave = KeyOf(item);
        return SelectedItems.Any(s => Equals(KeyOf(s), clave));
    }

    private List<TItem> Sorted()
    {
        var comparador = Comparer<TItem>.Create((a, b) =>
        {
            var carpetas = IsFolder(b).CompareTo(IsFolder(a));
            if (carpetas != 0)
            {
                return carpetas;
            }

            var resultado = _sortBy switch
            {
                FileManagerSortColumn.Size => Nullable.Compare(ItemSize?.Invoke(a), ItemSize?.Invoke(b)),
                FileManagerSortColumn.Modified => Nullable.Compare(ItemModified?.Invoke(a), ItemModified?.Invoke(b)),
                _ => 0,
            };
            if (resultado == 0)
            {
                resultado = Culture.CompareInfo.Compare(ItemName(a), ItemName(b), CompareOptions.IgnoreCase);
            }

            return _descending ? -resultado : resultado;
        });

        // OrderBy is stable: items with equal names keep the order of Items.
        return Sortable ? [.. Items.Order(comparador)] : [.. Items];
    }

    private RenderFragment IconOf(TItem item)
    {
        if (ItemIcon is not null)
        {
            return ItemIcon(item);
        }

        if (IsFolder(item))
        {
            return AppIcons.Folder;
        }

        var extension = Path.GetExtension(ItemName(item)).ToLowerInvariant();
        return extension switch
        {
            _ when Imagenes.Contains(extension) => AppIcons.Image,
            _ when Videos.Contains(extension) => AppIcons.Film,
            _ when Audios.Contains(extension) => AppIcons.Music,
            _ when Comprimidos.Contains(extension) => AppIcons.Archive,
            _ when Codigo.Contains(extension) => AppIcons.Code,
            _ when Documentos.Contains(extension) => AppIcons.FileText,
            _ => AppIcons.File,
        };
    }

    private void SortBy(FileManagerSortColumn columna)
    {
        _descending = _sortBy == columna && !_descending;
        _sortBy = columna;
    }

    private async Task SetViewAsync(FileManagerView vista)
    {
        if (View == vista)
        {
            return;
        }

        View = vista;
        await ViewChanged.InvokeAsync(vista);
    }

    private Task ToggleAllAsync(List<TItem> items, ChangeEventArgs e) =>
        SelectedItemsChanged.InvokeAsync(e.Value is true ? [.. items] : []);

    private Task ToggleAsync(TItem item, ChangeEventArgs e)
    {
        var clave = KeyOf(item);
        var seleccion = (SelectedItems ?? []).Where(s => !Equals(KeyOf(s), clave)).ToList();
        if (e.Value is true)
        {
            seleccion.Add(item);
        }

        return SelectedItemsChanged.InvokeAsync(seleccion);
    }
}
