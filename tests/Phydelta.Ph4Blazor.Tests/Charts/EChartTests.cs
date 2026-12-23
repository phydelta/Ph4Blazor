using System.Text.Json.Nodes;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Charts;

namespace Phydelta.Ph4Blazor.Tests.Charts;

// EChart (#34): markup, parameters, simulated interop (create/setOption/events/theme/dispose) and render modes.
public class EChartTests : Ph4BlazorTestContext
{
    private BunitJSModuleInterop _modulo = default!;
    private BunitJSModuleInterop _handle = default!;

    private static readonly EChartOptions Opciones = new()
    {
        XAxis = [new() { Type = "category", Data = ["A", "B"] }],
        YAxis = [new() { Type = "value" }],
        Series = [new() { Id = "s", Type = EChartSeriesType.Bar, Data = EChartData.From([1.0, 2.0]) }],
    };

    private void ConfigurarJs()
    {
        _modulo = JSInterop.SetupModule(EChart.ModulePath);
        _handle = _modulo.SetupModule(EChart.CreateFunction, _ => true);
        _handle.SetupVoid(_ => true).SetVoidResult();
        _handle.Setup<bool>(EChart.RegisterMapFunction, _ => true).SetResult(true);
    }

    private IRenderedComponent<EChart> Renderizar(Action<ComponentParameterCollectionBuilder<EChart>>? parametros = null)
    {
        ConfigurarJs();
        return Render<EChart>(p => parametros?.Invoke(p));
    }

    private static IElement Lienzo(IRenderedComponent<EChart> cut) => cut.Find("[role=img]");

    private IReadOnlyList<JSRuntimeInvocation> Llamadas(string funcion) =>
        _handle.Invocations[funcion];

    private Dictionary<string, object?> Config() =>
        (Dictionary<string, object?>)_modulo.Invocations[EChart.CreateFunction][0].Arguments[2]!;

