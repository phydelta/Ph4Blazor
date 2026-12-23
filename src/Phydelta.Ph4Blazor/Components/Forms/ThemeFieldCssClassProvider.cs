using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme <see cref="FieldCssClassProvider"/>: instead of Blazor's classes (<c>valid</c>, <c>invalid</c>, <c>modified</c>),
/// the <c>Input*</c> components of an <see cref="EditForm"/> get the theme's validation classes
/// (<see cref="IStyleProvider.FieldValidation(bool)"/>: <c>is-invalid</c> and, if requested, <c>is-valid</c>), the same
/// result as Bootstrap's <c>was-validated</c>.
/// </summary>
/// <remarks>
/// <para><b>How it is installed.</b> The easiest is to do nothing: <see cref="FormField"/>, the theme's controls
/// (<see cref="FormInput"/>, <see cref="FormSelect{TValue}"/>, <see cref="FormCheck"/>...), and those that inherit from
/// <see cref="Ph4InputBase{TValue}"/> install it on the <see cref="EditContext"/> in cascade if it keeps Blazor's default
/// provider. For loose Blazor <c>Input*</c> components, or to also mark valid fields, put
/// <see cref="FieldValidationClasses"/> inside the <see cref="EditForm"/>, or call <see cref="Install"/> when creating
/// the <see cref="EditContext"/>. A custom provider (<c>EditContext.SetFieldCssClassProvider</c>) is not replaced.</para>
/// <para><b>Valid fields.</b> With <see cref="ShowValid"/>, a field without errors gets <c>is-valid</c> once it has been
/// modified or when the whole form has been validated (on submit, also in the Static SSR POST), like Bootstrap's
/// <c>was-validated</c>. Without it, only errors are marked.</para>
/// <para>It works the same in all render modes: it uses no browser events or JavaScript.</para>
/// </remarks>
public class ThemeFieldCssClassProvider : FieldCssClassProvider
{
    // Own key in EditContext.Properties: the installed provider (or a marker if it is the app own).
    private static readonly object InstalledKey = new();

    // To recognize Blazor default provider: with an untouched field without errors it returns "valid".
    private static readonly object Probe = new();
    private static readonly FieldCssClassProvider BlazorDefault = new();

    private readonly IStyleProvider _styleProvider;
    private bool _validationRequested;

    /// <summary>Creates the provider with the classes of <paramref name="styleProvider"/>.</summary>
    /// <param name="styleProvider">Theme class provider.</param>
    /// <param name="showValid">Whether valid fields get <c>is-valid</c> (see <see cref="ShowValid"/>).</param>
    public ThemeFieldCssClassProvider(IStyleProvider styleProvider, bool showValid = false)
    {
        ArgumentNullException.ThrowIfNull(styleProvider);
        _styleProvider = styleProvider;
        ShowValid = showValid;
    }

    /// <summary>
    /// Whether a field without errors gets the valid class once modified or the form has been validated. Default
    /// <see langword="false"/>: only errors are marked.
    /// </summary>
    public bool ShowValid { get; }

    /// <inheritdoc />
    public override string GetFieldCssClass(EditContext editContext, in FieldIdentifier fieldIdentifier)
    {
        ArgumentNullException.ThrowIfNull(editContext);
        if (!editContext.IsValid(fieldIdentifier))
        {
            return _styleProvider.FieldValidation(valid: false);
        }

        return IsValidShown(editContext, fieldIdentifier) ? _styleProvider.FieldValidation(valid: true) : "";
    }

    /// <summary>
    /// Whether the field is shown as valid: <see cref="ShowValid"/>, no errors, and modified or with the form already
    /// validated. Used by <see cref="FormField.ValidText"/> to render the valid-field message.
    /// </summary>
    internal bool IsValidShown(EditContext editContext, in FieldIdentifier fieldIdentifier)
    {
        ArgumentNullException.ThrowIfNull(editContext);
        return ShowValid && editContext.IsValid(fieldIdentifier)
            && (_validationRequested || editContext.IsModified(fieldIdentifier));
    }

    /// <summary>
    /// Installs a <see cref="ThemeFieldCssClassProvider"/> in <paramref name="editContext"/> (replacing any existing one) and
    /// returns it. It remembers the whole form's validations for <see cref="ShowValid"/>.
    /// </summary>
    internal static ThemeFieldCssClassProvider Install(EditContext editContext, IStyleProvider styleProvider, bool showValid = false)
    {
        ArgumentNullException.ThrowIfNull(editContext);
        var provider = new ThemeFieldCssClassProvider(styleProvider, showValid);
        if (GetInstalled(editContext) is { } anterior)
        {
            editContext.OnValidationRequested -= anterior.OnValidationRequested;
            provider._validationRequested = anterior._validationRequested;
        }

        editContext.OnValidationRequested += provider.OnValidationRequested;
        editContext.SetFieldCssClassProvider(provider);
        editContext.Properties[InstalledKey] = provider;
        return provider;
    }

    /// <summary>
    /// The <see cref="ThemeFieldCssClassProvider"/> installed in <paramref name="editContext"/> with <see cref="Install"/>
    /// (or by the form components), or <see langword="null"/> if there is none.
    /// </summary>
    internal static ThemeFieldCssClassProvider? GetInstalled(EditContext editContext)
    {
        ArgumentNullException.ThrowIfNull(editContext);
        return editContext.Properties.TryGetValue(InstalledKey, out var valor) ? valor as ThemeFieldCssClassProvider : null;
    }

    /// <summary>
    /// Installs an application's own provider and marks it so that the components do not replace it with the theme's
    /// (used by <see cref="FieldValidationClasses.Provider"/>).
    /// </summary>
    internal static void InstallCustom(EditContext editContext, FieldCssClassProvider provider)
    {
        if (GetInstalled(editContext) is { } anterior)
        {
            editContext.OnValidationRequested -= anterior.OnValidationRequested;
        }

        editContext.SetFieldCssClassProvider(provider);
        editContext.Properties[InstalledKey] = provider;
    }

    /// <summary>
    /// The theme provider of <paramref name="editContext"/>: the one already installed, or a new one if the context keeps
    /// Blazor's default. <see langword="null"/> if the application has set its own (which is not touched).
    /// </summary>
    internal static ThemeFieldCssClassProvider? EnsureInstalled(EditContext editContext, IStyleProvider styleProvider)
    {
        if (editContext.Properties.TryGetValue(InstalledKey, out var valor))
        {
            return valor as ThemeFieldCssClassProvider;
        }

        var sonda = new FieldIdentifier(Probe, "_");
        var porDefecto = string.Equals(editContext.FieldCssClass(sonda), BlazorDefault.GetFieldCssClass(editContext, sonda),
            StringComparison.Ordinal);
        return porDefecto ? Install(editContext, styleProvider) : null;
    }

    private void OnValidationRequested(object? sender, ValidationRequestedEventArgs e) => _validationRequested = true;
}
