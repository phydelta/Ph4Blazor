using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Handle of <see cref="RangeSlider{TValue}"/> (internal): an <c>&lt;input type="range"&gt;</c> that limits the value
/// between <see cref="LowerBound"/> and <see cref="UpperBound"/> (the other handle) and reports the value while it is
/// dragged.
/// </summary>
internal sealed class RangeSliderInput<TValue> : InputBase<TValue>
{
    [Parameter] public string? Id { get; set; }

    [Parameter] public string? BaseClass { get; set; }

    [Parameter] public decimal Min { get; set; }

    [Parameter] public decimal Max { get; set; } = 100;

    [Parameter] public decimal Step { get; set; } = 1;

    /// <summary>Minimum allowed value (that of the lower handle, on the upper one).</summary>
    [Parameter] public decimal? LowerBound { get; set; }

    /// <summary>Maximum allowed value (that of the upper handle, on the lower one).</summary>
    [Parameter] public decimal? UpperBound { get; set; }

    [Parameter] public bool Immediate { get; set; }

    [Parameter] public bool Disabled { get; set; }

    [Parameter] public string? List { get; set; }

    [Parameter] public string? AriaLabel { get; set; }

    [Parameter] public string? ValueText { get; set; }

    [Parameter] public string? DescribedBy { get; set; }

    [Parameter] public string? ParsingErrorMessage { get; set; }

    /// <summary>Value while dragging (without <see cref="Immediate"/>), for the tooltip.</summary>
    [Parameter] public EventCallback<decimal?> OnLiveInput { get; set; }

    // A native <input type="range"> (keyboard, touch, role="slider" and submission with the form). InputBase sets name,
    // aria-invalid (in AdditionalAttributes), the conversion and the notification to the EditContext.
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "input");
        builder.AddMultipleAttributes(1, AdditionalAttributes);
        builder.AddAttribute(2, "type", "range");
        builder.AddAttribute(3, "id", Id);
        builder.AddAttribute(4, "name", NameAttributeValue);
        builder.AddAttribute(5, "class", Classes);
        builder.AddAttribute(6, "min", Invariant(Min));
        builder.AddAttribute(7, "max", Invariant(Max));
        builder.AddAttribute(8, "step", Invariant(Step));
        builder.AddAttribute(9, "list", List);
        builder.AddAttribute(10, "disabled", Disabled);
        builder.AddAttribute(11, "aria-label", AriaLabel);
        builder.AddAttribute(12, "aria-valuetext", ValueText);
        builder.AddAttribute(13, "aria-describedby", DescribedBy);
        builder.AddAttribute(14, "value", CurrentValueAsString);
        builder.AddAttribute(15, Immediate ? "oninput" : "onchange",
            EventCallback.Factory.CreateBinder<string?>(this, v => CurrentValueAsString = v, CurrentValueAsString));
        builder.SetUpdatesAttributeName("value");
        if (!Immediate)
        {
            builder.AddAttribute(16, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this, OnLiveInputAsync));
        }

        builder.CloseElement();
    }

    private string? Classes => new CssBuilder(BaseClass).AddClass(CssClass).Build();

    private static string Invariant(decimal value) => value.ToString(CultureInfo.InvariantCulture);

    private Task OnLiveInputAsync(ChangeEventArgs e) =>
        OnLiveInput.InvokeAsync(NumericValue<TValue>.TryParse(e.Value as string, out var valor)
            ? Clamp(NumericValue<TValue>.ToDecimal(valor))
            : null);

    private decimal? Clamp(decimal? value)
    {
        if (value is not { } v)
        {
            return null;
        }

        if (LowerBound is { } min && v < min)
        {
            v = min;
        }

        if (UpperBound is { } max && v > max)
        {
            v = max;
        }

        return v;
    }

    /// <inheritdoc />
    protected override string? FormatValueAsString(TValue? value) => NumericValue<TValue>.Format(value);

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, [MaybeNullWhen(false)] out TValue result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        if (NumericValue<TValue>.TryParse(value, out var valor))
        {
            var acotado = Clamp(NumericValue<TValue>.ToDecimal(valor));
            result = acotado is { } v && v != NumericValue<TValue>.ToDecimal(valor) ? NumericValue<TValue>.FromDecimal(v) : valor!;
            validationErrorMessage = null;
            return true;
        }

        result = default;
        validationErrorMessage = string.Format(CultureInfo.CurrentCulture, ParsingErrorMessage ?? "{0}",
            DisplayName ?? FieldIdentifier.FieldName);
        return false;
    }
}