    [Fact]
    public void Container_Merges_Class_Style_Height_And_Attributes()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Id, "ventas")
            .Add(c => c.Class, "mb-3 p4b-chart")
            .Add(c => c.Style, "border: 1px solid red")
            .Add(c => c.Height, "400px")
            .AddUnmatched("data-prueba", "grafico"));

        var raiz = cut.Find("[data-prueba=grafico]");
        Assert.Equal("ventas", raiz.Id);
        raiz.ShouldHaveClasses("p4b-chart", "mb-3");
        raiz.ShouldHaveNoDuplicateClasses();
        Assert.Contains("height: 400px", raiz.GetAttribute("style"));
        Assert.Contains("border: 1px solid red", raiz.GetAttribute("style"));
        Lienzo(cut).ShouldHaveClasses("p4b-chart-canvas");
    }

    [Fact]
    public void Without_Height_Or_Style_Emits_No_Style()
    {
        var cut = Renderizar();
        Assert.Null(cut.Find(".p4b-chart").GetAttribute("style"));
    }

    [Fact]
    public void Canvas_Accessible_With_Name_By_Default_And_Own()
    {
        var cut = Renderizar();
        Lienzo(cut).ShouldHaveRole("img");
        Lienzo(cut).ShouldHaveAria("label", "Gráfico");

        cut.Render(p => p.Add(c => c.AriaLabel, "Ventas por mes"));
        Lienzo(cut).ShouldHaveAria("label", "Ventas por mes");
    }

    [Fact]
    public void Name_By_Default_In_English()
    {
        using var _ = new CulturaDePrueba("en-US");
        var cut = Renderizar();
        Lienzo(cut).ShouldHaveAria("label", "Chart");
        Assert.Equal("en-US", Config()["locale"]);
        Assert.Equal("Loading…", Config()["loadingText"]);
    }

    [Fact]
    public void Alternative_Content_Hidden_From_The_View_With_Interactivity()
    {
        var cut = Renderizar(p => p.AddChildContent("<table id=\"datos\"></table>"));
        var alternativo = cut.Find("#datos").ParentElement!;
        alternativo.ShouldHaveClasses("visually-hidden");
        Assert.Single(cut.FindAll("[role=img]"));
    }

    [Fact]
    public void Creates_The_Chart_After_The_First_Render_With_The_Options_And_The_Configuration()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Options, Opciones)
            .Add(c => c.Renderer, EChartRenderer.Svg)
            .Add(c => c.Loading, true)
            .Add(c => c.AutoDescription, true)
            .Add(c => c.Maps, [EChartMap.FromUrl("mundo", "datos/mundo.json")]));

        Assert.Single(_modulo.Invocations[EChart.CreateFunction]);
        var config = Config();
        Assert.Equal(Opciones.ToJson(), config["options"]);
        Assert.Equal(true, config["theme"]);
        Assert.Equal("svg", config["renderer"]);
        Assert.Equal(true, config["loading"]);
        Assert.Equal(true, config["aria"]);
        Assert.Equal("Cargando…", config["loadingText"]);
        Assert.Empty((string[])config["events"]!);
        var mapa = Assert.Single((Dictionary<string, object?>[])config["maps"]!);
        Assert.Equal("mundo", mapa["name"]);
        Assert.Equal("datos/mundo.json", mapa["url"]);
        Assert.True(cut.Instance.IsReady);

        // The element ECharts receives is the canvas, and the DotNetObjectReference is the component's.
        Assert.IsType<ElementReference>(_modulo.Invocations[EChart.CreateFunction][0].Arguments[0]);
        Assert.IsType<DotNetObjectReference<EChart.JsCallbacks>>(_modulo.Invocations[EChart.CreateFunction][0].Arguments[1]);
    }

    [Fact]
    public void Requests_The_Events_That_Have_Handler()
    {
        Renderizar(p => p
            .Add(c => c.OnClick, (EChartEventArgs _) => { })
            .Add(c => c.OnLegendSelectChanged, (EChartLegendSelectChangedEventArgs _) => { })
            .Add(c => c.Events, ["datazoom", "click"])
            .Add(c => c.OnEvent, (EChartEventArgs _) => { }));

        Assert.Equal(["click", "legendselectchanged", "datazoom"], (string[])Config()["events"]!);
    }

    [Fact]
    public void Events_Without_OnEvent_Are_Never_Listened()
    {
        Renderizar(p => p.Add(c => c.Events, ["datazoom"]));
        Assert.Empty((string[])Config()["events"]!);
    }

    [Fact]
    public void A_New_Instance_Of_Options_Is_Applied_With_setOption_Without_Recreating()
    {
        var cut = Renderizar(p => p.Add(c => c.Options, Opciones));

        cut.Render(p => p.Add(c => c.Options, Opciones));
        Assert.Empty(Llamadas(EChart.SetOptionFunction));

        var nuevas = new EChartOptions { Series = [new() { Id = "s", Data = EChartData.From([3.0]) }] };
        cut.Render(p => p.Add(c => c.Options, nuevas).Add(c => c.NotMerge, true));

        var llamada = Assert.Single(Llamadas(EChart.SetOptionFunction));
        Assert.Equal(nuevas.ToJson(), llamada.Arguments[0]);
        Assert.Equal(true, llamada.Arguments[1]);
        Assert.Single(_modulo.Invocations[EChart.CreateFunction]);
    }

    [Fact]
    public void Options_Null_Empties_The_Chart()
    {
        var cut = Renderizar(p => p.Add(c => c.Options, Opciones));
        cut.Render(p => p.Add(c => c.Options, (EChartOptions?)null));
        Assert.Single(Llamadas(EChart.ClearFunction));
    }

    [Fact]
    public void Loading_And_Events_Are_Updated()
    {
        var cut = Renderizar();
        cut.Render(p => p.Add(c => c.Loading, true).Add(c => c.LoadingText, "Un momento").Add(c => c.OnClick, (EChartEventArgs _) => { }));

        var carga = Assert.Single(Llamadas(EChart.SetLoadingFunction));
        Assert.Equal(true, carga.Arguments[0]);
        Assert.Equal("Un momento", carga.Arguments[1]);
        var eventos = Assert.Single(Llamadas(EChart.SetEventsFunction));
        Assert.Equal(["click"], (string[])eventos.Arguments[0]!);
    }

    [Fact]
    public async Task SetOptionAsync_Sends_Only_The_Changed_Parts()
    {
        var cut = Renderizar(p => p.Add(c => c.Options, Opciones));
        var cambio = new EChartOptions { Series = [new() { Id = "s", Data = EChartData.From([5.0]) }] };

        await cut.InvokeAsync(() => cut.Instance.SetOptionAsync(cambio, replaceMerge: ["series"]));
        await cut.InvokeAsync(() => cut.Instance.SetOptionAsync(new JsonObject { ["animation"] = false }, notMerge: true));

        var llamadas = Llamadas(EChart.SetOptionFunction);
        Assert.Equal(2, llamadas.Count);
        Assert.Equal(cambio.ToJson(), llamadas[0].Arguments[0]);
        Assert.Equal(false, llamadas[0].Arguments[1]);
        Assert.Equal(["series"], (string[])llamadas[0].Arguments[3]!);
        Assert.Equal("""{"animation":false}""", llamadas[1].Arguments[0]);
        Assert.Equal(true, llamadas[1].Arguments[1]);
    }

    [Fact]
    public async Task Actions_And_Maps()
    {
        var cut = Renderizar();

        await cut.InvokeAsync(() => cut.Instance.DispatchActionAsync(new JsonObject { ["type"] = "restore" }));
        await cut.InvokeAsync(cut.Instance.ResizeAsync);
        var registrado = await cut.InvokeAsync(() => cut.Instance.RegisterMapAsync(EChartMap.FromGeoJson("x", "{}")));

        Assert.Equal("""{"type":"restore"}""", Assert.Single(Llamadas(EChart.DispatchActionFunction)).Arguments[0]);
        Assert.Single(Llamadas(EChart.ResizeFunction));
        Assert.True(registrado);
        var mapa = Assert.Single(_handle.Invocations[EChart.RegisterMapFunction]);
        Assert.Equal(["x", "{}", null], mapa.Arguments);
    }

    [Fact]
    public async Task Click_Reaches_OnClick_With_The_Data_Of_The_Node()
    {
        EChartEventArgs? recibido = null;
        var cut = Renderizar(p => p.Add(c => c.OnClick, (EChartEventArgs e) => recibido = e));

        await cut.InvokeAsync(() => cut.Instance.OnChartEvent("click",
            """{"componentType":"series","seriesType":"graph","seriesIndex":0,"name":"Nota 1","dataIndex":3,"dataType":"node","data":{"id":"n3","name":"Nota 1","ruta":"/a.md"},"value":7}"""));

        Assert.NotNull(recibido);
        Assert.Equal("click", recibido.EventName);
        Assert.Equal("graph", recibido.SeriesType);
        Assert.Equal("Nota 1", recibido.Name);
        Assert.Equal(3, recibido.DataIndex);
        Assert.Equal("node", recibido.DataType);
        Assert.Equal("n3", recibido.DataId);
        Assert.Equal("/a.md", recibido.Data!.Value.GetProperty("ruta").GetString());
        Assert.Equal(7, recibido.Value!.Value.GetInt32());
    }

    [Fact]
    public async Task Event_With_Unexpected_Fields_Keeps_Raw()
    {
        EChartEventArgs? recibido = null;
        var cut = Renderizar(p => p
            .Add(c => c.Events, ["datazoom"])
            .Add(c => c.OnEvent, (EChartEventArgs e) => recibido = e));

        await cut.InvokeAsync(() => cut.Instance.OnChartEvent("datazoom", """{"start":10,"end":90,"name":5}"""));

        Assert.NotNull(recibido);
        Assert.Equal("datazoom", recibido.EventName);
        Assert.Equal(10, recibido.Raw.GetProperty("start").GetInt32());
        Assert.Null(recibido.DataId);
    }

    [Fact]
    public async Task Change_Of_Legend()
    {
        EChartLegendSelectChangedEventArgs? recibido = null;
        var cut = Renderizar(p => p.Add(c => c.OnLegendSelectChanged, (EChartLegendSelectChangedEventArgs e) => recibido = e));

        await cut.InvokeAsync(() => cut.Instance.OnChartEvent("legendselectchanged",
            """{"name":"Áreas","selected":{"Proyectos":true,"Áreas":false},"type":"legendselectchanged"}"""));

        Assert.NotNull(recibido);
        Assert.Equal("Áreas", recibido.Name);
        Assert.False(recibido.Selected["Áreas"]);
        Assert.True(recibido.Selected["Proyectos"]);
    }

    [Fact]
    public async Task On_Switch_To_Dark_Recalculates_The_Theme()
    {
        var cut = Renderizar();
        var tema = Services.GetRequiredService<ThemeState>();

        await cut.InvokeAsync(() => tema.ApplyClientState(
            ThemeSettingsSerializer.Serialize(tema.Settings with { ColorScheme = ColorScheme.Dark }), prefersDark: false));
        cut.WaitForAssertion(() => Assert.Single(Llamadas(EChart.RefreshThemeFunction)));

        // A change that does not touch the scheme (e.g. RTL) does not recalculate.
        await cut.InvokeAsync(() => tema.ApplyClientState(
            ThemeSettingsSerializer.Serialize(tema.Settings with { IsRtl = true }), prefersDark: false));
        Assert.Single(Llamadas(EChart.RefreshThemeFunction));
    }

    [Fact]
    public async Task Dispose_Releases_The_Chart_And_Stops_Following_The_Current_Theme()
    {
        var cut = Renderizar();
        var tema = Services.GetRequiredService<ThemeState>();

        await cut.InvokeAsync(cut.Instance.DisposeAsync().AsTask);
        await cut.InvokeAsync(() => tema.ApplyClientState(
            ThemeSettingsSerializer.Serialize(tema.Settings with { ColorScheme = ColorScheme.Dark }), prefersDark: false));

        Assert.Single(Llamadas(EChart.DisposeFunction));
        Assert.Empty(Llamadas(EChart.RefreshThemeFunction));
        Assert.False(cut.Instance.IsReady);
        await cut.InvokeAsync(cut.Instance.DisposeAsync().AsTask); // idempotent
    }

    [Fact]
    public async Task Dispose_Tolerates_The_Closed_Circuit()
    {
        _modulo = JSInterop.SetupModule(EChart.ModulePath);
        _handle = _modulo.SetupModule(EChart.CreateFunction, _ => true);
        _handle.SetupVoid(_ => true).SetException(new JSDisconnectedException("cerrado"));
        var cut = Render<EChart>();

        await cut.InvokeAsync(cut.Instance.DisposeAsync().AsTask);
    }

    [Fact]
    public void Static_SSR_Without_JS_Placeholder_Of_Same_Size()
    {
        UsarStaticSsr();
        var cut = Render<EChart>(p => p.Add(c => c.Options, Opciones).Add(c => c.Height, "200px"));

        Assert.Empty(JSInterop.Invocations);
        Lienzo(cut).ShouldHaveClasses("p4b-chart-canvas", "bg-body-tertiary", "rounded");
        Lienzo(cut).ShouldHaveAria("label", "Gráfico");
        Assert.Contains("height: 200px", cut.Find(".p4b-chart").GetAttribute("style"));
    }

    [Fact]
    public void Static_SSR_With_Alternative_Content_Shows_It_Instead_Of_The_Chart()
    {
        UsarStaticSsr();
        var cut = Render<EChart>(p => p
            .Add(c => c.Class, "mb-3")
            .AddChildContent("<table id=\"datos\"></table>"));

        Assert.Empty(JSInterop.Invocations);
        Assert.Empty(cut.FindAll("[role=img]"));
        var raiz = cut.Find(".p4b-chart");
        raiz.ShouldHaveClasses("p4b-chart", "p4b-chart-fallback", "mb-3");
        Assert.Single(cut.FindAll(".p4b-chart-fallback > #datos"));
    }

    [Fact]
    public void Prerender_Same_Markup_As_In_Interactive_And_Without_JS()
    {
        UsarPrerender();
        var prerender = Render<EChart>(p => p
            .SetAssignedRenderMode(RenderMode.InteractiveServer)
            .Add(c => c.Options, Opciones)
            .AddChildContent("<p>datos</p>"));
        Assert.Empty(JSInterop.Invocations);

        Assert.Equal("p4b-chart-canvas", Lienzo(prerender).GetAttribute("class"));
        prerender.Find("p").ParentElement!.ShouldHaveClasses("visually-hidden");
    }
}
