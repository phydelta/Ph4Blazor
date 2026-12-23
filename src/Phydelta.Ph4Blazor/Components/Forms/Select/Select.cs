using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Searchable dropdown (<c>select[data-choices]</c> with Choices.js, without third-party JavaScript): one value chosen
/// from <see cref="SelectBase{TItem, TValue, TBound}.Items"/>, with local or remote search, groups, templates, item
/// creation, and virtualization. It is a <see cref="Ph4InputBase{TValue}"/>: <c>@bind-Value</c> inside an
/// <see cref="EditForm"/>, the theme's validation, and <see cref="FormField"/>/<see cref="FloatingLabel"/>.
/// </summary>
/// <typeparam name="TItem">Type of the list's items.</typeparam>
/// <typeparam name="TValue">Bound value type (that of <see cref="SelectBase{TItem, TValue, TBound}.ItemValue"/>).</typeparam>
/// <example>
/// <code>
/// &lt;FormField Label="Organizer"&gt;
///   &lt;Select Items="organizers" ItemValue="o =&gt; o.Id" ItemText="o =&gt; o.Name"
///           @bind-Value="model.OrganizerId" Placeholder="Choose an organizer…" Clearable="true" /&gt;
/// &lt;/FormField&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The box shows the value's text in the search field itself: focusing it selects the text, and typing replaces it
/// with a search; choosing, closing, or leaving restores the value's text. With <see cref="Clearable"/>, a cross clears
/// it (leaving the default value of <typeparamref name="TValue"/>).</para>
/// <para>Behavior, keyboard, render modes, and attributes: see <see cref="SelectBase{TItem, TValue, TBound}"/>. In
/// <b>Static SSR</b> it is a native <c>&lt;select&gt;</c>; with <see cref="SelectBase{TItem, TValue, TBound}.Placeholder"/>,
/// its first option is the empty one (<c>value=""</c>).</para>
/// </remarks>
public class Select<TItem, TValue> : SelectBase<TItem, TValue, TValue>
{
    /// <summary>Whether a cross is shown to clear the value (<c>removeItemButton</c> of Choices.js in the single list).</summary>
    [Parameter] public bool Clearable { get; set; }

    /// <summary>
    /// Accessible name of the cross of <see cref="Clearable"/>. Without a value, the localized text
    /// (<see cref="Ph4TextKeys.SelectClear"/>).
    /// </summary>
    [Parameter] public string? ClearLabel { get; set; }

    /// <inheritdoc />
    protected override bool Multiple => false;

    /// <inheritdoc />
    protected override string? IdleSearchText => DisplayedValues().Select(DisplayText).FirstOrDefault();

    /// <inheritdoc />
    protected override IReadOnlyList<TValue> FromBound(TValue? value) => value is null ? [] : [value];

    /// <inheritdoc />
    protected override TValue? ToBound(IReadOnlyList<TValue> values) => values.Count == 0 ? default : values[^1];

    /// <inheritdoc />
    protected override RenderFragment? RenderAfterSearch()
    {
        if (!Clearable || IsDisabled || !DisplayedValues().Any())
        {
            return null;
        }

        return builder =>
        {
            builder.OpenElement(0, "button");
            builder.AddAttribute(1, "type", "button");
            builder.AddAttribute(2, "class", StyleProvider.SelectClear());
            builder.AddAttribute(3, "aria-label", ClearLabel ?? Text(Ph4TextKeys.SelectClear));
            builder.AddAttribute(4, "onclick", EventCallback.Factory.Create(this, ClearAsync));
            builder.AddEventStopPropagationAttribute(5, "onclick", true);
            builder.CloseElement();
        };
    }

    /// <inheritdoc />
    protected override string? FormatValueAsString(TValue? value) => FormatValue(value);

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, [MaybeNullWhen(false)] out TValue result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        if (string.IsNullOrEmpty(value) && default(TValue) is null)
        {
            result = default!;
            validationErrorMessage = null;
            return true;
        }

        if (TryParseOption(value, out var valor))
        {
            result = valor;
            validationErrorMessage = null;
            return true;
        }

        result = default;
        validationErrorMessage = InvalidValueMessage();
        return false;
    }
}
