using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Demo on Kestrel (free port) and a Playwright Chromium for the E2E tests. If there is no browser (the container
/// Alpine of the CI) or <c>P4B_E2E=0</c>, nothing starts and the tests are skipped with <see cref="MotivoParaSaltar"/>.
/// </summary>
/// <remarks>
/// Browser, in order: <c>P4B_E2E_CHROMIUM</c> (path to a <c>chrome</c>/<c>chromium</c>), the Chromium of the
/// Playwright version of the project (<c>pwsh bin/…/playwright.ps1 install chromium</c>) or any other Chromium
/// installed earlier by Playwright in <c>ms-playwright</c>. See <c>docs/render-modes.md</c>.
/// </remarks>
public class NavegadorFixture : IAsyncLifetime
{
    private DemoFactory? _demo;
    private IPlaywright? _playwright;
    private IBrowser? _navegador;

    /// <summary>Why the E2E tests cannot run, or <see langword="null"/> if they can.</summary>
    public string? MotivoParaSaltar { get; private set; }

    /// <summary>Browser already launched.</summary>
    public IBrowser Navegador => _navegador ?? throw new InvalidOperationException(MotivoParaSaltar);

    /// <summary>Base URL of the demo (<c>http://127.0.0.1:port/</c>).</summary>
    public Uri UrlBase { get; private set; } = default!;

    public async ValueTask InitializeAsync()
    {
        if (Environment.GetEnvironmentVariable("P4B_E2E") is "0" or "false")
        {
            MotivoParaSaltar = "E2E desactivadas (P4B_E2E=0).";
            return;
        }

        try
        {
            _playwright = await Playwright.CreateAsync();
        }
        catch (Exception ex) // Any driver failure (e.g. on Alpine/musl): the E2E tests are skipped.
        {
            MotivoParaSaltar = $"Playwright no puede arrancar en esta plataforma: {ex.Message}";
            return;
        }

        foreach (var ruta in CandidatosDeNavegador())
        {
            try
            {
                _navegador = await _playwright.Chromium.LaunchAsync(new() { Headless = true, ExecutablePath = ruta });
                break;
            }
            catch (Exception ex) // Browser missing or without its system dependencies: the next one is tried.
            {
                MotivoParaSaltar = $"No hay navegador para las E2E (instálalo con playwright.ps1 install chromium): {Primera(ex.Message)}";
            }
        }

        if (_navegador is null)
        {
            return;
        }

        MotivoParaSaltar = null;
        _demo = CrearDemo();
        _demo.UseKestrel(0);
        _demo.StartServer();
        var direccion = _demo.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!
            .Addresses.First();
        UrlBase = new Uri(direccion.Replace("[::]", "127.0.0.1", StringComparison.Ordinal).TrimEnd('/') + "/");
    }

    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        if (_navegador is not null)
        {
            await _navegador.DisposeAsync();
        }
        _playwright?.Dispose();
        if (_demo is not null)
        {
            await _demo.DisposeAsync();
        }
    }

    /// <summary>The demo that is started (the derived ones change its configuration, e.g. the strict CSP).</summary>
    protected virtual DemoFactory CrearDemo() => new();

    // null = the Chromium of the project's Playwright version.
    private static IEnumerable<string?> CandidatosDeNavegador()
    {
        if (Environment.GetEnvironmentVariable("P4B_E2E_CHROMIUM") is { Length: > 0 } propio)
        {
            yield return propio;
        }

        yield return null;

        var carpeta = Environment.GetEnvironmentVariable("PLAYWRIGHT_BROWSERS_PATH") is { Length: > 0 } p && p != "0"
            ? p
            : OperatingSystem.IsWindows()
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ms-playwright")
                : OperatingSystem.IsMacOS()
                    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Caches", "ms-playwright")
                    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache", "ms-playwright");
        if (!Directory.Exists(carpeta))
        {
            yield break;
        }

        var ejecutable = OperatingSystem.IsWindows() ? "chrome.exe" : OperatingSystem.IsMacOS() ? "Chromium" : "chrome";
        foreach (var directorio in Directory.EnumerateDirectories(carpeta, "chromium-*").Order(StringComparer.Ordinal).Reverse())
        {
            var encontrado = Directory.EnumerateFiles(directorio, ejecutable, SearchOption.AllDirectories).FirstOrDefault();
            if (encontrado is not null)
            {
                yield return encontrado;
            }
        }
    }

    private static string Primera(string mensaje) => mensaje.Split('\n', 2)[0].Trim();
}
