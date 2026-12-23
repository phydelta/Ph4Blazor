using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Integrations.Diagrams;

namespace Phydelta.Ph4Blazor.Tests.IntegrationDiagrams;

// MermaidDiagram (#126): markup, accessibility, simulated interop (create/render/setOptions/theme/export/dispose),
// errors, wait between changes and render modes. The real drawing (Mermaid and the CSP) is tested by the demo's E2E tests.
public class MermaidDiagramTests : Ph4BlazorTestContext
{
    private const string Flujo = "flowchart LR\n  A[Inicio] --> B[Fin]";

    private BunitJSModuleInterop _modulo = default!;
    private BunitJSModuleInterop _handle = default!;

    private void ConfigurarJs(MermaidRenderResult? resultado = null)
    {
        _modulo = JSInterop.SetupModule(MermaidDiagram.ModulePath);
        _handle = _modulo.SetupModule(MermaidDiagram.CreateFunction, _ => true);
        _handle.SetupVoid(_ => true).SetVoidResult();
        var ok = resultado ?? new MermaidRenderResult { Ok = true, DiagramType = "flowchart-v2" };
        _handle.Setup<MermaidRenderResult>(MermaidDiagram.RenderFunction, _ => true).SetResult(ok);
        _handle.Setup<MermaidRenderResult>(MermaidDiagram.RefreshThemeFunction, _ => true).SetResult(ok);
        _handle.Setup<bool>(_ => true).SetResult(true);
    }

    private IRenderedComponent<MermaidDiagram> Renderizar(
        Action<ComponentParameterCollectionBuilder<MermaidDiagram>>? parametros = null, MermaidRenderResult? resultado = null)
    {
        ConfigurarJs(resultado);
        return Render<MermaidDiagram>(p =>
        {
            p.Add(c => c.Definition, Flujo).Add(c => c.RenderDelay, TimeSpan.Zero);
            parametros?.Invoke(p);
        });
    }

    private static IElement Lienzo(IRenderedComponent<MermaidDiagram> cut) => cut.Find(".p4b-mermaid-canvas");

    private IReadOnlyList<JSRuntimeInvocation> Llamadas(string funcion) => _handle.Invocations[funcion];

    private Dictionary<string, object?> Opciones() =>
        (Dictionary<string, object?>)_modulo.Invocations[MermaidDiagram.CreateFunction][0].Arguments[2]!;

