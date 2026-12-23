# Tables (#31)

`Table` and `DataTable<TItem>` replace the template's JavaScript table plugins:

| Template | Ph4Blazor |
|---|---|
| `.table` and modifiers | `Table` |
| List.js (`data-list`: sorting, search, filter, pagination, "View all") | `DataTable<TItem>` with `Items` |
| `advance-ajax-table.js` (remote data) | `DataTable<TItem>` with `ItemsProvider` |
| `bulk-select.js` (checkboxes and bulk actions) | `DataTable<TItem>` with `Selectable` and `BulkActions` |

Examples in the demo: `/tablas`.

## `Table`

Markup only: a `<table>` with the classes of `IStyleProvider.Table(...)` and, with `Responsive` (a `Breakpoint?`), the
`table-responsive[-{bp}]` container (`Breakpoint.ExtraSmall`: at all widths; in the Phoenix theme, with the theme's
scrollbar). Rows and cells are normal markup; to colour them, use `StyleProvider.TableVariant(Color)` and `TableActive()`.

```razor
<Table Striped="true" Hover="true" Small="true" Responsive="Breakpoint.ExtraSmall">
  <Caption>Users</Caption>
  <ChildContent>
    <thead><tr><th scope="col">Name</th>…</tr></thead>
    <tbody>
      <tr class="@Styles.TableVariant(Color.Warning)">…</tr>
    </tbody>
  </ChildContent>
</Table>
```

`Class`, `Style` and the other attributes go to the `<table>`; `WrapperClass` goes to the responsive container.

## `DataTable<TItem>`

```razor
<DataTable Items="personas" PageSize="5" ShowSearch="true" Selectable="true" @bind-SelectedItems="seleccion">
  <PropertyColumn Property="p => p.Nombre" />
  <PropertyColumn Property="p => p.Email" Filterable="true" />
  <PropertyColumn Property="p => p.Alta" Format="d" InitialSort="DataTableSortDirection.Descending" />
  <TemplateColumn Title="Status" SortBy="DataTableSort<Persona>.By(p => p.Estado)">
    <Badge Color="ColorDe(context.Estado)">@context.Estado</Badge>
  </TemplateColumn>
</DataTable>
```

### Columns

- `PropertyColumn` (`Property`, `Format`): the title and the key come from the property name (`Title`/`Key` change them);
  it sorts by the expression and searches and filters by the cell's text (on an `IQueryable`, with `Contains` if the
  property is a `string`).
- `TemplateColumn` (`ChildContent` with `context` = row): it sorts only with `SortBy`
  (`DataTableSort<TItem>.By(...).ThenBy(...)`) and searches only with `SearchValue`.
- Common: `Sortable`, `InitialSort`, `Searchable` (`true` by default), `Filterable` and `FilterPlaceholder` (a filter under
  the header), `Alignment`, `HeaderContent`, `HeaderClass`, `CellClass`.

### Data

- **`Items`** (`IEnumerable<TItem>`): it sorts, searches and paginates in memory. If it is an `IQueryable` (EF Core), the
  search, the filters, the sorting and the `Skip`/`Take` are translated into the query.
- **`ItemsProvider`** (`DataTableItemsProvider<TItem>`): the table requests each page with a
  `DataTableItemsProviderRequest<TItem>` (`StartIndex`, `Count` — `null` with "View all" —, `SortBy`, `SearchText`,
  `Filters`, `CancellationToken`), and the service returns a `DataTableItemsProviderResult<TItem>(filas, total)`.
  `request.ApplySorting(consulta)` applies the sort with the column expressions. Each request cancels the previous one; while
  it loads, the table carries `aria-busy` and, if it already had rows, they are dimmed (`p4b-data-table-loading`). With a
  method as the provider you must give the type: `<DataTable TItem="Pedido" ItemsProvider="ObtenerAsync">`.
- `RefreshDataAsync()` requests the data again; `ItemKey` identifies the rows (selection, `@key`).

### Sorting, search and pagination

