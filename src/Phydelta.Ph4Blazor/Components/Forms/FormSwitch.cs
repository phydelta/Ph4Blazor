namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme switch (<c>form-check form-switch</c>, "Switches" from <c>modules/forms/basic/checks</c>): a
/// <see cref="FormCheck"/> that is always a switch, with <c>role="switch"</c>. Same parameters as <see cref="FormCheck"/>.
/// </summary>
/// <example><code>&lt;FormSwitch @bind-Value="settings.Alerts" Label="Receive alerts" /&gt;</code></example>
/// <remarks><b>Render modes:</b> those of <see cref="Microsoft.AspNetCore.Components.Forms.InputCheckbox"/>; in Static SSR it is submitted with the form.</remarks>
public class FormSwitch : FormCheck
{
    /// <inheritdoc />
    protected override bool IsSwitch => true;
}
