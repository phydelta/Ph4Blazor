using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme radio (<c>form-check</c> with <c>form-check-input</c> and <c>form-check-label</c>) inside a
/// <see cref="FormRadioGroup{TValue}"/>: a Blazor <see cref="InputRadio{TValue}"/> with its label.
/// </summary>
/// <typeparam name="TValue">Value type (that of the group).</typeparam>
/// <remarks>
/// <para><see cref="Ph4ComponentBase.Id"/> is the radio's <c>id</c> (without it, a generated one);
/// <see cref="Ph4ComponentBase.Class"/> and <see cref="Ph4ComponentBase.Style"/> go to the <c>form-check</c> container,
/// and <see cref="Ph4ComponentBase.AdditionalAttributes"/> (<c>disabled</c>...) to the radio. <c>is-invalid</c> is set
/// by the form's <see cref="ThemeFieldCssClassProvider"/>.</para>
/// <para><b>Render modes:</b> those of <see cref="InputRadio{TValue}"/>; in Static SSR it is submitted with the form.</para>
/// </remarks>
public partial class FormRadio<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TValue>
{
    private readonly string _generatedId = ElementIds.Next("radio");

    /// <summary>Value of this radio.</summary>
    [Parameter] public TValue? Value { get; set; }

    /// <summary>Label text.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Label content with markup (takes priority over <see cref="Label"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Inline (<c>form-check-inline</c>). Without a value, the group's <see cref="FormRadioGroup{TValue}.Inline"/>.</summary>
    [Parameter] public bool? Inline { get; set; }

    /// <summary>Classes added to the radio's (<c>form-check-input</c>).</summary>
    [Parameter] public string? InputClass { get; set; }

    [CascadingParameter] private FormRadioGroup<TValue>? Group { get; set; }

    [CascadingParameter] private FormFieldContext? FormField { get; set; }

    private string RadioId => Id ?? _generatedId;

    private string? InputClassValue => new CssBuilder(StyleProvider.FormCheckInput()).AddClass(InputClass).Build();

    private string? DescribedBy => FormFieldContext.Join(GetAdditionalAttribute("aria-describedby") as string, FormField?.DescribedBy);
}
