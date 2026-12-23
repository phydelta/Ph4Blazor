using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Native slider of the theme (<c>&lt;input type="range" class="form-range"&gt;</c>). It is a
/// <see cref="Ph4InputBase{TValue}"/>: <c>@bind-Value</c> inside an <see cref="EditForm"/>, validation, and
/// <see cref="FormField"/>. The slider with two handles and marks is another component (#23).
/// </summary>
/// <typeparam name="TValue"><see cref="int"/>, <see cref="long"/>, <see cref="short"/>, <see cref="float"/>,
/// <see cref="double"/>, <see cref="decimal"/>, or their nullable versions.</typeparam>
/// <example><code>&lt;FormRange @bind-Value="settings.Volume" Min="0" Max="10" Step="0.5" /&gt;</code></example>
/// <remarks>
/// <para>Additional attributes (<c>id</c>, <c>class</c>, <c>disabled</c>, <c>aria-label</c>...) go to the
/// <c>&lt;input&gt;</c>. The keyboard (arrows, Home, End, PageUp, PageDown) is handled by the browser.</para>
/// <para><b>Render modes.</b> The same in all: in Static SSR it is a native control submitted with the form; with
/// interactivity, the value updates on release (or while dragging, with <see cref="Immediate"/>).</para>
/// </remarks>
public partial class FormRange<TValue>
{
    /// <summary>Minimum value (<c>min</c>). Without it, the browser's (0).</summary>
    [Parameter] public decimal? Min { get; set; }

    /// <summary>Maximum value (<c>max</c>). Without it, the browser's (100).</summary>
    [Parameter] public decimal? Max { get; set; }

    /// <summary>Step (<c>step</c>). Without it, the browser's (1).</summary>
    [Parameter] public decimal? Step { get; set; }

    /// <summary>Whether the value updates while dragging (<c>oninput</c>) and not only on release (<c>onchange</c>).</summary>
    [Parameter] public bool Immediate { get; set; }

    /// <summary>
    /// Message if the value is not a number (<c>{0}</c> = field name). Without a value, the localized text
    /// (<see cref="Ph4TextKeys.ValidationNumber"/>).
    /// </summary>
    [Parameter] public string? ParsingErrorMessage { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        NumericValue<TValue>.EnsureSupported(nameof(FormRange<TValue>));
        base.OnInitialized();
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
