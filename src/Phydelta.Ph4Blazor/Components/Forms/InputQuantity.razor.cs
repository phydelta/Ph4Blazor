using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Quantity with − and + buttons (<c>data-quantity</c>; for example, the cart, the product page, or the rooms form): an
/// <c>&lt;input type="number"&gt;</c> between two buttons that subtract or add <see cref="Step"/> without going beyond
/// <see cref="Min"/> and <see cref="Max"/>. It is a <see cref="Ph4InputBase{TValue}"/>: <c>@bind-Value</c> inside an
/// <see cref="EditForm"/>, validation, and <see cref="FormField"/>.
/// </summary>
/// <typeparam name="TValue"><see cref="int"/>, <see cref="long"/>, <see cref="short"/>, <see cref="float"/>,
/// <see cref="double"/>, <see cref="decimal"/>, or their nullable versions.</typeparam>
/// <example>
/// <code>
/// &lt;FormField Label="Adults"&gt;
///   &lt;InputQuantity @bind-Value="booking.Adults" Min="1" Max="8" /&gt;
/// &lt;/FormField&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Additional attributes (<c>id</c>, <c>class</c>, <c>disabled</c>, <c>aria-label</c>...) go to the
/// <c>&lt;input&gt;</c>; <c>disabled</c> also disables the buttons. The buttons are disabled when they reach
/// <see cref="Min"/> or <see cref="Max"/>, have an accessible name (<see cref="DecreaseLabel"/>,
/// <see cref="IncreaseLabel"/>), and <c>aria-controls</c>; the field supports the browser's keyboard arrows and whatever
/// is typed (text that is not a number is a validation error).</para>
/// <para><b>Render modes.</b> In Static SSR the buttons are <b>not rendered</b> (they would not receive the click) and
/// the field is a normal <c>&lt;input type="number"&gt;</c>, with the browser's arrows, submitted with the form. In
/// prerendering it is rendered as in interactive. No JavaScript.</para>
/// </remarks>
public partial class InputQuantity<TValue>
{
    /// <summary>Minimum value (<c>min</c>). Without it, there is no minimum.</summary>
    [Parameter] public decimal? Min { get; set; }

    /// <summary>Maximum value (<c>max</c>). Without it, there is no maximum.</summary>
    [Parameter] public decimal? Max { get; set; }

    /// <summary>How much the buttons add or subtract (<c>step</c>). Default 1.</summary>
    [Parameter] public decimal Step { get; set; } = 1;

    /// <summary>Accessible name of the − button. Without a value, the localized text (<see cref="Ph4TextKeys.QuantityDecrease"/>).</summary>
    [Parameter] public string? DecreaseLabel { get; set; }

    /// <summary>Accessible name of the + button. Without a value, the localized text (<see cref="Ph4TextKeys.QuantityIncrease"/>).</summary>
    [Parameter] public string? IncreaseLabel { get; set; }

    /// <summary>Content of the − button (default: the "−" sign; for example, an icon).</summary>
    [Parameter] public RenderFragment? DecreaseContent { get; set; }

    /// <summary>Content of the + button (default: the "+" sign).</summary>
    [Parameter] public RenderFragment? IncreaseContent { get; set; }

    /// <summary>
    /// Message if the text is not a number (<c>{0}</c> = field name). Without a value, the localized text
    /// (<see cref="Ph4TextKeys.ValidationNumber"/>).
    /// </summary>
    [Parameter] public string? ParsingErrorMessage { get; set; }

    /// <summary>The <c>&lt;input&gt;</c>, to give it focus with <c>FocusAsync()</c>.</summary>
    [DisallowNull] public ElementReference? Element { get; protected set; }

    private static readonly RenderFragment DefaultMinus = builder => builder.AddContent(0, "−");

    private static readonly RenderFragment DefaultPlus = builder => builder.AddContent(0, "+");

    private bool HasButtons => !IsStaticRendering;


    private decimal? Current => NumericValue<TValue>.ToDecimal(CurrentValue);

    private bool CanDecrease => Min is null || Current is null || Current > Min;

    private bool CanIncrease => Max is null || Current is null || Current < Max;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        NumericValue<TValue>.EnsureSupported(nameof(InputQuantity<TValue>));
        base.OnInitialized();
    }

    private Task DecreaseAsync() => ChangeBy(-Step);

    private Task IncreaseAsync() => ChangeBy(Step);

    // Adds or subtracts the step without going past the limits; empty starts from the minimum (or 0).
    private Task ChangeBy(decimal delta)
    {
        var siguiente = Current is { } actual ? actual + delta : Min ?? 0;
        if (Min is { } min && siguiente < min)
        {
            siguiente = min;
        }

        if (Max is { } max && siguiente > max)
        {
            siguiente = max;
        }

        CurrentValue = NumericValue<TValue>.FromDecimal(siguiente);
        return Task.CompletedTask;
    }

    private static string? Invariant(decimal? value) => value?.ToString(CultureInfo.InvariantCulture);

    /// <inheritdoc />
    protected override string? FormatValueAsString(TValue? value) => NumericValue<TValue>.Format(value);

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, [MaybeNullWhen(false)] out TValue result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        if (NumericValue<TValue>.TryParse(value, out var valor))
        {
            result = valor!;
            validationErrorMessage = null;
            return true;
        }

        result = default;
        validationErrorMessage = string.Format(Culture, ParsingErrorMessage ?? GetText(Ph4TextKeys.ValidationNumber),
            DisplayName ?? FieldIdentifier.FieldName);
        return false;
    }
}
