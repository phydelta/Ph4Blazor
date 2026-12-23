using Microsoft.AspNetCore.Components.QuickGrid;
using Phydelta.Ph4Blazor.Integrations.QuickGrid;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Tablas;

public partial class TablasQuickGrid
{
    private readonly PaginationState paginacionTipica = new() { ItemsPerPage = 15 };
    private readonly PaginationState paginacionFiltro = new() { ItemsPerPage = 10 };
    private readonly PaginationState paginacionRemota = new() { ItemsPerPage = 10 };
    private readonly PaginationState paginacionTamano = new() { ItemsPerPage = 10 };
    private readonly PaginationState paginacionPropia = new() { ItemsPerPage = 10 };
    private readonly PaginationState paginacionVacia = new() { ItemsPerPage = 5 };
    private readonly PaginationState paginacionOriginal = new() { ItemsPerPage = 5 };

    private readonly GridSort<Empleado> porApellido = GridSort<Empleado>.ByAscending(e => e.Apellido).ThenAscending(e => e.Nombre);
    private readonly GridSort<Empleado> porNombre = GridSort<Empleado>.ByAscending(e => e.Nombre);
    private readonly GridSort<Retirada> porProvincia = GridSort<Retirada>.ByAscending(r => r.Provincia);
    private readonly GridSort<Retirada> porCiudad = GridSort<Retirada>.ByAscending(r => r.Ciudad);
    private readonly GridSort<Retirada> porEmpresa = GridSort<Retirada>.ByAscending(r => r.Empresa);

    private ThemedQuickGrid<Retirada>? gridRemoto;
    private GridItemsProvider<Retirada> proveedorRetiradas = default!;
    private GridItemsProvider<Producto> proveedorProductos = default!;

    private string filtroPais = "";
    private int minTotal;
    private int maxTotal = 120;
    private string? filtroProvincia;
    private string? filtroEmpresa;
    private bool verNombre = true;
    private bool verNacimiento = true;
    private string ultimaAccion = "";

    // Medal tables with the country translated into the page's language (ADR-018), in OnInitialized.
    private IQueryable<Medallero> MedallerosQ = default!;

    // No page sets @rendermode: in Static SSR (with no assigned mode and no interactive renderer) the controls
    // of the page itself are disabled.
    private bool EsEstatico => AssignedRenderMode is null && !RendererInfo.IsInteractive;

    private IQueryable<Medallero> Medalleros => MedallerosQ;

    private IQueryable<Medallero> Top10 => MedallerosQ.Take(10);

    private IQueryable<Medallero> SinMedallas => MedallerosQ.Where(m => m.Total > 1000);

    private static IQueryable<Empleado> Empleados { get; } = DatosDeQuickGrid.Empleados.AsQueryable();

    private IQueryable<Medallero> MedallerosFiltrados => string.IsNullOrWhiteSpace(filtroPais)
        ? MedallerosQ
        : MedallerosQ.Where(m => m.Pais.Contains(filtroPais, StringComparison.CurrentCultureIgnoreCase));

    private IQueryable<Medallero> MedallerosPorTotal => MedallerosQ.Where(m => m.Total >= minTotal && m.Total <= maxTotal);

    protected override void OnInitialized()
    {
        // A single delegate (not one per render) so that the grid does not query again on each render.
        proveedorRetiradas = peticion => DatosDeQuickGrid.ObtenerRetiradasAsync(peticion, filtroProvincia, filtroEmpresa);
        proveedorProductos = peticion => DatosDeQuickGrid.ObtenerProductosAsync(peticion, T);
        MedallerosQ = DatosDeQuickGrid.Traducir(DatosDeQuickGrid.Medalleros, T).AsQueryable();
        paginacionPropia.TotalItemCountChanged += AlCambiarElTotal;
    }

    private void AlCambiarElTotal(object? sender, int? total) => _ = InvokeAsync(StateHasChanged);

    private Task RefrescarRemotoAsync() => gridRemoto?.RefreshDataAsync() ?? Task.CompletedTask;

    private static int Puesto(Medallero medallero) =>
        DatosDeQuickGrid.Medalleros.Count(m => m.Oros > medallero.Oros
            || (m.Oros == medallero.Oros && (m.Platas > medallero.Platas || (m.Platas == medallero.Platas && m.Bronces > medallero.Bronces)))) + 1;

