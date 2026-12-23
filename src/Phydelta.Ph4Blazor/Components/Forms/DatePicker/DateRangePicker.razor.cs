using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Date range picker (<c>mode: 'range'</c> in flatpickr): a text field (for example "9/11/2026 to 15/11/2026") with a
/// button that opens the calendar. The first day chosen is the start and the second is the end (in either order). It
/// is an <see cref="Ph4InputBase{TValue}"/> of <see cref="DateRange"/>: <c>@bind-Value</c> inside an
/// <see cref="EditForm"/>, validation, and <see cref="FormField"/>.
/// </summary>
/// <example>
/// <code>
/// &lt;FormField Label="Vacation"&gt;
///   &lt;DateRangePicker @bind-Value="request.Vacation" Min="today" placeholder="dd/MM/yyyy to dd/MM/yyyy" /&gt;
/// &lt;/FormField&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The value only changes when the range is complete (start and end); if the dialog is closed with only the
/// start, it is discarded. What is typed is parsed as two dates separated by the localized separator
/// ("to" (es: "a")) or a dash; a single date is a one-day range. Culture, limits, keyboard, and accessibility are those
/// of <see cref="DatePicker{TValue}"/> and <see cref="DateCalendar"/>.</para>
/// <para><b>Render modes.</b> In Static SSR two native <c>&lt;input type="date"&gt;</c> controls are rendered in a
/// group (<c>{name}.Start</c> and <c>{name}.End</c>), which form binding (<c>[SupplyParameterFromForm]</c>) converts
/// into a <see cref="DateRange"/>. In prerendering it is rendered as in interactive. With interactivity, the dialog
/// uses the popup support module and <c>DateCalendar.razor.js</c>, which load when it is opened.</para>
/// </remarks>
public partial class DateRangePicker
{
    private DateCalendar? _calendar;
    private DateOnly? _pendingStart;

    /// <summary>Accessible name of the second native control (end) in Static SSR. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerRangeEnd"/>).</summary>
    [Parameter] public string? EndLabel { get; set; }

    /// <inheritdoc />
    protected override string DefaultToggleLabel => GetText(Ph4TextKeys.DatePickerChooseDates);

    /// <inheritdoc />
    protected override bool CanClear => Clearable ?? true;

    private string Separator => GetText(Ph4TextKeys.DatePickerRangeSeparator);

    private DateOnly? ShownStart => _pendingStart ?? CurrentValue?.Start;

    private DateOnly? ShownEnd => _pendingStart is null ? CurrentValue?.End : null;

    private string PopupClass => new CssBuilder(StyleProvider.DatePickerPopup()).AddClass("show").Build()!;

    private string? NativeMin => Native(Min);

    private string? NativeMax => Native(Max);

    private string? NativeName(string part) => NameAttributeValue is { Length: > 0 } nombre ? $"{nombre}.{part}" : null;

    private static string? Native(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        Element = Inline || IsStaticRendering ? null : InputElement;
    }

    /// <inheritdoc />
    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        Element = Inline || IsStaticRendering ? null : InputElement;
        return base.OnAfterRenderAsync(firstRender);
    }

    /// <inheritdoc />
    protected override Task FocusPopupAsync() => _calendar?.FocusAsync() ?? Task.CompletedTask;

    /// <inheritdoc />
    protected override void OnOpening() => _pendingStart = null;

    /// <inheritdoc />
    protected override void OnClosing() => _pendingStart = null;

    private async Task OnDateSelectedAsync(DateOnly date)
    {
        if (_pendingStart is not { } inicio)
        {
            _pendingStart = date;
            return;
        }

        _pendingStart = null;
        var (primero, ultimo) = inicio <= date ? (inicio, date) : (date, inicio);
        CurrentValueAsString = $"{Native(primero)}/{Native(ultimo)}";
        if (!Inline)
        {
            await CloseAfterSelectAsync();
        }
    }

    private async Task ClearAsync()
    {
        _pendingStart = null;
        CurrentValueAsString = null;
        await CloseAfterSelectAsync();
    }

    /// <inheritdoc />
    protected override string? FormatValueAsString(DateRange? value)
    {
        if (value?.Start is not { } inicio)
        {
            return null;
        }

        var texto = FormatDate(inicio.ToDateTime(TimeOnly.MinValue), "d");
        return value.End is { } fin ? $"{texto} {Separator} {FormatDate(fin.ToDateTime(TimeOnly.MinValue), "d")}" : texto;
    }

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, [MaybeNullWhen(false)] out DateRange? result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        result = null;
        validationErrorMessage = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        var nombre = DisplayName ?? FieldIdentifier.FieldName;
        var partes = Split(value.Trim());
        var fechas = new List<DateOnly>(2);
        foreach (var parte in partes)
        {
            if (!TryParseDateTime(parte, out var fecha))
            {
                validationErrorMessage = string.Format(Culture, ParsingErrorMessage ?? GetText(Ph4TextKeys.ValidationDate), nombre);
                return false;
            }

            var dia = DateOnly.FromDateTime(fecha);
            if (IsUnavailable(dia))
            {
                validationErrorMessage = string.Format(Culture, UnavailableErrorMessage ?? GetText(Ph4TextKeys.ValidationDateUnavailable), nombre);
                return false;
            }

            fechas.Add(dia);
        }

        var inicio = fechas[0];
        var fin = fechas.Count > 1 ? fechas[1] : inicio;
        result = inicio <= fin ? new DateRange { Start = inicio, End = fin } : new DateRange { Start = fin, End = inicio };
        return true;
    }

    // "2026-11-09/2026-11-15" (ISO, what the picker itself writes), "9/11/2026 a 15/11/2026" or "… - …"; a single
    // date if there is no separator.
    private string[] Split(string text)
    {
        var barra = text.Split('/');
        if (barra.Length == 2 && IsIso(barra[0]) && IsIso(barra[1]))
        {
            return barra;
        }

        foreach (var separador in new[] { $" {Separator} ", " – ", " — ", " - " })
        {
            var indice = text.IndexOf(separador, StringComparison.OrdinalIgnoreCase);
            if (indice > 0)
            {
                return [text[..indice], text[(indice + separador.Length)..]];
            }
        }

        return [text];
    }

    private static bool IsIso(string text) =>
        DateOnly.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
}