`SortMode` (`Single`/`Multiple`: with several columns, the sort number appears next to the arrow). `ShowSearch` adds the
search box (`@bind-SearchText`, `Debounce`, `SearchPlaceholder`, `SearchLabel`). `PageSize` (0 = no paging),
`@bind-CurrentPage`, `ShowInfo` ("1 to 5 of 43 items"), `ShowViewAll` ("View all" / "View less"), `PaginationSize`,
`Alignment`. `PagerContent` (`DataTablePagerContext`) replaces the footer: `InfoText`, `CanGoPrevious`/`CanGoNext`,
`PreviousAsync`/`NextAsync`/`GoToPageAsync`, `ToggleShowAllAsync`, `PageHref` and `ShowAllHref` (with `UseQueryString`),
and `IsInteractive` (to avoid dead buttons in Static SSR).

`Virtualize` replaces the paging with Blazor's `Virtualize` (`ItemSize`, `OverscanCount`); it only works with
interactivity.

### Selection

`Selectable` adds the checkbox column (`ItemLabel` for its accessible name) with "select all rows on the page"
(indeterminate with a partial selection, through a minimal JS module). `@bind-SelectedItems` is kept when paging, sorting
or searching. While there are selected rows, `BulkActions` (`context` = the selection) replaces `ToolbarContent`.
`ClearSelectionAsync()` empties it.

### Render modes

| Mode | Behaviour |
|---|---|
| Static SSR without `UseQueryString` | first page with the initial sort; headers as text, and the search box, filters, checkboxes, paging and "View all" **disabled** |
| Static SSR with `UseQueryString` | the state goes in the URL (`sort=Nombre,-Edad`, `page=2` or `page=all`, `q=…`, `f.{key}=…`, with `QueryPrefix` for several tables on one page): headers and pages are links, and the search box and filters form a GET form. Selection stays disabled |
| Prerendering | the same markup as interactive, without JS |
| Interactive | everything runs on the client; with `UseQueryString`, each change updates the URL (`replace` in the search) and navigating reads it again |

## QuickGrid

**Revised decision (#88).** In #31 it was decided not to wrap `Microsoft.AspNetCore.Components.QuickGrid` (no selection or
filters, dead controls in Static SSR, isolated CSS and its own JS module). `DataTable<TItem>` remains the library's data
table, but QuickGrid now has an **optional integration** in a separate package,
`Phydelta.Ph4Blazor.Integrations.QuickGrid` (the core does not depend on QuickGrid), for those who already use it or need
its API (`ItemsProvider` with `GridItemsProviderRequest`, EF Core's `IAsyncQueryExecutor`, `ColumnOptions`, `Virtualize`,
`OnRowClick`):

| Component | What it is |
|---|---|
| `ThemedQuickGrid<TGridItem>` | `QuickGrid` with the classes of `IQuickGridStyleProvider.QuickGrid(...)` (`Striped`, `Hover`, `Bordered`, `Small`, `Color`…), `Responsive`, `ResizableColumns` and a localized empty state (`EmptyText`/`EmptyContent`) |
| `ThemedPropertyColumn<TGridItem, TProp>`, `ThemedTemplateColumn<TGridItem>` | QuickGrid columns with the localized options button, a sortable title as a link with the sort in the URL, and no options button in Static SSR (a different name, to avoid clashing with `PropertyColumn`/`TemplateColumn` of `DataTable`) |
| `ThemedPaginator` | Summary (`DataTableInfo`) and the theme's `Pagination` over a `PaginationState`, with the page in the URL |

```razor
<ThemedQuickGrid Items="medallas" Pagination="paginacion" Hover="true" Responsive="Breakpoint.ExtraSmall">
  <ThemedPropertyColumn Property="m => m.Pais" Title="Country" Sortable="true" />
  <ThemedPropertyColumn Property="m => m.Oros" Title="Gold" Sortable="true" Align="Align.End" />
</ThemedQuickGrid>
<ThemedPaginator State="paginacion" />
```