    private static int Edad(DateOnly nacimiento)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var edad = hoy.Year - nacimiento.Year;
        return nacimiento.AddYears(edad) > hoy ? edad - 1 : edad;
    }

    private void Anotar(Empleado empleado, bool contratar) =>
        ultimaAccion = T["Anotar", T[contratar ? "Contratado" : "Despedido"], empleado.Nombre, empleado.Apellido];

    private static Phydelta.Ph4Blazor.Color ColorDelEstado(string estado) => estado switch
    {
        "EstadoTerminada" => Phydelta.Ph4Blazor.Color.Success,
        "EstadoPendiente" => Phydelta.Ph4Blazor.Color.Warning,
        _ => Phydelta.Ph4Blazor.Color.Info,
    };

    public void Dispose() => paginacionPropia.TotalItemCountChanged -= AlCambiarElTotal;

    private const string CodigoTipico = """
        <ThemedQuickGrid Items="FilteredMedals" Pagination="pagination" Hover="true" Responsive="Breakpoint.ExtraSmall"
                         QueryParameterNameOptions="@(new("tipico-"))">
            <ThemedTemplateColumn Title="Rank" Align="Align.End">@Rank(context)</ThemedTemplateColumn>
            <ThemedPropertyColumn Property="m => m.Country" Title="Country" Sortable="true">
                <ColumnOptions>
                    <input type="search" class="form-control form-control-sm" @bind="countryFilter" @bind:event="oninput"
                           placeholder="Search country..." aria-label="Search country" autofocus />
                </ColumnOptions>
            </ThemedPropertyColumn>
            <ThemedPropertyColumn Property="m => m.Gold" Title="Gold" Sortable="true" Align="Align.End" />
            <ThemedPropertyColumn Property="m => m.Silver" Title="Silver" Sortable="true" Align="Align.End" />
            <ThemedPropertyColumn Property="m => m.Bronze" Title="Bronze" Sortable="true" Align="Align.End" />
            <ThemedPropertyColumn Property="m => m.Total" Title="Total" Sortable="true" Align="Align.End"
                                  InitialSortDirection="SortDirection.Descending" IsDefaultSortColumn="true" />
        </ThemedQuickGrid>
        <ThemedPaginator State="pagination" />

        @code {
            PaginationState pagination = new() { ItemsPerPage = 15 };
            string countryFilter = "";
            IQueryable<MedalCount> medals = new List<MedalCount>
            {
                new("Spain", 18, 7, 4),
                new("Canada", 12, 9, 7),
                new("Japan", 20, 10, 12),
            }.AsQueryable();

            IQueryable<MedalCount> FilteredMedals => string.IsNullOrWhiteSpace(countryFilter)
                ? medals : medals.Where(m => m.Country.Contains(countryFilter, StringComparison.CurrentCultureIgnoreCase));

            int Rank(MedalCount medal) => medals.Count(m => m.Total > medal.Total) + 1;

            public record MedalCount(string Country, int Gold, int Silver, int Bronze)
            {
                public int Total => Gold + Silver + Bronze;
            }
        }
        """;

    private const string CodigoColumnas = """
        <ThemedQuickGrid Items="employees" Striped="true">
            <ThemedPropertyColumn Property="e => e.Id" Title="Id" Sortable="true" />
            <ThemedTemplateColumn Title="First name" SortBy="byName"><span translate="no">@context.FirstName</span></ThemedTemplateColumn>
            <ThemedPropertyColumn Property="e => e.LastName" Sortable="true" />
            <ThemedPropertyColumn Property="e => e.BirthDate" Title="Birth date" Format="yyyy-MM-dd" Sortable="true" />
            <ThemedPropertyColumn Property="e => Age(e.BirthDate)" Title="Age (years)" Sortable="true" Align="Align.End" />
        </ThemedQuickGrid>

        <h3 class="h5 mt-4">Template columns</h3>
        <ThemedQuickGrid Items="employees" Small="true">
            <ThemedTemplateColumn Title="Person" SortBy="bySurname">
                <span translate="no"><span class="fw-semibold">@context.LastName</span>, @context.FirstName</span>
            </ThemedTemplateColumn>
            <ThemedTemplateColumn Title="Actions" Align="Align.End">
                <Button Size="Size.Small" Variant="ButtonVariant.Subtle" Color="Color.Success" OnClick="() => Hire(context)">Hire</Button>
                <Button Size="Size.Small" Variant="ButtonVariant.Subtle" Color="Color.Danger" Class="ms-1" OnClick="() => Dismiss(context)">Dismiss</Button>
            </ThemedTemplateColumn>
        </ThemedQuickGrid>
        <p class="mb-0" role="status">@lastAction</p>

        <h3 class="h5 mt-4">Dynamic columns</h3>
        <ThemedQuickGrid Items="employees" Small="true">
            <ThemedPropertyColumn Property="e => e.Id" Title="Id" />
            @if (showName)
            {
                <ThemedTemplateColumn Title="Name"><span translate="no">@context.LastName, @context.FirstName</span></ThemedTemplateColumn>
            }
        </ThemedQuickGrid>

        @code {
            IQueryable<Employee> employees = new List<Employee>
            {
                new(1, "Alice", "Brown", new DateOnly(1985, 3, 14)),
                new(2, "Bob", "Taylor", new DateOnly(1979, 11, 2)),
                new(3, "Carol", "Davis", new DateOnly(1992, 7, 28)),
            }.AsQueryable();

            GridSort<Employee> bySurname = GridSort<Employee>.ByAscending(e => e.LastName).ThenAscending(e => e.FirstName);
            GridSort<Employee> byName = GridSort<Employee>.ByAscending(e => e.FirstName);
            bool showName = true;
            string lastAction = "";

            void Hire(Employee employee) => lastAction = $"Hired {employee.FirstName} {employee.LastName}.";

            void Dismiss(Employee employee) => lastAction = $"Dismissed {employee.FirstName} {employee.LastName}.";

            static int Age(DateOnly birthDate)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var age = today.Year - birthDate.Year;
                return birthDate.AddYears(age) > today ? age - 1 : age;
            }

            public record Employee(int Id, string FirstName, string LastName, DateOnly BirthDate);
        }
        """;

    private const string CodigoFiltrado = """
        <ThemedQuickGrid Items="MedalsByTotal" Pagination="pagination" Striped="true" Small="true">
            <ThemedPropertyColumn Property="m => m.Country" Title="Country" Sortable="true" />
            <ThemedPropertyColumn Property="m => m.Gold" Title="Gold" Sortable="true" Align="Align.End" />
            <ThemedPropertyColumn Property="m => m.Silver" Title="Silver" Sortable="true" Align="Align.End" />
            <ThemedPropertyColumn Property="m => m.Bronze" Title="Bronze" Sortable="true" Align="Align.End" />
            <ThemedPropertyColumn Property="m => m.Total" Title="Total" Sortable="true" Align="Align.End">
                <ColumnOptions>
                    <label class="form-label" for="min-total">Minimum: @minTotal</label>
                    <input id="min-total" type="range" class="form-range" min="0" max="120" @bind="minTotal" @bind:event="oninput" />
                    <label class="form-label" for="max-total">Maximum: @maxTotal</label>
                    <input id="max-total" type="range" class="form-range" min="0" max="120" @bind="maxTotal" @bind:event="oninput" />
                </ColumnOptions>
            </ThemedPropertyColumn>
        </ThemedQuickGrid>
        <ThemedPaginator State="pagination" />

        @code {
            PaginationState pagination = new() { ItemsPerPage = 10 };
            int minTotal;
            int maxTotal = 120;
            IQueryable<MedalCount> medals = new List<MedalCount>
            {
                new("Spain", 18, 7, 4),
                new("Canada", 12, 9, 7),
                new("Japan", 20, 10, 12),
            }.AsQueryable();

            IQueryable<MedalCount> MedalsByTotal => medals.Where(m => m.Total >= minTotal && m.Total <= maxTotal);

            public record MedalCount(string Country, int Gold, int Silver, int Bronze)
            {
                public int Total => Gold + Silver + Bronze;
            }
        }
        """;

    private const string CodigoRemoto = """
        @inject IShipmentApi api

        <ThemedQuickGrid @ref="grid" TGridItem="Shipment" ItemsProvider="provider" Pagination="pagination" Hover="true">
            <ThemedPropertyColumn Property="s => s.Id" Title="Id" Sortable="true" />
            <ThemedTemplateColumn Title="Province" SortBy="byProvince">
                <ChildContent><span translate="no">@context.Province</span></ChildContent>
                <ColumnOptions>
                    <input type="search" class="form-control form-control-sm" @bind="provinceFilter"
                           @bind:after="() => grid!.RefreshDataAsync()" autofocus />
                </ColumnOptions>
            </ThemedTemplateColumn>
            <ThemedTemplateColumn Title="City" SortBy="byCity"><span translate="no">@context.City</span></ThemedTemplateColumn>
            <ThemedTemplateColumn Title="Company" SortBy="byCompany"><span translate="no">@context.Company</span></ThemedTemplateColumn>
        </ThemedQuickGrid>
        <ThemedPaginator State="pagination">
            <SummaryTemplate><strong>@context.TotalItemCount?.ToString("N0")</strong> results</SummaryTemplate>
        </ThemedPaginator>

        @code {
            ThemedQuickGrid<Shipment>? grid;
            string? provinceFilter;
            PaginationState pagination = new() { ItemsPerPage = 10 };
            GridSort<Shipment> byProvince = GridSort<Shipment>.ByAscending(s => s.Province);
            GridSort<Shipment> byCity = GridSort<Shipment>.ByAscending(s => s.City);
            GridSort<Shipment> byCompany = GridSort<Shipment>.ByAscending(s => s.Company);
            GridItemsProvider<Shipment> provider = default!;

            protected override void OnInitialized() =>
                provider = async request =>
                {
                    // request.StartIndex, request.Count, request.GetSortByProperties(), request.CancellationToken
                    // IShipmentApi is your own service: SearchAsync returns one page of shipments and the total count.
                    var response = await api.SearchAsync(provinceFilter, request.StartIndex, request.Count, request.CancellationToken);
                    return GridItemsProviderResult.From(response.Items, response.Total);
                };

            public record Shipment(int Id, string Province, string City, string Company);
        }
        """;

    private const string CodigoPaginacion = """
        <select class="form-select form-select-sm w-auto" @bind="pagination.ItemsPerPage">
            <option>5</option>
            <option>10</option>
        </select>
        <ThemedQuickGrid Items="medals" Pagination="pagination" Small="true">
            <ThemedPropertyColumn Property="m => m.Country" Sortable="true" />
            <ThemedPropertyColumn Property="m => m.Gold" Sortable="true" />
        </ThemedQuickGrid>
        <ThemedPaginator State="pagination" ShowFirstLast="false" Size="Size.Small" />

        @* Custom pagination on the same PaginationState. *@
        @for (var i = 0; i <= pagination.LastPageIndex; i++)
        {
            var index = i;
            <Button OnClick="() => pagination.SetCurrentPageIndexAsync(index)">@(index + 1)</Button>
        }

        @code {
            private readonly PaginationState pagination = new() { ItemsPerPage = 5 };
            private readonly IQueryable<MedalCount> medals = new MedalCount[]
            {
                new("Norway", 16), new("Germany", 12), new("Canada", 11), new("United States", 9),
                new("Netherlands", 8), new("Sweden", 7),
            }.AsQueryable();

            protected override void OnInitialized() => pagination.TotalItemCountChanged += (_, _) => StateHasChanged();

            private record MedalCount(string Country, int Gold);
        }
        """;

    private const string CodigoVirtualizar = """
        <div style="height: 25rem; overflow-y: auto">
            <ThemedQuickGrid TGridItem="Product" ItemsProvider="GetProductsAsync" Virtualize="true" ItemSize="40" Small="true">
                <ThemedPropertyColumn Property="p => p.Name" Title="Product" Sortable="true" />
                <ThemedPropertyColumn Property="p => p.Category" Title="Category" Sortable="true" />
                <ThemedPropertyColumn Property="p => p.Start" Title="Start" Format="d" Sortable="true" />
                <ThemedPropertyColumn Property="p => p.End" Title="End" Format="d" />
                <ThemedPropertyColumn Property="p => p.Registered" Title="Registered" />
            </ThemedQuickGrid>
        </div>

        @code {
            readonly List<Product> products =
            [
                new("Keyboard", "Hardware", new DateOnly(2024, 1, 10), new DateOnly(2026, 1, 10), new DateOnly(2024, 1, 9)),
                new("Monitor", "Hardware", new DateOnly(2024, 3, 1), new DateOnly(2027, 3, 1), new DateOnly(2024, 2, 27)),
                new("Editor licence", "Software", new DateOnly(2025, 6, 15), new DateOnly(2026, 6, 15), new DateOnly(2025, 6, 14)),
            ];

            ValueTask<GridItemsProviderResult<Product>> GetProductsAsync(GridItemsProviderRequest<Product> request) =>
                ValueTask.FromResult(GridItemsProviderResult.From(
                    products.Skip(request.StartIndex).Take(request.Count).ToList(), products.Count));

            public record Product(string Name, string Category, DateOnly Start, DateOnly End, DateOnly Registered);
        }
        """;

    private const string CodigoEstilos = """
        @inject IStyleProvider Styles

        <ThemedQuickGrid Items="medals" Bordered="true" Hover="true" ResizableColumns="true" Responsive="Breakpoint.ExtraSmall"
                         RowClass="@(m => m.Gold >= 20 ? Styles.TableVariant(Color.Success) : null)">
            <ThemedPropertyColumn Property="m => m.Country" Title="Country" Sortable="true" />
            <ThemedPropertyColumn Property="m => m.Gold" Title="Gold" Sortable="true" Align="Align.End" />
            <ThemedPropertyColumn Property="m => m.Total" Title="Total" Sortable="true" Align="Align.Center" />
        </ThemedQuickGrid>

        <h3 class="h5 mt-4">Dark and compact</h3>
        <ThemedQuickGrid Items="medals" Color="Color.Dark" Small="true" Striped="true">
            <ThemedPropertyColumn Property="m => m.Country" Title="Country" />
            <ThemedPropertyColumn Property="m => m.Total" Title="Total" Align="Align.End" />
        </ThemedQuickGrid>

        @code {
            IQueryable<MedalCount> medals = new List<MedalCount>
            {
                new("Spain", 18, 7, 4),
                new("Canada", 12, 9, 7),
                new("Japan", 20, 10, 12),
            }.AsQueryable();

            public record MedalCount(string Country, int Gold, int Silver, int Bronze)
            {
                public int Total => Gold + Silver + Bronze;
            }
        }
        """;

    private const string CodigoVacio = """
        <ThemedQuickGrid Items="noMedals">
            <ChildContent>
                <ThemedPropertyColumn Property="m => m.Country" />
                <ThemedPropertyColumn Property="m => m.Gold" />
            </ChildContent>
            <EmptyContent><EmptyState Title="No medals" Description="No country meets the criteria." /></EmptyContent>
        </ThemedQuickGrid>

        @code {
            private readonly IQueryable<MedalCount> noMedals = Enumerable.Empty<MedalCount>().AsQueryable();

            private record MedalCount(string Country, int Gold);
        }
        """;

    private const string CodigoOriginal = """
        @inject IStyleProvider Styles

        <QuickGrid Items="medals" Pagination="pagination" Class="@Styles.QuickGrid(hover: true, small: true)" Theme="@null"
                   QueryParameterNameOptions="@(new("original-"))">
            <Microsoft.AspNetCore.Components.QuickGrid.PropertyColumn Property="m => m.Country" Title="Country" Sortable="true" />
            <Microsoft.AspNetCore.Components.QuickGrid.PropertyColumn Property="m => m.Gold" Title="Gold" Sortable="true" Align="Align.End" />
            <Microsoft.AspNetCore.Components.QuickGrid.PropertyColumn Property="m => m.Total" Title="Total" Sortable="true" Align="Align.End" />
        </QuickGrid>
        <div class="@Styles.QuickGridNativePaginator()" lang="en"><Paginator State="pagination" /></div>

        @code {
            PaginationState pagination = new() { ItemsPerPage = 5 };
            IQueryable<MedalCount> medals = new List<MedalCount>
            {
                new("Spain", 18, 7, 4),
                new("Canada", 12, 9, 7),
                new("Japan", 20, 10, 12),
            }.AsQueryable();

            public record MedalCount(string Country, int Gold, int Silver, int Bronze)
            {
                public int Total => Gold + Silver + Bronze;
            }
        }
        """;
}
