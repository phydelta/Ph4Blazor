using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Star rating (replaces <c>rater-js</c>): whole or half stars (<see cref="AllowHalf"/>), read-only
/// (<see cref="Ph4InputBase{TValue}.ReadOnly"/> or the <c>readonly</c> attribute: it only shows the value, with half
/// stars if the value has them, without radios or keyboard), customizable icons (<see cref="Icon"/>, <see cref="EmptyIcon"/>), and keyboard support.
/// It is a <see cref="Ph4InputBase{TValue}"/>: <c>@bind-Value</c> inside an <see cref="EditForm"/>, validation, and
/// <see cref="FormField"/>.
/// </summary>
/// <typeparam name="TValue"><see cref="int"/>, <see cref="long"/>, <see cref="short"/>, <see cref="float"/>,
/// <see cref="double"/>, <see cref="decimal"/>, or their nullable versions. With half stars, one with decimals (with an
/// integer, the value is rounded).</typeparam>
/// <example>
/// <code>
/// &lt;FormField Label="Rating" Group="true"&gt;
///   &lt;Rating @bind-Value="review.Stars" AllowHalf="true" Size="Size.Large" /&gt;
/// &lt;/FormField&gt;
///
/// &lt;Rating Value="4.5m" ReadOnly="true" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Accessibility.</b> Each value is a radio (hidden from view, not from screen readers) with an accessible name
/// (for example, "3.5 of 5" (es: "3,5 de 5"), <see cref="Ph4TextKeys.RatingValue"/>) inside a
/// <c>role="radiogroup"</c>: the keyboard is that of the browser's radios (Tab enters the group, the arrows change the
/// value, also in RTL). Pass the group's name with <c>aria-label</c> or use <c>FormField Group="true"</c>
/// (<c>&lt;fieldset&gt;</c> and <c>&lt;legend&gt;</c>). Read-only, it is an image (<c>role="img"</c>) with the summary
/// ("Rating: 4.5 of 5" (es: "Valoración: 4,5 de 5"), <see cref="Ph4TextKeys.RatingSummary"/>). With the pointer over
/// it, the stars preview the value.</para>
/// <para>Additional attributes (<c>id</c>, <c>class</c>, <c>aria-label</c>...) go to the container; <c>disabled</c>
/// disables the radios. Without <c>@bind-Value</c> (only <see cref="InputBase{TValue}.Value"/>) it serves to display a
/// rating.</para>
/// <para><b>Render modes.</b> In Static SSR it degrades to <b>native radios</b> with each value's number
/// (<c>form-check-inline</c>) that are submitted with the form; read-only, it renders the same in all modes. In
/// prerendering it is rendered as in interactive (the radios already work with the keyboard; the stars update as soon
/// as there is interactivity). No JavaScript.</para>
/// </remarks>
public partial class Rating<TValue>
{
    private readonly string _generatedId = ElementIds.Next("rating");
    private bool _ownExpression;
    private decimal? _hover;

    /// <summary>Number of stars (the maximum value). Default 5.</summary>
    [Parameter] public int Max { get; set; } = 5;

    /// <summary>Whether it allows half stars (step 0.5). Default: whole ones only.</summary>
    [Parameter] public bool AllowHalf { get; set; }

    /// <summary>Whether clicking the star of the current value clears it (back to 0, or to empty if the type is nullable).</summary>
    [Parameter] public bool Clearable { get; set; }

    /// <summary>Icon of the filled star (default: a Feather star). Without <see cref="EmptyIcon"/>, also the background one.</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Icon of the empty star (default: the hollow star, or <see cref="Icon"/> if given).</summary>
    [Parameter] public RenderFragment? EmptyIcon { get; set; }

    /// <summary>
    /// Message if the value is not a number (<c>{0}</c> = field name). Without a value, the localized text
    /// (<see cref="Ph4TextKeys.ValidationNumber"/>).
    /// </summary>
    [Parameter] public string? ParsingErrorMessage { get; set; }

    private int StarCount => Math.Max(1, Max);

    private decimal Current => NumericValue<TValue>.ToDecimal(CurrentValue) ?? 0;

    // What is shown: the value under the pointer or the current one.
    private decimal Shown => _hover ?? Current;

    private IEnumerable<decimal> Options
    {
        get
        {
            var paso = AllowHalf ? 0.5m : 1m;
            for (var v = paso; v <= StarCount; v += paso)
            {
                yield return v;
            }
        }
    }

    // The radios are grouped by name: the field name if there is one (Static SSR), or their own.
    private string GroupName => !_ownExpression && !string.IsNullOrEmpty(NameAttributeValue) ? NameAttributeValue : BaseId;

    private string BaseId => InputId ?? _generatedId;

    private string SummaryLabel => FormatText(Ph4TextKeys.RatingSummary, Display(Current), StarCount);

    /// <inheritdoc />
    public override Task SetParametersAsync(ParameterView parameters)
    {
        // Without @bind-Value (read-only rating), InputBase requires a ValueExpression: the property itself is used.
        parameters.SetParameterProperties(this);
        _ownExpression = ValueExpression is null || _ownExpression;
        if (ValueExpression is null)
        {
            ValueExpression = () => Value!;
        }

        return base.SetParametersAsync(ParameterView.Empty);
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        NumericValue<TValue>.EnsureSupported(nameof(Rating<TValue>));
        base.OnInitialized();
    }

    /// <summary>Fill of star <paramref name="star"/> (1…<see cref="Max"/>) for the value <paramref name="value"/>.</summary>
    internal static RatingStarFill FillOf(int star, decimal value) =>
        value >= star ? RatingStarFill.Full : value >= star - 0.5m ? RatingStarFill.Half : RatingStarFill.Empty;

    private string OptionId(decimal value) =>
        $"{BaseId}-{(value * 2).ToString("0", CultureInfo.InvariantCulture)}";

    private string Display(decimal value) => value.ToString("0.#", Culture);

    private string ValueLabel(decimal value) => FormatText(Ph4TextKeys.RatingValue, Display(value), StarCount);

    private static string Invariant(decimal value) => value.ToString(CultureInfo.InvariantCulture);

    private void Hover(decimal value) => _hover = value;

    private void ClearHover() => _hover = null;

    private Task SelectAsync(decimal value)
    {
        CurrentValue = NumericValue<TValue>.FromDecimal(value);
        return Task.CompletedTask;
    }

    // Clicking the star of the current value does not change the radio (there is no change): with Clearable it clears it.
    private Task ClickAsync(decimal value)
    {
        if (Clearable && Current == value && !IsDisabled)
        {
            _hover = null;
            CurrentValue = NumericValue<TValue>.IsNullable ? default : NumericValue<TValue>.FromDecimal(0);
        }

        return Task.CompletedTask;
    }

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
