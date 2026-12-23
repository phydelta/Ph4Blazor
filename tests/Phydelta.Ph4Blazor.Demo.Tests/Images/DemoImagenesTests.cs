using System.Reflection;
using Phydelta.Ph4Blazor.Demo.Client.Layout;

namespace Phydelta.Ph4Blazor.Demo.Tests.Images;

/// <summary>
/// The routes of <see cref="DemoImagenes"/> (#120) point to files of the demo's <c>wwwroot</c>: <c>Assets[…]</c>
/// returns the key as is if the file does not exist, so a wrong path would only give an image 404. It reads the
/// repository files: it does not need to start the demo.
/// </summary>
public sealed class DemoImagenesTests
{
    private static readonly string WwwRoot = Path.Combine(RaizDelRepositorio(), "samples", "Phydelta.Ph4Blazor.Demo", "wwwroot");

    public static TheoryData<string> Rutas()
    {
        var rutas = new TheoryData<string>();
        foreach (var campo in typeof(DemoImagenes).GetFields(BindingFlags.Public | BindingFlags.Static)
                     .Where(c => c.IsLiteral && c.FieldType == typeof(string)))
        {
            rutas.Add((string)campo.GetRawConstantValue()!);
        }
        foreach (var codigo in new[] { 403, 404, 500 })
        {
            rutas.Add(DemoImagenes.Error(codigo));
            rutas.Add(DemoImagenes.Error(codigo, oscuro: true));
        }
        return rutas;
    }

    [Theory]
    [MemberData(nameof(Rutas))]
    public void Path_ExistsInWwwroot(string ruta) =>
        Assert.True(File.Exists(Path.Combine(WwwRoot, ruta)), $"No existe wwwroot/{ruta}");

    [Fact]
    public void TemplateImages_AreNotInDemo() =>
        Assert.False(Directory.Exists(Path.Combine(WwwRoot, "img", "ph")), "La demo no debe incluir las imágenes de la plantilla (#120).");

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }
        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }
}
