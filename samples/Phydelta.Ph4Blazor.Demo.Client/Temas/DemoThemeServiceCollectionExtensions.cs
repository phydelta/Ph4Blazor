using Microsoft.Extensions.DependencyInjection.Extensions;
using Phydelta.Ph4Blazor;
using Phydelta.Ph4Blazor.Demo.Client.Temas;
using Phydelta.Ph4Blazor.Styling;

namespace Microsoft.Extensions.DependencyInjection;

public static class DemoThemeServiceCollectionExtensions
{
    /// <summary>
    /// Registers the two themes (their options, which the <c>ThemeHead</c> reads) and replaces the class provider with
    /// <see cref="DemoStyleProvider"/>, which picks the theme per user. The same registration on the server and on the client.
    /// </summary>
    public static IPh4BlazorBuilder AddDemoThemes(this IPh4BlazorBuilder builder)
    {
        builder.AddPhoenixTheme().AddBootstrapTheme();
        builder.Services.TryAddScoped<DemoThemeSelection>();
        // Scoped instead of the UseStyleProvider singleton: the theme depends on the user.
        builder.Services.Replace(ServiceDescriptor.Scoped<IStyleProvider, DemoStyleProvider>());
        return builder;
    }
}
