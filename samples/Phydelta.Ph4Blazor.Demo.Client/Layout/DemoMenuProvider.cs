using Microsoft.Extensions.Localization;

namespace Phydelta.Ph4Blazor.Demo.Client.Layout;

/// <summary>
/// Main menu of the demo in the current language (#81): <see cref="DemoMenu.Menu"/> translated. Both
/// <c>Program.cs</c> files register it with <c>UseNavMenu&lt;DemoMenuProvider&gt;()</c>.
/// </summary>
public sealed class DemoMenuProvider(IStringLocalizer<TextosDelMenu> textos) : INavMenuProvider
{
    /// <inheritdoc />
    public ValueTask<NavMenu> GetMenuAsync(CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(DemoMenu.Traducir(DemoMenu.Menu, textos));
}
