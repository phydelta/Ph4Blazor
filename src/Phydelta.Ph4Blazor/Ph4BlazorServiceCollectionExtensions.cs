using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Phydelta.Ph4Blazor;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

// In the DI namespace so that AddPh4Blazor is available without additional usings.
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registration of Ph4Blazor in the dependency container.</summary>
public static class Ph4BlazorServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Ph4Blazor services with the default style provider
    /// (<see cref="Bootstrap5StyleProvider"/>), <see cref="ThemeState"/> (scoped) and its
    /// <see cref="ThemeSettings"/> as a cascading value, <see cref="ModalService"/>, <see cref="ConfirmService"/>, and
    /// <see cref="ToastService"/> (scoped), <see cref="HotkeyService"/> (scoped), the internal texts (<see cref="Ph4Texts"/> as
    /// <see cref="IPh4Texts"/>), and <see cref="TimeProvider.System"/> if there is no other <see cref="TimeProvider"/>. Calling it several times is
    /// safe and does not replace a provider already registered by a theme.
    /// </summary>
    /// <param name="services">Service collection of the application.</param>
    /// <param name="configure">Optional configuration of <see cref="Ph4BlazorOptions"/>.</param>
    /// <returns>
    /// A <see cref="IPh4BlazorBuilder"/> to chain the registration of the theme
    /// (for example <c>.AddBootstrapTheme()</c>).
    /// </returns>
    public static IPh4BlazorBuilder AddPh4Blazor(
        this IServiceCollection services,
        Action<Ph4BlazorOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddOptions<Ph4BlazorOptions>();
        if (configure is not null)
        {
            services.Configure(configure);
        }

        services.TryAddSingleton<IStyleProvider, Bootstrap5StyleProvider>();

        if (!services.Any(d => d.ServiceType == typeof(ThemeState)))
        {
            services.AddScoped<ThemeState>();
            // Cascading value from DI: it reaches all components in any render mode. The initial value
            // is deferred so as not to read the configuration before the URL and the state
            // persisted by the prerender are ready.
            services.AddCascadingValue(sp =>
            {
                var state = sp.GetRequiredService<ThemeState>();
                var source = new CascadingValueSource<ThemeSettings>(() => state.Settings, isFixed: false);
                state.Changed += () => _ = source.NotifyChangedAsync(state.Settings);
                return source;
            });
        }

        // Modal, Offcanvas and Toast (#17): services with UI state, scoped (one per circuit in Server, one
        // per application in WebAssembly, one per request in Static SSR). TimeProvider for the toasts' autoclose.
        services.TryAddScoped<ModalStack>();
        services.TryAddScoped<ModalService>();
        services.TryAddScoped<ToastService>();

        // Confirmation dialog (#72): on top of ModalService (painted by the same ModalHost), also scoped.
        services.TryAddScoped<ConfirmService>();
        services.TryAddSingleton(TimeProvider.System);

        // Keyboard shortcuts (#71): scoped registry (one per circuit, tab or request) with a single JS listener.
        services.TryAddScoped<HotkeyService>();

        // Sortable (#33): the page's sortable lists and the drag in progress (to move items between lists).
        services.TryAddScoped<SortableRegistry>();

        // Internal texts (#74, ADR-007): library resources according to CultureInfo.CurrentUICulture.
        services.TryAddSingleton<IPh4Texts>(Ph4Texts.Default);

        return new Ph4BlazorBuilder(services);
    }

    /// <summary>
    /// Reads the theme cookie on the server so that prerendering and Static SSR already render with the
    /// user's configuration. Use it only in the server's <c>Program.cs</c>; the application provides access to the request
    /// because the core does not depend on ASP.NET Core:
    /// <code>
    /// builder.Services.AddHttpContextAccessor();
    /// builder.Services.AddPh4Blazor()
    /// .UseThemeCookie((sp, name) =&gt;
    /// sp.GetRequiredService&lt;IHttpContextAccessor&gt;().HttpContext?.Request.Cookies[name]);
    /// </code>
    /// </summary>
    /// <param name="builder">Builder returned by <c>AddPh4Blazor</c>.</param>
    /// <param name="readCookie">
    /// Receives the scoped service provider and the cookie name
    /// (<see cref="Ph4BlazorOptions.ThemeStorageKey"/>) and returns its value or <see langword="null"/>.
    /// </param>
    public static IPh4BlazorBuilder UseThemeCookie(
        this IPh4BlazorBuilder builder,
        Func<IServiceProvider, string, string?> readCookie)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(readCookie);
        builder.Services.Replace(ServiceDescriptor.Scoped<IThemeSettingsSource>(sp =>
        {
            var name = sp.GetRequiredService<IOptions<Ph4BlazorOptions>>().Value.ThemeStorageKey;
            return new CookieThemeSettingsSource(() => readCookie(sp, name));
        }));
        return builder;
    }

    /// <summary>
    /// Replaces the registered <see cref="IStyleProvider"/>. This is what the theme registrations do internally
    /// (for example <c>AddBootstrapTheme()</c>); use it for a provider of your own, usually
    /// inheriting from <see cref="Bootstrap5StyleProvider"/>.
    /// </summary>
    /// <typeparam name="TProvider">Stateless provider (registered as a singleton).</typeparam>
    public static IPh4BlazorBuilder UseStyleProvider<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TProvider>(
        this IPh4BlazorBuilder builder)
        where TProvider : class, IStyleProvider
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.Replace(ServiceDescriptor.Singleton<IStyleProvider, TProvider>());
        return builder;
    }

    /// <summary>Replaces the registered <see cref="IStyleProvider"/> with a specific instance.</summary>
    public static IPh4BlazorBuilder UseStyleProvider(this IPh4BlazorBuilder builder, IStyleProvider provider)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(provider);
        builder.Services.Replace(ServiceDescriptor.Singleton(provider));
        return builder;
    }

    /// <summary>
    /// Replaces the internal texts of the components (<see cref="IPh4Texts"/>, ADR-007): for another language or to
    /// change texts across the whole application. Usually inherits from <see cref="Ph4Texts"/>.
    /// </summary>
    /// <typeparam name="TTexts">Stateless implementation that is thread-safe (registered as a singleton).</typeparam>
    public static IPh4BlazorBuilder UseTexts<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TTexts>(
        this IPh4BlazorBuilder builder)
        where TTexts : class, IPh4Texts
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.Replace(ServiceDescriptor.Singleton<IPh4Texts, TTexts>());
        return builder;
    }

    /// <summary>Replaces the internal texts of the components with a specific instance.</summary>
    public static IPh4BlazorBuilder UseTexts(this IPh4BlazorBuilder builder, IPh4Texts texts)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(texts);
        builder.Services.Replace(ServiceDescriptor.Singleton(texts));
        return builder;
    }

    /// <summary>
    /// Registers a fixed main menu for <see cref="Ph4Layout"/> (#25). Replaces any
    /// <see cref="INavMenuProvider"/> already registered.
    /// </summary>
    /// <param name="builder">Builder returned by <c>AddPh4Blazor</c>.</param>
    /// <param name="menu">Application menu (immutable: it is shared among users).</param>
    public static IPh4BlazorBuilder UseNavMenu(this IPh4BlazorBuilder builder, NavMenu menu)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(menu);
        builder.Services.Replace(ServiceDescriptor.Singleton<INavMenuProvider>(new StaticNavMenuProvider(menu)));
        return builder;
    }

    /// <summary>
    /// Registers a custom <see cref="INavMenuProvider"/> (scoped: it may depend on the user) for
    /// <see cref="Ph4Layout"/> (#25). Replaces any already registered one.
    /// </summary>
    /// <typeparam name="TProvider">Menu provider.</typeparam>
    /// <param name="builder">Builder returned by <c>AddPh4Blazor</c>.</param>
    public static IPh4BlazorBuilder UseNavMenu<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TProvider>(
        this IPh4BlazorBuilder builder)
        where TProvider : class, INavMenuProvider
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.Replace(ServiceDescriptor.Scoped<INavMenuProvider, TProvider>());
        return builder;
    }

    private sealed class Ph4BlazorBuilder(IServiceCollection services) : IPh4BlazorBuilder
    {
        public IServiceCollection Services { get; } = services;
    }
}
