namespace Phydelta.Ph4Blazor;

/// <summary>
/// Source of the saved configuration that <see cref="ThemeState"/> queries when it is created on the server
/// (prerendering and Static SSR), before there is any JavaScript. The usual implementation reads the theme cookie:
/// register it with <c>AddPh4Blazor().UseThemeCookie(...)</c> in the server's <c>Program.cs</c>.
/// </summary>
/// <remarks>
/// The core does not depend on ASP.NET Core (it is also used in WebAssembly), so it cannot read the request:
/// the application provides access to the cookie. In WebAssembly none is registered: the state comes from the
/// prerendering (<c>PersistentComponentState</c>) and from <c>localStorage</c>.
/// </remarks>
public interface IThemeSettingsSource
{
    /// <summary>
    /// Returns the saved configuration or <see langword="null"/> if there is none.
    /// </summary>
    /// <param name="defaults">Default values to complete a partial configuration with.</param>
    ThemeSettings? GetSettings(ThemeSettings defaults);
}

/// <summary>
/// <see cref="IThemeSettingsSource"/> that interprets the value of the theme cookie with
/// <see cref="ThemeSettingsSerializer"/>. The application provides access to the cookie.
/// </summary>
/// <param name="readCookie">Returns the value of the theme cookie or <see langword="null"/>.</param>
internal sealed class CookieThemeSettingsSource(Func<string?> readCookie) : IThemeSettingsSource
{
    private readonly Func<string?> _readCookie = readCookie ?? throw new ArgumentNullException(nameof(readCookie));

    /// <inheritdoc />
    public ThemeSettings? GetSettings(ThemeSettings defaults)
    {
        var value = _readCookie();
        return string.IsNullOrWhiteSpace(value) ? null : ThemeSettingsSerializer.Deserialize(value, defaults);
    }
}