The styles (`p4b-quickgrid*`) are in the stylesheets of both themes (`Styles/ph4blazor/_quickgrid.scss` and the "QuickGrid
(#88)" section of `ph4blazor-compat.css`), not in the package: that way they use each theme's variables, go through its
RTL support, and `<ThemeHead />` already links them. Each selector starts with `table.p4b-quickgrid.quickgrid` and copies
the structure of QuickGrid's scoped rule, so it always wins over `[b-xxxx]` and over `.quickgrid[theme=default]` without
`!important`. `ThemedQuickGrid` passes `Theme="null"` so that the default theme is not loaded. Sort and options icons are
CSS masks with `currentColor`; the options panel is a dropdown menu; logical properties are used; columns are resizable
with `resize: horizontal` (no JS); and the original `Paginator` is available inside `QuickGridNativePaginator()`. An
unwrapped `QuickGrid` also takes on the look with `Class="@Styles.QuickGrid()"` and `Theme="@null"`.

The classes come from `IQuickGridStyleProvider`, an interface of the package itself that derives from `IStyleProvider`
(the core contract has no QuickGrid members). All its methods have default implementations built from the `Table` and
`DataTable*` classes of the theme, so a theme that already adapts `DataTable` (such as the Phoenix theme) has nothing to
do; to change only the QuickGrid classes, its provider also implements `IQuickGridStyleProvider` and defines those
methods. The `Styles.QuickGrid()`, `Styles.QuickGridNativePaginator()`… extensions (`QuickGridStyleProviderExtensions`)
work with any `IStyleProvider`.

**Sort and page in the URL.** QuickGrid 11 stores the sort and the page in the query string (`QueryParameterNameOptions`:
`sort`, `direction` and `page`, with an optional prefix). The sortable headers of the `Themed*` columns and the pages of
`ThemedPaginator` are links that compute that URL the same way QuickGrid does, so **sorting and paging also work in Static
SSR** and the state can be linked to. With several grids on the same page, each one needs its own prefix
(`QueryParameterNameOptions="@(new("pedidos-"))"`); `ThemedPaginator` takes the page name from the `ThemedQuickGrid` with
the same `PaginationState` (with the original `QuickGrid`, `QueryParameterName`). Column options, `OnRowClick` and
`Virtualize` need interactivity. QuickGrid's `EnableUrlBasedQuickGridNavigationAndSorting` switch, set to `false`, goes
back to the .NET 10 buttons (interactive only). Details are in the package's README, and examples are at `/tablas/quickgrid`
in the demo.

The headers of the `Themed*` columns are rendered by the package, without the scope attribute of QuickGrid's isolated CSS:
that is why the theme stylesheets also repeat its structural rules for `.col-title` (flex, the title at the end in
end-aligned columns, ellipsis, a link or button without a border).

| You need | Use |
|---|---|
| A static table with the theme's style | `Table` |
| Sorting, search, filters, paging, remote data, selection; Static SSR (state in the URL) | `DataTable<TItem>` |
| The QuickGrid API (EF Core, `ItemsProvider`, `ColumnOptions`, virtualization, `OnRowClick`) with the theme's look | `ThemedQuickGrid` (`Integrations.QuickGrid`) |

## Classes and styles

The classes come from the "Tables (#31)" block of `IStyleProvider` (`Table`, `TableResponsive`, `TableVariant`,
`TableActive`, `TableCaptionTop`, `DataTable*`). The library's own ones (`p4b-data-table*`: List.js sort arrows, the sort
number, the checkbox column and dimming while loading) are in `Styles/ph4blazor/_table.scss` (Phoenix theme) and in
`ph4blazor-compat.css` (Bootstrap theme).

## Texts

`DataTableSearchLabel`, `DataTableInfo`, `DataTableViewAll`, `DataTableViewLess`, `DataTableEmpty` (`EmptyText`),
`DataTableNoMatches` (`NoMatchesText`), `DataTableSelectAll` (`SelectAllLabel`), `DataTableSelectRow`,
`DataTableSelectedCount`, `DataTableFilterColumn`; also `SearchBoxPlaceholder` (`SearchPlaceholder`) and `Loading`.
See [localization.md](localization.md).
