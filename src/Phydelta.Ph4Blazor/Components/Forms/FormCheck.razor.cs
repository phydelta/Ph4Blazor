using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme checkbox (<c>form-check</c> with <c>form-check-input</c> and <c>form-check-label</c>): a Blazor
/// <see cref="InputCheckbox"/> with its label, stacked or inline (<see cref="Inline"/>), as a switch
/// (<see cref="Switch"/> or <see cref="FormSwitch"/>), or alone inside an <see cref="InputGroupText"/>
/// (<see cref="Standalone"/>).
/// </summary>
/// <example>
/// <code>
/// &lt;FormCheck @bind-Value="model.Accept" Label="I accept the terms" /&gt;
/// &lt;FormCheck @bind-Value="model.Newsletter" Inline="true"&gt;Receive the &lt;strong&gt;newsletter&lt;/strong&gt;&lt;/FormCheck&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><see cref="Ph4ComponentBase.Id"/> is the checkbox's <c>id</c> (the <c>for</c> of its label; without it, a
/// generated one). <see cref="Ph4ComponentBase.Class"/> and <see cref="Ph4ComponentBase.Style"/> go to the
/// <c>form-check</c> container (with <see cref="Standalone"/>, to the checkbox);
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> (<c>disabled</c>, <c>aria-label</c>...) go to the checkbox, and
/// <see cref="InputClass"/> is added to its classes.</para>
/// <para>Outside a <see cref="FormField"/>, the checkbox renders its own validation messages inside the
/// <c>form-check</c> (such as "You must accept before submitting" in <c>forms/validation</c>). Inside one, the field
/// renders them.</para>
/// <para><b>Render modes:</b> those of <see cref="InputCheckbox"/>; in Static SSR it is submitted with the form (Blazor
/// adds <c>value="true"</c> and reads the checked box).</para>
/// </remarks>
public partial class FormCheck
{
    private readonly string _generatedId = ElementIds.Next("check");

    /// <summary>Label text.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Label content with markup (takes priority over <see cref="Label"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Inline with the others (<c>form-check-inline</c>) instead of stacked.</summary>
    [Parameter] public bool Inline { get; set; }

    /// <summary>Switch (<c>form-switch</c>, <c>role="switch"</c>) instead of a checkbox.</summary>
    [Parameter] public bool Switch { get; set; }

    /// <summary>
    /// Just the checkbox, with no container or label (<c>form-check-input mt-0</c>), for an <see cref="InputGroupText"/>.
    /// Give it an accessible name with <c>aria-label</c>.
    /// </summary>
    [Parameter] public bool Standalone { get; set; }

    /// <summary>Classes added to the checkbox's (<c>form-check-input</c>).</summary>
    [Parameter] public string? InputClass { get; set; }

    /// <summary>Whether it is a switch (<see cref="Switch"/>; <see cref="FormSwitch"/> always is).</summary>
    protected virtual bool IsSwitch => Switch;

    private string CheckId => Id ?? _generatedId;

    // Outside a FormField, the checkbox paints its own messages.
    private bool OwnsFeedback => FormField is null;

    private string ErrorId => $"{CheckId}-error";

    private string? CheckDescribedBy => FormFieldContext.Join(
        GetAdditionalAttribute("aria-describedby") as string,
        FormField?.DescribedBy,
        OwnsFeedback && IsInvalid ? ErrorId : null);

    /// <inheritdoc />
    /// <remarks>A checkbox never takes the <c>id</c> of the <see cref="FormField"/>: it has its own label.</remarks>
    protected override string? ControlId => CheckId;

    private string? CheckClass(string themeClasses, bool withConsumerClass)
    {
        var clases = new CssBuilder(themeClasses).AddClass(FallbackValidationClass).AddClass(InputClass);
        return withConsumerClass ? CombineClass(clases) : clases.Build();
    }
}
