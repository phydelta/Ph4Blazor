namespace Phydelta.Ph4Blazor;

/// <summary>
/// Source of the main menu when <see cref="Ph4Layout"/> does not receive it as a parameter. It is registered with
/// <c>AddPh4Blazor().UseNavMenu(...)</c>.
/// </summary>
/// <remarks>
/// <para>Implement it to build the menu according to the user (roles, permissions) or to read it from a database, and
/// register it with <c>UseNavMenu&lt;TProvider&gt;()</c> (scoped); for a fixed menu, use <c>UseNavMenu(menu)</c>.</para>
/// <para>With interactivity and prerendering it is called twice (prerender and interactive), like any load in
/// <c>OnInitializedAsync</c>. In WebAssembly and Auto it runs in the browser: register it also in the
/// client's <c>Program.cs</c>, and do not use anything in it that exists only on the server.</para>
/// </remarks>
public interface INavMenuProvider
{
    /// <summary>Returns the menu.</summary>
    /// <param name="cancellationToken">Canceled if the layout is discarded before it finishes.</param>
    ValueTask<NavMenu> GetMenuAsync(CancellationToken cancellationToken = default);
}

/// <summary>Provider of a fixed menu (<c>UseNavMenu(menu)</c>).</summary>
internal sealed class StaticNavMenuProvider(NavMenu menu) : INavMenuProvider
{
    public ValueTask<NavMenu> GetMenuAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(menu);
}