    [Fact]
    public void Container_Merges_Id_Class_Style_And_Attributes()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Id, "flujo")
            .Add(c => c.Class, "mb-3")
            .Add(c => c.Style, "max-width: 40rem")
            .AddUnmatched("data-prueba", "diagrama"));

        var raiz = cut.Find("[data-prueba=diagrama]");
        Assert.Equal("flujo", raiz.Id);
        raiz.ShouldHaveClasses("p4b-mermaid", "mb-3");
        raiz.ShouldHaveNoDuplicateClasses();
        Assert.Contains("max-width: 40rem", raiz.GetAttribute("style"));
    }

    [Fact]
    public void Creates_The_Diagram_After_The_First_Render_And_Draws_It()
    {
        var cut = Renderizar();

        Assert.Single(_modulo.Invocations[MermaidDiagram.CreateFunction]);
        Assert.Equal("auto", Opciones()["theme"]);
        Assert.Equal(false, Opciones()["clickable"]);
        Assert.Null(Opciones()["themeVariables"]);
        var render = Assert.Single(Llamadas(MermaidDiagram.RenderFunction));
        Assert.Equal(Flujo, render.Arguments[0]);
        Assert.True(cut.Instance.IsReady);
        Assert.Null(cut.Instance.Error);
    }

    [Fact]
    public void Gap_With_The_Hidden_Text_Until_It_Is_Drawn()
    {
        ConfigurarJs();
        _handle.Setup<MermaidRenderResult>(MermaidDiagram.RenderFunction, _ => true); // no result yet: still drawing
        var cut = Render<MermaidDiagram>(p => p.Add(c => c.Definition, Flujo));

        Lienzo(cut).ShouldHaveClasses("p4b-mermaid-canvas", "p4b-mermaid-placeholder");
        var oculto = cut.Find("pre.visually-hidden");
        Assert.Equal(Flujo, oculto.TextContent);
    }

    [Fact]
    public void Drawn_Removes_The_Gap_And_The_Hidden_Text_And_Notifies()
    {
        var dibujados = 0;
        var cut = Renderizar(p => p.Add(c => c.OnRendered, () => dibujados++));

        Assert.Equal("p4b-mermaid-canvas", Lienzo(cut).GetAttribute("class"));
        Assert.Empty(cut.FindAll("pre"));
        Assert.Equal(1, dibujados);
    }

    [Fact]
    public void Accessible_As_Image_With_Name_By_Default_Title_And_Description()
    {
        var cut = Renderizar();
        Lienzo(cut).ShouldHaveRole("img");
        Lienzo(cut).ShouldHaveAria("label", "Diagrama");
        Assert.Null(Lienzo(cut).GetAttribute("aria-describedby"));

        cut.Render(p => p.Add(c => c.Title, "Proceso de alta").Add(c => c.Description, "Del alta al guardado."));
        Lienzo(cut).ShouldHaveAria("label", "Proceso de alta");
        var descripcion = cut.Find("#" + Lienzo(cut).GetAttribute("aria-describedby"));
        Assert.Equal("Del alta al guardado.", descripcion.TextContent);
        descripcion.ShouldHaveClasses("visually-hidden");
    }

    [Fact]
    public void Without_Title_Uses_accTitle_And_accDescr_Of_Text()
    {
        var cut = Renderizar(resultado: new MermaidRenderResult { Ok = true, Title = "Flujo", Description = "Dos pasos." });

        Lienzo(cut).ShouldHaveAria("label", "Flujo");
        Assert.Equal("Dos pasos.", cut.Find("#" + Lienzo(cut).GetAttribute("aria-describedby")).TextContent);
    }

    [Fact]
    public void Texts_In_English()
    {
        using var _ = new CulturaDePrueba("en-US");
        var cut = Renderizar(p => p.Add(c => c.ShowToolbar, true));

        Lienzo(cut).ShouldHaveAria("label", "Diagram");
        cut.Find("[role=toolbar]").ShouldHaveAria("label", "Diagram actions");
        Assert.Equal(["Copy code", "Download SVG", "Download PNG"], cut.FindAll("[role=toolbar] button").Select(b => b.TextContent.Trim()));
    }

    [Fact]
    public void Syntax_Error_Is_Shown_With_Its_Line_Number_And_Users_Notified()
    {
        MermaidErrorEventArgs? recibido = null;
        var cut = Renderizar(
            p => p.Add(c => c.OnError, (MermaidErrorEventArgs e) => recibido = e),
            new MermaidRenderResult { Ok = false, Message = "Parse error on line 3", Line = 3 });

        var alerta = cut.Find("[role=alert]");
        alerta.ShouldHaveClasses("alert", "p4b-mermaid-error");
        Assert.Contains("Error en el diagrama (línea 3)", alerta.TextContent);
        Assert.Contains("Parse error on line 3", alerta.TextContent);
        Assert.Equal(new MermaidErrorEventArgs("Parse error on line 3", 3), recibido);
        Assert.Equal(recibido, cut.Instance.Error);
    }

    [Fact]
    public void Error_Without_Line_And_ShowErrors_False()
    {
        var cut = Renderizar(resultado: new MermaidRenderResult { Ok = false, Message = "No diagram type detected" });
        Assert.Contains("Error en el diagrama:", cut.Find("[role=alert]").TextContent);

        cut.Render(p => p.Add(c => c.ShowErrors, false));
        Assert.Empty(cut.FindAll("[role=alert]"));
        Assert.NotNull(cut.Instance.Error);
    }

    [Fact]
    public void Error_Of_The_JS_Module_Is_Treated_As_Diagram_Error()
    {
        ConfigurarJs();
        _handle.Setup<MermaidRenderResult>(MermaidDiagram.RenderFunction, _ => true).SetException(new JSException("ELK no incluido"));
        var cut = Render<MermaidDiagram>(p => p.Add(c => c.Definition, Flujo));

        Assert.Contains("ELK no incluido", cut.Find("[role=alert]").TextContent);
    }

    [Fact]
    public void Text_Change_Without_Waiting_Redraws_The_Diagram_Again()
    {
        var cut = Renderizar();
        cut.Render(p => p.Add(c => c.Definition, "sequenceDiagram\n  A->>B: Hola"));

        cut.WaitForAssertion(() => Assert.Equal(2, Llamadas(MermaidDiagram.RenderFunction).Count));
        Assert.Equal("sequenceDiagram\n  A->>B: Hola", Llamadas(MermaidDiagram.RenderFunction)[1].Arguments[0]);

        // The same text is not drawn again.
        cut.Render(p => p.Add(c => c.Definition, "sequenceDiagram\n  A->>B: Hola"));
        Assert.Equal(2, Llamadas(MermaidDiagram.RenderFunction).Count);
    }

    [Fact]
    public async Task With_Wait_Does_Not_Draw_Until_Time_Elapses_Or_Requested()
    {
        ConfigurarJs();
        var cut = Render<MermaidDiagram>(p => p.Add(c => c.Definition, Flujo).Add(c => c.RenderDelay, TimeSpan.FromHours(1)));
        Assert.Single(Llamadas(MermaidDiagram.RenderFunction)); // the first one does not wait.

        cut.Render(p => p.Add(c => c.Definition, "pie\n  \"A\" : 1"));
        cut.Render(p => p.Add(c => c.Definition, "pie\n  \"A\" : 2"));
        Assert.Single(Llamadas(MermaidDiagram.RenderFunction));

        await cut.InvokeAsync(cut.Instance.RenderAsync);
        Assert.Equal(2, Llamadas(MermaidDiagram.RenderFunction).Count);
        Assert.Equal("pie\n  \"A\" : 2", Llamadas(MermaidDiagram.RenderFunction)[1].Arguments[0]);
    }

    [Fact]
    public void Theme_Change_Or_Variables_Change_Sends_The_Options_And_Redraws_It_Again()
    {
        var cut = Renderizar();
        var variables = new Dictionary<string, string> { ["primaryColor"] = "#fff" };

        cut.Render(p => p.Add(c => c.Theme, MermaidTheme.Forest));
        var opciones = (Dictionary<string, object?>)Assert.Single(Llamadas(MermaidDiagram.SetOptionsFunction)).Arguments[0]!;
        Assert.Equal("forest", opciones["theme"]);
        Assert.Equal(2, Llamadas(MermaidDiagram.RenderFunction).Count);

        cut.Render(p => p.Add(c => c.ThemeVariables, variables));
        Assert.Equal(2, Llamadas(MermaidDiagram.SetOptionsFunction).Count);
        Assert.Same(variables, ((Dictionary<string, object?>)Llamadas(MermaidDiagram.SetOptionsFunction)[1].Arguments[0]!)["themeVariables"]);

        // Same parameters: nothing.
        cut.Render(p => p.Add(c => c.ThemeVariables, variables));
        Assert.Equal(2, Llamadas(MermaidDiagram.SetOptionsFunction).Count);
    }

    // ---- Mermaid configuration (#132 layout, #137 safe configuration) ----

    private MermaidJsConfig Config() => Assert.IsType<MermaidJsConfig>(Opciones()["config"]);

    [Fact]
    public void Default_Configuration_Dagre_SVG_Labels_And_The_Protected_Keys()
    {
        Renderizar();
        var config = Config();
        Assert.Equal("dagre", config.Layout);
        Assert.False(config.HtmlLabels);
        Assert.True(config.AllowDiagramConfiguration);
        Assert.Empty(config.LayoutLoaders);
        Assert.Null(config.MaxTextSize);
        Assert.Null(config.MaxEdges);
        // Mermaid's (if the list is sent, it replaces its own) and the component's.
        Assert.Equal(MermaidDiagramOptions.MermaidBuiltInSecureKeys.Concat(MermaidDiagramOptions.DefaultSecureKeys), config.Secure);
        Assert.Contains("securityLevel", config.Secure);
        Assert.Contains("themeCSS", config.Secure);
        Assert.Contains("dompurifyConfig", config.Secure);
        Assert.Contains("htmlLabels", config.Secure);
    }

    [Fact]
    public void Global_Options_With_AddMermaidDiagrams()
    {
        Services.AddPh4Blazor().AddMermaidDiagrams(o =>
        {
            o.LayoutLoaders.Add(" lib/mermaid-layout-elk/mermaid-layout-elk.esm.min.js ");
            o.LayoutLoaders.Add(" ");
            o.Layout = "elk";
            o.AllowDiagramConfiguration = false;
            o.HtmlLabels = true;
            o.MaxTextSize = 1000;
            o.MaxEdges = 50;
            o.SecureKeys.Add("themeVariables");
            o.SecureKeys.Add("themeCSS");
        });
        Renderizar();

        var config = Config();
        Assert.Equal("elk", config.Layout);
        Assert.False(config.AllowDiagramConfiguration);
        Assert.True(config.HtmlLabels);
        Assert.Equal(1000, config.MaxTextSize);
        Assert.Equal(50, config.MaxEdges);
        Assert.Equal(["lib/mermaid-layout-elk/mermaid-layout-elk.esm.min.js"], config.LayoutLoaders);
        Assert.Contains("themeVariables", config.Secure);
        Assert.Single(config.Secure, k => k == "themeCSS");
        Assert.Contains("securityLevel", config.Secure);
    }

    [Fact]
    public void Layout_And_AllowDiagramConfiguration_Of_Component_Takes_Precedence_Over_Globals()
    {
        Services.AddPh4Blazor().AddMermaidDiagrams(o => o.Layout = "elk");
        Renderizar(p => p.Add(c => c.Layout, "layered").Add(c => c.AllowDiagramConfiguration, false));

        Assert.Equal("layered", Config().Layout);
        Assert.False(Config().AllowDiagramConfiguration);
    }

    [Fact]
    public void Change_Of_Layout_Or_AllowDiagramConfiguration_Sends_The_Options_And_Redraws_It_Again()
    {
        var cut = Renderizar();

        cut.Render(p => p.Add(c => c.Layout, "elk"));
        var opciones = (Dictionary<string, object?>)Assert.Single(Llamadas(MermaidDiagram.SetOptionsFunction)).Arguments[0]!;
        Assert.Equal("elk", Assert.IsType<MermaidJsConfig>(opciones["config"]).Layout);
        Assert.Equal(2, Llamadas(MermaidDiagram.RenderFunction).Count);

        cut.Render(p => p.Add(c => c.AllowDiagramConfiguration, false));
        Assert.Equal(2, Llamadas(MermaidDiagram.SetOptionsFunction).Count);
        Assert.False(Assert.IsType<MermaidJsConfig>(
            ((Dictionary<string, object?>)Llamadas(MermaidDiagram.SetOptionsFunction)[1].Arguments[0]!)["config"]).AllowDiagramConfiguration);
        Assert.Equal(3, Llamadas(MermaidDiagram.RenderFunction).Count);
    }

    [Fact]
    public void Configuration_Is_Serialized_With_The_Names_Of_JS_Module()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(
            MermaidDiagram.DiagramConfig(new MermaidDiagramOptions(), layout: null, allowDiagramConfiguration: null));
        Assert.Contains("\"layout\":\"dagre\"", json, StringComparison.Ordinal);
        Assert.Contains("\"htmlLabels\":false", json, StringComparison.Ordinal);
        Assert.Contains("\"allowDiagramConfiguration\":true", json, StringComparison.Ordinal);
        Assert.Contains("\"layoutLoaders\":[]", json, StringComparison.Ordinal);
        Assert.Contains("\"secure\":[\"secure\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"maxTextSize\":", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"maxEdges\":", json, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(MermaidTheme.Auto, "auto")]
    [InlineData(MermaidTheme.Default, "default")]
    [InlineData(MermaidTheme.Neutral, "neutral")]
    [InlineData(MermaidTheme.Dark, "dark")]
    [InlineData(MermaidTheme.Forest, "forest")]
    [InlineData(MermaidTheme.Base, "base")]
    public void Name_Of_Theme_Of_Mermaid(MermaidTheme tema, string nombre) =>
        Assert.Equal(nombre, MermaidDiagram.ThemeName(tema));

    [Fact]
    public async Task Click_On_Node_With_OnNodeClick()
    {
        MermaidNodeClickEventArgs? recibido = null;
        var cut = Renderizar(p => p.Add(c => c.OnNodeClick, (MermaidNodeClickEventArgs e) => recibido = e));

        Lienzo(cut).ShouldHaveRole("group");
        Lienzo(cut).ShouldHaveClasses("p4b-mermaid-clickable");
        Assert.Equal(true, Opciones()["clickable"]);

        var args = new MermaidNodeClickEventArgs { NodeId = "A", ElementId = "flowchart-A-0", Text = "Inicio", DiagramType = "flowchart-v2" };
        var callbacks = (DotNetObjectReference<MermaidDiagram.JsCallbacks>)_modulo.Invocations[MermaidDiagram.CreateFunction][0].Arguments[1]!;
        await cut.InvokeAsync(() => callbacks.Value.OnNodeClick(args));

        Assert.Same(args, recibido);
    }

    [Fact]
    public async Task On_Change_Of_The_App_Theme_Recalculates_The_Diagram_Colors()
    {
        var cut = Renderizar();
        var tema = Services.GetRequiredService<ThemeState>();

        await cut.InvokeAsync(() => tema.ApplyClientState(
            ThemeSettingsSerializer.Serialize(tema.Settings with { ColorScheme = ColorScheme.Dark }), prefersDark: false));

        cut.WaitForAssertion(() => Assert.NotEmpty(Llamadas(MermaidDiagram.RefreshThemeFunction)));
    }

    [Fact]
    public async Task Toolbar_Copy_And_Download_With_The_Name_Of_File()
    {
        var cut = Renderizar(p => p.Add(c => c.ShowToolbar, true).Add(c => c.FileName, "alta").Add(c => c.PngScale, 3));
        var botones = cut.FindAll("[role=toolbar] button");
        Assert.Equal(["Copiar código", "Descargar SVG", "Descargar PNG"], botones.Select(b => b.TextContent.Trim()));
        Assert.All(botones, b => Assert.False(b.HasAttribute("disabled")));
        Assert.All(botones, b => b.ShouldHaveClasses("btn", "p4b-mermaid-button"));

        await cut.FindAll("[role=toolbar] button")[1].ClickAsync(new MouseEventArgs());
        Assert.Equal("alta.svg", Assert.Single(Llamadas(MermaidDiagram.DownloadSvgFunction)).Arguments[0]);

        await cut.FindAll("[role=toolbar] button")[2].ClickAsync(new MouseEventArgs());
        var png = Assert.Single(Llamadas(MermaidDiagram.DownloadPngFunction));
        Assert.Equal("alta.png", png.Arguments[0]);
        Assert.Equal(3d, png.Arguments[1]);

        Assert.True(await cut.InvokeAsync(() => cut.Instance.CopyDefinitionAsync()));
        Assert.Equal(Flujo, Assert.Single(Llamadas(MermaidDiagram.CopyTextFunction)).Arguments[0]);
    }

    [Fact]
    public void Toolbar_Disabled_Without_Diagram()
    {
        ConfigurarJs(new MermaidRenderResult { Ok = false, Message = "x" });
        var cut = Render<MermaidDiagram>(p => p.Add(c => c.Definition, "no es un diagrama").Add(c => c.ShowToolbar, true));

        var botones = cut.FindAll("[role=toolbar] button");
        Assert.False(botones[0].HasAttribute("disabled")); // copying the code is allowed
        Assert.True(botones[1].HasAttribute("disabled"));
        Assert.True(botones[2].HasAttribute("disabled"));
    }

    [Fact]
    public void Zoomable_Goes_Inside_Of_A_ZoomPanViewer()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = Renderizar(p => p.Add(c => c.Zoomable, true).Add(c => c.Height, "20rem").Add(c => c.Title, "Grande"));

        var visor = cut.FindComponent<ZoomPanViewer>();
        Assert.Equal("20rem", visor.Instance.Height);
        Assert.Equal("Grande", visor.Instance.AriaLabel);
        Assert.Single(visor.FindAll(".p4b-mermaid-canvas"));
    }

    [Fact]
    public async Task Dispose_Releases_The_Diagram_And_Stops_Following_The_Current_Theme()
    {
        var cut = Renderizar();
        var tema = Services.GetRequiredService<ThemeState>();

        await cut.InvokeAsync(cut.Instance.DisposeAsync().AsTask);
        await cut.InvokeAsync(() => tema.ApplyClientState(
            ThemeSettingsSerializer.Serialize(tema.Settings with { ColorScheme = ColorScheme.Dark }), prefersDark: false));

        Assert.Single(Llamadas(MermaidDiagram.DisposeFunction));
        Assert.Empty(Llamadas(MermaidDiagram.RefreshThemeFunction));
        Assert.False(cut.Instance.IsReady);
        Assert.Null(await cut.InvokeAsync(cut.Instance.GetSvgAsync));
        await cut.InvokeAsync(cut.Instance.DisposeAsync().AsTask); // idempotent
    }

    [Fact]
    public async Task Dispose_Tolerates_The_Closed_Circuit()
    {
        _modulo = JSInterop.SetupModule(MermaidDiagram.ModulePath);
        _handle = _modulo.SetupModule(MermaidDiagram.CreateFunction, _ => true);
        _handle.SetupVoid(_ => true).SetException(new JSDisconnectedException("cerrado"));
        _handle.Setup<MermaidRenderResult>(MermaidDiagram.RenderFunction, _ => true).SetException(new JSDisconnectedException("cerrado"));
        var cut = Render<MermaidDiagram>(p => p.Add(c => c.Definition, Flujo));

        await cut.InvokeAsync(cut.Instance.DisposeAsync().AsTask);
    }

    [Fact]
    public void Static_SSR_Shows_The_Text_Without_JS()
    {
        UsarStaticSsr();
        var cut = Render<MermaidDiagram>(p => p.Add(c => c.Definition, Flujo).Add(c => c.Class, "mb-3").Add(c => c.Title, "Flujo"));

        Assert.Empty(JSInterop.Invocations);
        cut.Find(".p4b-mermaid").ShouldHaveClasses("p4b-mermaid", "p4b-mermaid-static", "mb-3");
        var pre = cut.Find("pre.p4b-mermaid-source");
        Assert.Equal(Flujo, pre.TextContent);
        pre.ShouldHaveAria("label", "Flujo");
        Assert.Empty(cut.FindAll(".p4b-mermaid-canvas"));
    }

    [Fact]
    public void Prerender_Gap_With_The_Hidden_Text_And_Without_JS()
    {
        UsarPrerender();
        var cut = Render<MermaidDiagram>(p => p
            .SetAssignedRenderMode(RenderMode.InteractiveServer)
            .Add(c => c.Definition, Flujo)
            .Add(c => c.ShowToolbar, true));

        Assert.Empty(JSInterop.Invocations);
        Lienzo(cut).ShouldHaveClasses("p4b-mermaid-placeholder");
        Assert.Equal(Flujo, cut.Find("pre.visually-hidden").TextContent);
        Assert.All(cut.FindAll("[role=toolbar] button"), b => Assert.True(b.HasAttribute("disabled")));
    }
}
