using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Searchable multiple-selection list (<c>select[data-choices][multiple]</c> with Choices.js, without third-party
/// JavaScript): the chosen values are shown as labels with a button to remove them, and new labels can be created by
/// typing. It is a <see cref="Ph4InputBase{TValue}"/> over <see cref="IReadOnlyList{T}"/>: <c>@bind-Value</c> inside an
/// <see cref="EditForm"/>, the theme's validation, and <see cref="FormField"/>/<see cref="FloatingLabel"/>.
/// </summary>
/// <typeparam name="TItem">Type of the list's items.</typeparam>
/// <typeparam name="TValue">Type of each item's value; the bound value is an <see cref="IReadOnlyList{T}"/> of them.</typeparam>
/// <example>
/// <code>
/// &lt;MultiSelect Items="tags" @bind-Value="model.Tags" AllowCreate="true" CreateItem="text =&gt; text"
///              Placeholder="Add tags…" /&gt;
///
/// @code {
///     // In the model: public IReadOnlyList&lt;string&gt; Tags { get; set; } = [];
/// }
/// </code>
/// </example>
/// <remarks>
/// <para>As in Choices.js, the chosen options leave the list (<see cref="HideSelected"/>) and the list stays open after
/// choosing. Backspace with an empty search removes the last label. With <see cref="MaxItems"/>, no more can be chosen
/// (the list says so and closes).</para>
/// <para>Validation: <c>[Required]</c> does not fail with an empty list; use a custom validator or
/// <c>[CustomValidation]</c> that checks <c>Count</c> (see the demo and <c>docs/forms.md</c>).</para>
/// <para>Behavior, keyboard, render modes, and attributes: see <see cref="SelectBase{TItem, TValue, TBound}"/>. In
/// <b>Static SSR</b> it is a native <c>&lt;select multiple&gt;</c>: one value is sent per chosen option, and Blazor's
/// form binding (<c>[SupplyParameterFromForm]</c>) joins them into the list.</para>
/// </remarks>
public class MultiSelect<TItem, TValue> : SelectBase<TItem, TValue, IReadOnlyList<TValue>>
{
    /// <summary>Whether the chosen options leave the list (default: yes, as in Choices.js). If not, Enter or a click removes them.</summary>
    [Parameter] public bool HideSelected { get; set; } = true;

    /// <summary>Whether each label has a button to remove it (<c>removeItemButton</c> of Choices.js; default: yes).</summary>
    [Parameter] public bool RemoveButtons { get; set; } = true;

    /// <summary>Maximum number of values (<c>maxItemCount</c> of Choices.js), or <see langword="null"/> for no limit.</summary>
    [Parameter] public int? MaxItems { get; set; }

    /// <summary>
    /// Accessible name of each label's button (receives its text). Without a value, the localized text
    /// (<see cref="Ph4TextKeys.SelectRemoveItem"/>: "Remove {0}" (es: "Quitar {0}")).
    /// </summary>
    [Parameter] public Func<string, string>? RemoveLabel { get; set; }

    /// <inheritdoc />
    protected override bool Multiple => true;

    /// <inheritdoc />
    protected override bool HideSelectedOptions => HideSelected;

    /// <inheritdoc />
    protected override int? MaxSelected => MaxItems;

    /// <inheritdoc />
    protected override IReadOnlyList<TValue> FromBound(IReadOnlyList<TValue>? value) => value ?? [];

    /// <inheritdoc />
    protected override IReadOnlyList<TValue>? ToBound(IReadOnlyList<TValue> values) => values.ToArray();

    /// <inheritdoc />
    protected override RenderFragment? RenderBeforeSearch() => builder =>
    {
        foreach (var entrada in DisplayedValues())
        {
            var texto = DisplayText(entrada);
            builder.OpenElement(0, "span");
            builder.SetKey(entrada.Value);
            builder.AddAttribute(1, "class", StyleProvider.SelectTag());
            builder.AddContent(2, RenderSelected(entrada));
            if (RemoveButtons && !IsDisabled)
            {
                var valor = entrada.Value;
                builder.OpenElement(3, "button");
                builder.AddAttribute(4, "type", "button");
                builder.AddAttribute(5, "class", StyleProvider.SelectTagRemove());
                builder.AddAttribute(6, "aria-label", RemoveLabel?.Invoke(texto) ?? Text(Ph4TextKeys.SelectRemoveItem, texto));
                builder.AddAttribute(7, "onclick", EventCallback.Factory.Create(this, () => RemoveAsync(valor)));
                builder.AddEventStopPropagationAttribute(8, "onclick", true);
                builder.CloseElement();
            }
            builder.CloseElement();
        }
    };

    /// <inheritdoc />
    protected override string? FormatValueAsString(IReadOnlyList<TValue>? value) =>
        value is null ? null : string.Join(",", value.Select(v => FormatValue(v)));

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, [MaybeNullWhen(false)] out IReadOnlyList<TValue> result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        if (string.IsNullOrEmpty(value))
        {
            result = [];
            validationErrorMessage = null;
            return true;
        }

        if (TryParseOption(value, out var valor))
        {
            result = [valor];
            validationErrorMessage = null;
            return true;
        }

        result = default;
        validationErrorMessage = InvalidValueMessage();
        return false;
    }
}
