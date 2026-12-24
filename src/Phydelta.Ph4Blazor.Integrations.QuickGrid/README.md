# Phydelta.Ph4Blazor.Integrations.QuickGrid

Optional integration of `Phydelta.Ph4Blazor` with **QuickGrid** (`Microsoft.AspNetCore.Components.QuickGrid`):
`QuickGrid` and its pagination with the look of the active theme, without adding dependencies to the
`Phydelta.Ph4Blazor` package.

It requires **.NET 11**, unlike the other packages, which also support .NET 10: it exposes QuickGrid features that .NET 10
does not have.

```sh
dotnet add package Phydelta.Ph4Blazor.Integrations.QuickGrid
```

```razor
@* _Imports.razor *@
@using Microsoft.AspNetCore.Components.QuickGrid
@using Phydelta.Ph4Blazor.Integrations.QuickGrid
```

Nothing needs to be registered and no CSS needs to be linked: the styles (`p4b-quickgrid*`) are in the stylesheets of
the Bootstrap theme, which `<ThemeHead />` already links.

## Usage

```razor
<ThemedQuickGrid Items="medallas" Pagination="paginacion" Hover="true" Responsive="Breakpoint.ExtraSmall">
    <ThemedPropertyColumn Property="m => m.Pais" Title="País" Sortable="true">
        <ColumnOptions>
            <input type="search" class="form-control" @bind="filtro" @bind:event="oninput" autofocus />
        </ColumnOptions>
    </ThemedPropertyColumn>
    <ThemedPropertyColumn Property="m => m.Oros" Title="Oros" Sortable="true" Align="Align.End" />
    <ThemedTemplateColumn Title="Total" SortBy="porTotal" Align="Align.End">@context.Total</ThemedTemplateColumn>
</ThemedQuickGrid>
<ThemedPaginator State="paginacion" />

@code {
    PaginationState paginacion = new() { ItemsPerPage = 10 };
    GridSort<Medalla> porTotal = GridSort<Medalla>.ByDescending(m => m.Total);
}
```

| Component | What it is |
|---|---|
| `ThemedQuickGrid<TGridItem>` | `QuickGrid` with the classes of `IQuickGridStyleProvider.QuickGrid(...)` (`Striped`, `StripedColumns`, `Hover`, `Bordered`, `Borderless`, `Small`, `Color`), `Responsive` (`Breakpoint?`)/`WrapperClass`, `ResizableColumns` and empty state (`EmptyContent`/`EmptyText`). The same parameters as `QuickGrid` (`Items`, `ItemsProvider`, `Pagination`, `QueryParameterNameOptions`, `OnRowClick`, `RowClass`, `Virtualize`, `ItemSize`, `OverscanCount`, `InitialItemIndex`, `AnchorMode`, `ItemComparer`, `ItemKey`, `Theme`) and its methods (`RefreshDataAsync`, `SortByColumnAsync`, `ShowColumnOptionsAsync`, `HideColumnOptionsAsync`, `ScrollToItemAsync`); `Grid` gives the inner `QuickGrid`. |
| `ThemedPropertyColumn<TGridItem, TProp>`, `ThemedTemplateColumn<TGridItem>` | The QuickGrid columns with the localized options button, the sortable title as a link with the sort order in the URL and, in Static SSR, without the options button. They have a different name because `Phydelta.Ph4Blazor` already has `PropertyColumn`/`TemplateColumn` (the `DataTable` ones). |
| `ThemedPaginator` | Summary ("1 to 10 of 93 items") and the theme's `Pagination` over a `PaginationState`, with the page in the URL (it takes the parameter name from the `ThemedQuickGrid`; with the original `QuickGrid`, `QueryParameterName`). |

## With the original `QuickGrid`

The theme stylesheets also style a bare `QuickGrid`, with the classes of the `QuickGridStyleProviderExtensions`
extensions and without QuickGrid's default theme:

```razor
@using Phydelta.Ph4Blazor.Integrations.QuickGrid
@inject IStyleProvider Styles

<QuickGrid Items="personas" Class="@Styles.QuickGrid(hover: true)" Theme="@null">
    <Microsoft.AspNetCore.Components.QuickGrid.PropertyColumn Property="p => p.Nombre" Sortable="true" />
</QuickGrid>
<div class="@Styles.QuickGridNativePaginator()"><Paginator State="paginacion" /></div>
```

The classes come from `IQuickGridStyleProvider` (derived from `IStyleProvider`), whose methods have a default
implementation built from those of `Table` and `DataTable*` in the theme. To change them, the theme's provider also
implements `IQuickGridStyleProvider` and defines the methods it changes.

## Sort and page in the URL

As in QuickGrid 11, the sort order and the page go in the query string (`?sort=País&direction=asc&page=2`): the sortable
headers and the pages of `ThemedPaginator` are links, so **sorting and paging also work in Static SSR** and each state
can be linked or reloaded. With several grids on the same page, give each one its own prefix so that they do not share
parameters:

```razor
<ThemedQuickGrid Items="pedidos" Pagination="paginacion" QueryParameterNameOptions="@(new("pedidos-"))">…</ThemedQuickGrid>
<ThemedPaginator State="paginacion" /> @* uses pedidos-page *@
```

Column options, `OnRowClick` and `Virtualize` **require interactivity**; in Static SSR the `Themed*` columns do not
render the options button. The QuickGrid switch `Microsoft.AspNetCore.Components.QuickGrid.EnableUrlBasedQuickGridNavigationAndSorting`
(`RuntimeHostConfigurationOption` set to `false`) goes back to the .NET 10 behavior: buttons that only work with
interactivity. Beware of `<FocusOnNavigate Selector="h1">` in the router: each click on a header or a page is a
navigation and moves the focus to the `<h1>`.

More in `docs/tables.md` in the repository.
