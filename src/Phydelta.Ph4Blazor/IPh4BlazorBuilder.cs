using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Returned by <c>AddPh4Blazor</c> to chain the registration of a theme and of optional packages
/// (for example <c>.AddBootstrapTheme()</c>).
/// </summary>
public interface IPh4BlazorBuilder
{
    /// <summary>Service collection of the application.</summary>
    IServiceCollection Services { get; }
}
