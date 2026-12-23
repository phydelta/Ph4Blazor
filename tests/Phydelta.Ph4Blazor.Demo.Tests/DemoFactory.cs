using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Phydelta.Ph4Blazor.Demo.Tests;

/// <summary>
/// The demo (<c>samples/Phydelta.Ph4Blazor.Demo</c>) in a <c>TestServer</c>, in the Development environment (as locally and in
/// Docker). One instance per test class (<c>IClassFixture</c>).
/// </summary>
/// <remarks>
/// The demo is shown in the browser's language (#81): the factory's clients request <see cref="Idioma"/> with
/// <c>Accept-Language</c> (Spanish, unless another is set). A request can ask for another one with <c>?culture=en</c> or
/// with its own header.
/// </remarks>
public class DemoFactory : WebApplicationFactory<Program>
{
    /// <summary>Configuration keys specific to the tests (e.g. <c>Demo:StrictCsp</c>).</summary>
    public IReadOnlyDictionary<string, string?> Configuracion { get; init; } = new Dictionary<string, string?>();

    /// <summary>Language the clients request (<c>Accept-Language</c>); <see langword="null"/>: none.</summary>
    public string? Idioma { get; init; } = "es-ES";

    protected override void ConfigureClient(HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        base.ConfigureClient(client);
        if (Idioma is not null)
        {
            client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(Idioma);
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseEnvironment("Development");
        foreach (var (clave, valor) in Configuracion)
        {
            builder.UseSetting(clave, valor);
        }
    }
}
