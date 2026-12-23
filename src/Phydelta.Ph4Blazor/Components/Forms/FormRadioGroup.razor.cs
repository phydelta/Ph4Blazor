using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme radio group: a Blazor <see cref="InputRadioGroup{TValue}"/> with <see cref="FormRadio{TValue}"/> stacked or
/// inline (<see cref="Inline"/>), <c>role="radiogroup"</c>, and the validation messages.
/// </summary>
/// <typeparam name="TValue">Bound value type (string, number, enum...).</typeparam>
/// <example>
/// <code>
/// &lt;FormField Label="Account type" Group="true"&gt;
///   &lt;FormRadioGroup @bind-Value="model.Type"&gt;
///     &lt;FormRadio Value="AccountType.Personal" Label="Personal" /&gt;
///     &lt;FormRadio Value="AccountType.Company" Label="Company" /&gt;
///   &lt;/FormRadioGroup&gt;
/// &lt;/FormField&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Put it in a <see cref="FormField"/> with <see cref="FormField.Group"/> to get a <c>&lt;fieldset&gt;</c> and
/// <c>&lt;legend&gt;</c> (the group's name for screen readers); standing alone, give it an <c>aria-label</c> or an
/// <c>aria-labelledby</c>. <see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/>, and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container.
/// Outside a <see cref="FormField"/>, the group renders its validation messages below the radios.</para>
/// <para><b>Render modes:</b> those of <see cref="InputRadioGroup{TValue}"/>; in Static SSR it is submitted with the
/// form.</para>
/// </remarks>
public partial class FormRadioGroup<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TValue>
{
    private readonly string _generatedId = ElementIds.Next("radios");

    /// <summary>The radios (<see cref="FormRadio{TValue}"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Inline radios (<c>form-check-inline</c>) instead of stacked.</summary>
    [Parameter] public bool Inline { get; set; }

    // The radios of the group are disabled with it (Disabled or the disabled attribute).
    internal bool IsGroupDisabled => IsDisabled;

    /// <summary>The <c>name</c> attribute of the radios. Without it, that of <c>@bind-Value</c> (as in <see cref="InputRadioGroup{TValue}"/>).</summary>
    [Parameter] public string? Name { get; set; }

    private string ErrorId => $"{Id ?? _generatedId}-error";

    private string? GroupDescribedBy => FormFieldContext.Join(
        GetAdditionalAttribute("aria-describedby") as string,
        FormField is null && IsInvalid ? ErrorId : null);
}
