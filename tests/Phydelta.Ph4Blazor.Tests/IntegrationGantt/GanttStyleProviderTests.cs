using Phydelta.Ph4Blazor.Integrations.Gantt;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.IntegrationGantt;

// Classes of GanttChart (#152): IGanttStyleProvider (extension of IStyleProvider in the package) with its default values
// for any provider, what a theme that implements it changes and the css/gantt.css stylesheet.
public class GanttStyleProviderTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();

    [Fact]
    public void Values_By_Default_With_Any_Provider()
    {
        foreach (IStyleProvider proveedor in new IStyleProvider[] { _bootstrap, new TemaConBotonPropio() })
        {
            Assert.Equal("p4b-gantt", proveedor.GanttChart());
            Assert.Equal("p4b-gantt p4b-gantt-static", proveedor.GanttChart(interactive: false));
            Assert.Equal("p4b-gantt-toolbar d-flex flex-wrap align-items-center justify-content-between gap-2 mb-3", proveedor.GanttToolbar());
            Assert.Equal("p4b-gantt-canvas", proveedor.GanttCanvas());
            Assert.Equal("p4b-gantt-canvas p4b-gantt-placeholder bg-body-tertiary rounded", proveedor.GanttCanvas(placeholder: true));
            Assert.Equal(proveedor.Button(ButtonVariant.Neutral, Color.Primary, Size.Small) + " px-3", proveedor.GanttTodayButton());
            Assert.Equal(proveedor.Button(ButtonVariant.Neutral, Color.Secondary, Size.Small), proveedor.GanttScaleButton());
            Assert.Equal(proveedor.Button(ButtonVariant.Neutral, Color.Secondary, Size.Small) + " active", proveedor.GanttScaleButton(active: true));
            Assert.Equal(proveedor.Table() + " p4b-gantt-table align-middle", proveedor.GanttStaticTable());
        }
    }

    [Fact]
    public void TaskBar_BrandColorsWithClassAndRest_Without()
    {
        Assert.Equal("p4b-gantt-task-success", _bootstrap.GanttTaskBar(Color.Success));
        Assert.Equal("p4b-gantt-task-primary", _bootstrap.GanttTaskBar(Color.Primary));
        Assert.Equal("p4b-gantt-task-dark", _bootstrap.GanttTaskBar(Color.Dark));
        Assert.Equal("", _bootstrap.GanttTaskBar(Color.Body));
        Assert.Equal("", _bootstrap.GanttTaskBar(null));
    }

    [Theory]
    [InlineData(-1, "")]
    [InlineData(0, "")]
    [InlineData(1, "ps-3")]
    [InlineData(2, "ps-4")]
    [InlineData(3, "ps-5")]
    [InlineData(9, "ps-5")]
    public void StaticIndent_ByLevel(int nivel, string esperado) => Assert.Equal(esperado, _bootstrap.GanttStaticIndent(nivel));

    [Fact]
    public void A_Theme_That_Implements_The_Interface_Changes_Only_What_It_Defines()
    {
        IStyleProvider tema = new TemaConGantt();

        Assert.Equal("mi-barra", tema.GanttTaskBar(Color.Success));
        Assert.Equal("mi-barra", tema.GanttTaskBar(null));
        Assert.Equal("p4b-gantt", tema.GanttChart());
        Assert.Equal("p4b-gantt-canvas", tema.GanttCanvas());
        Assert.Equal(_bootstrap.GanttTodayButton(), tema.GanttTodayButton());
        Assert.Equal("ps-5", tema.GanttStaticIndent(7));
    }

    [Fact]
    public void Extensions_Reject_A_Provider_Null()
    {
        Assert.Throws<ArgumentNullException>(() => GanttStyleProviderExtensions.GanttChart(null!));
        Assert.Throws<ArgumentNullException>(() => GanttStyleProviderExtensions.GanttTaskBar(null!, Color.Success));
        Assert.Throws<ArgumentNullException>(() => GanttStyleProviderExtensions.GanttStaticIndent(null!, 1));
    }

    // The p4b-gantt-* classes emitted by the default provider (or by the component / its JS) and their rule in css/gantt.css.
    // The ones below are markers without their own rule (used as a selection hook or inheriting from another class).
    [Fact]
    public void ClassesP4b_AreInPackageStylesheet()
    {
        var css = File.ReadAllText(Path.Join(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Integrations.Gantt", "wwwroot", "css", "gantt.css"));
        var marcadores = new HashSet<string>(StringComparer.Ordinal) { "p4b-gantt-static", "p4b-gantt-toolbar", "p4b-gantt-table" };

        var emitidas = new[]
            {
                _bootstrap.GanttChart(), _bootstrap.GanttChart(interactive: false), _bootstrap.GanttToolbar(), _bootstrap.GanttCanvas(),
                _bootstrap.GanttCanvas(placeholder: true), _bootstrap.GanttStaticTable(), _bootstrap.GanttTodayButton(), _bootstrap.GanttScaleButton(),
                "p4b-gantt-host", "p4b-gantt-row-readonly", // set by the component and its JS module
            }
            .Concat(Enum.GetValues<Color>().Select(c => _bootstrap.GanttTaskBar(c)))
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(c => c.StartsWith("p4b-gantt", StringComparison.Ordinal))
            .Distinct()
            .ToList();

        Assert.Contains("p4b-gantt-task-primary", emitidas);
        Assert.Contains("p4b-gantt-task-dark", emitidas);
        Assert.Contains("p4b-gantt-host", emitidas);
        foreach (var clase in emitidas.Where(c => !marcadores.Contains(c)))
        {
            Assert.True(css.Contains("." + clase, StringComparison.Ordinal), $"gantt.css no tiene regla para .{clase}");
        }
    }

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Join(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }

    private sealed class TemaConBotonPropio : Bootstrap5StyleProvider
    {
        protected override string ButtonNeutralVariant(Color color) => $"btn-custom-{color.ToCssName()}";
    }

    private sealed class TemaConGantt : Bootstrap5StyleProvider, IGanttStyleProvider
    {
        public string GanttTaskBar(Color? color) => "mi-barra";
    }
}
