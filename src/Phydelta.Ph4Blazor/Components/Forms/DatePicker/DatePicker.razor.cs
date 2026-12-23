using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Date, date-and-time, or time picker with its own calendar (replaces flatpickr): a text field with a button that
/// opens a dialog with the calendar (<see cref="DateCalendar"/>), the hours and minutes, and the "Today" (es: "Hoy")
/// and "Clear" (es: "Borrar") buttons. It is a <see cref="Ph4InputBase{TValue}"/>: <c>@bind-Value</c> inside an
/// <see cref="EditForm"/>, validation, and <see cref="FormField"/>. For a date range, use <see cref="DateRangePicker"/>;
/// for the native control without its own calendar, <see cref="FormDate{TValue}"/>.
/// </summary>
/// <typeparam name="TValue"><see cref="DateOnly"/>, <see cref="DateTime"/>, <see cref="DateTimeOffset"/>,
/// <see cref="TimeOnly"/>, or their nullable versions.</typeparam>
/// <example>
/// <code>
/// &lt;FormField Label="Start date"&gt;
///   &lt;DatePicker @bind-Value="booking.Start" Min="today" Format="dd/MM/yyyy" placeholder="dd/mm/yyyy" /&gt;
/// &lt;/FormField&gt;
/// &lt;DatePicker @bind-Value="appointment.Time" Mode="DatePickerMode.Time" aria-label="Time" /&gt;
/// &lt;DatePicker @bind-Value="day" Inline="true" ItemDisabled="d =&gt; d.DayOfWeek == DayOfWeek.Sunday" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Culture.</b> The field text, the month and day names, the first day of the week, and the 12- or 24-hour
/// clock come from the component's culture (that of a <see cref="Ph4Culture"/> or
/// <see cref="CultureInfo.CurrentCulture"/>). What is typed is parsed with <see cref="DatePickerBase{TValue}.Format"/>,
/// the culture's formats, or ISO (<c>2026-11-11</c>); text that is not a date, or a date that cannot be chosen, is a
/// validation error. "Today" (es: "Hoy") and the time zone of new <see cref="DateTimeOffset"/> values come from the
/// registered <see cref="TimeProvider"/>.</para>
/// <para><b>Accessibility</b> (ARIA <i>date picker dialog</i> pattern): the button has a name (<c>aria-label</c>),
/// <c>aria-haspopup="dialog"</c>, <c>aria-expanded</c>, and <c>aria-controls</c>; the dialog has <c>role="dialog"</c>
/// and <c>aria-modal</c>. The button or the down arrow on the field opens the dialog with the focus on the chosen day
/// (or on today); a click on the field opens it without taking its focus. Inside, the calendar's keyboard
/// (<see cref="DateCalendar"/>), Tab and Shift+Tab cycle, and Escape closes it and returns the focus. A click outside
/// or the focus leaving also closes it.</para>
/// <para><b>Render modes.</b> In Static SSR the native control is rendered (<c>&lt;input type="date"&gt;</c>,
/// <c>datetime-local</c>, or <c>time</c>, depending on <see cref="Mode"/>) with <c>name</c>, <c>min</c>, and
/// <c>max</c>, which is submitted with the form (the browser provides the calendar; individual disabled days cannot be
/// marked). In prerendering it is rendered as in interactive (field and button; the dialog opens as soon as there is
/// interactivity). With interactivity, the dialog uses the popup support module (<c>overlay.js</c>, Floating UI) and
/// <c>DateCalendar.razor.js</c>, which load when it is opened.</para>
/// </remarks>
public partial class DatePicker<TValue>
{
    private DateCalendar? _calendar;
    private ElementReference _hourInput;
    private bool _wasOpen;

    /// <summary>
    /// What is chosen: date (default), date and time, or time. With <see cref="DateOnly"/> it is always the date, and
    /// with <see cref="TimeOnly"/>, the time.
    /// </summary>
    [Parameter] public DatePickerMode? Mode { get; set; }

    /// <summary>24-hour clock (<see langword="true"/>) or 12-hour with AM/PM. Without a value, the culture's.</summary>
    [Parameter] public bool? Hour24 { get; set; }

    /// <summary>Step of the minute arrows (default 1).</summary>
    [Parameter] public int MinuteStep { get; set; } = 1;

    /// <summary>Whether the footer has the "Today" (es: "Hoy") button (or "Now" (es: "Ahora") with time) (default: yes).</summary>
    [Parameter] public bool ShowToday { get; set; } = true;

    /// <summary>Text of the "Today" (es: "Hoy") or "Now" (es: "Ahora") button. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerToday"/> or <see cref="Ph4TextKeys.DatePickerNow"/>).</summary>
    [Parameter] public string? TodayLabel { get; set; }

    /// <summary>Accessible name of the time group. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerChooseTime"/>).</summary>
    [Parameter] public string? TimeLabel { get; set; }

    /// <summary>Accessible name of the hours field. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerHour"/>).</summary>
    [Parameter] public string? HourLabel { get; set; }

    /// <summary>Accessible name of the minutes field. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerMinute"/>).</summary>
    [Parameter] public string? MinuteLabel { get; set; }

    /// <summary>Mode in use: that of <see cref="Mode"/>, except with <see cref="DateOnly"/> (date) and <see cref="TimeOnly"/> (time).</summary>
    protected DatePickerMode CurrentMode => DateValue<TValue>.IsTimeOnly
        ? DatePickerMode.Time
        : DateValue<TValue>.IsDateOnly ? DatePickerMode.Date : Mode ?? DatePickerMode.Date;

    /// <inheritdoc />
    protected override string DefaultToggleLabel =>
        GetText(CurrentMode == DatePickerMode.Time ? Ph4TextKeys.DatePickerChooseTime : Ph4TextKeys.DatePickerChooseDate);

    /// <inheritdoc />
    protected override bool CanClear => Clearable ?? DateValue<TValue>.IsNullable;

    private DateTime? CurrentDateTime => DateValue<TValue>.ToDateTime(CurrentValue);

    private DateOnly? SelectedDate => CurrentDateTime is { } v && CurrentMode != DatePickerMode.Time ? DateOnly.FromDateTime(v) : null;

    private RenderFragment DefaultIcon => CurrentMode == DatePickerMode.Time ? AuthIcons.Clock : AuthIcons.Calendar;

    private string PopupClass => new CssBuilder(StyleProvider.DatePickerPopup()).AddClass("show").Build()!;

    private string NativeType => CurrentMode switch
    {
        DatePickerMode.DateTime => "datetime-local",
        DatePickerMode.Time => "time",
        _ => "date",
    };

    private string? NativeValue => DateValue<TValue>.FormatNative(CurrentDateTime, CurrentMode);

    private string? NativeMin => Min is { } min && CurrentMode != DatePickerMode.Time
        ? DateValue<TValue>.FormatNative(min.ToDateTime(TimeOnly.MinValue), CurrentMode)
        : null;

    private string? NativeMax => Max is { } max && CurrentMode != DatePickerMode.Time
        ? DateValue<TValue>.FormatNative(max.ToDateTime(new TimeOnly(23, 59)), CurrentMode)
        : null;

    private bool Is12Hour => !(Hour24 ?? Culture.DateTimeFormat.ShortTimePattern.Contains('H', StringComparison.Ordinal));

    // Without a value, the dialog time starts at 12:00 (flatpickr defaultHour).
    private DateTime TimeBase => CurrentDateTime ?? Today.ToDateTime(new TimeOnly(12, 0));

    private string HourText
    {
        get
        {
            var hora = TimeBase.Hour;
            var mostrada = Is12Hour ? (hora % 12 == 0 ? 12 : hora % 12) : hora;
            return mostrada.ToString(Is12Hour ? "0" : "00", CultureInfo.InvariantCulture);
        }
    }

    private string MinuteText => TimeBase.Minute.ToString("00", CultureInfo.InvariantCulture);

    private string MeridiemText => TimeBase.Hour < 12 ? AmText : PmText;

    private string AmText => Culture.DateTimeFormat.AMDesignator is { Length: > 0 } am ? am : "AM";

    private string PmText => Culture.DateTimeFormat.PMDesignator is { Length: > 0 } pm ? pm : "PM";

    private string TodayText => TodayLabel ?? GetText(CurrentMode == DatePickerMode.Date ? Ph4TextKeys.DatePickerToday : Ph4TextKeys.DatePickerNow);

    private bool CanSelectToday => CurrentMode == DatePickerMode.Time || !IsUnavailable(Today);

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        DateValue<TValue>.EnsureSupported(nameof(DatePicker<TValue>));
        base.OnInitialized();
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        Element = Inline || IsStaticRendering ? null : InputElement;
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        Element = Inline || IsStaticRendering ? null : InputElement;
        await base.OnAfterRenderAsync(firstRender);
        var abierto = IsOpen;
        if (abierto && !_wasOpen && FocusCalendar && CurrentMode == DatePickerMode.Time && RendererInfo.IsInteractive)
        {
            await FocusHourAsync();
        }
        _wasOpen = abierto;
    }

    /// <inheritdoc />
    protected override Task FocusPopupAsync() =>
        _calendar is not null ? _calendar.FocusAsync() : FocusHourAsync();

    private async Task FocusHourAsync()
    {
        if (string.IsNullOrEmpty(_hourInput.Id))
        {
            return;
        }

        try
        {
            await _hourInput.FocusAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (InvalidOperationException)
        {
            // JavaScript is not available yet (prerendering).
        }
    }

    private async Task OnDateSelectedAsync(DateOnly date)
    {
        if (CurrentMode == DatePickerMode.DateTime)
        {
            // With a time, the chosen one is kept and the dialog stays open to adjust it (as flatpickr does).
            SetPicked(date.ToDateTime(TimeOnly.FromDateTime(TimeBase)));
            return;
        }

        SetPicked(date.ToDateTime(TimeOnly.MinValue));
        await CloseAfterSelectAsync();
    }

    private void OnHourChanged(ChangeEventArgs e)
    {
        if (!TryReadInt(e, out var hora))
        {
            return;
        }

        int hora24;
        if (Is12Hour)
        {
            hora = Math.Clamp(hora, 1, 12) % 12;
            hora24 = TimeBase.Hour >= 12 ? hora + 12 : hora;
        }
        else
        {
            hora24 = Math.Clamp(hora, 0, 23);
        }

        SetPicked(TimeBase.Date.AddHours(hora24).AddMinutes(TimeBase.Minute));
    }

    private void OnMinuteChanged(ChangeEventArgs e)
    {
        if (TryReadInt(e, out var minuto))
        {
            SetPicked(TimeBase.Date.AddHours(TimeBase.Hour).AddMinutes(Math.Clamp(minuto, 0, 59)));
        }
    }

    private void ToggleMeridiem() =>
        SetPicked(TimeBase.AddHours(TimeBase.Hour < 12 ? 12 : -12));

    private async Task SelectTodayAsync()
    {
        if (CurrentMode == DatePickerMode.Date)
        {
            SetPicked(Today.ToDateTime(TimeOnly.MinValue));
        }
        else
        {
            var ahora = TimeProvider.GetLocalNow().DateTime;
            SetPicked(new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, ahora.Minute, 0, DateTimeKind.Unspecified));
        }

        await CloseAfterSelectAsync();
    }

    private async Task ClearAsync()
    {
        CurrentValueAsString = null;
        await CloseAfterSelectAsync();
    }

    // Through CurrentValueAsString (with the ISO text, which is parsed without loss) and not CurrentValue: this way the
    // error from a previously mistyped text is cleared.
    private void SetPicked(DateTime value) =>
        CurrentValueAsString = DateValue<TValue>.FormatNative(value, CurrentMode == DatePickerMode.Date ? DatePickerMode.Date : DatePickerMode.DateTime);

    private static bool TryReadInt(ChangeEventArgs e, out int value) =>
        int.TryParse(Convert.ToString(e.Value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);

    /// <inheritdoc />
    protected override string? FormatValueAsString(TValue? value) => DateValue<TValue>.ToDateTime(value) is not { } v
        ? null
        : CurrentMode switch
        {
            DatePickerMode.DateTime => FormatDate(v, "g"),
            DatePickerMode.Time => FormatDate(v, "t"),
            _ => FormatDate(v, "d"),
        };

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, [MaybeNullWhen(false)] out TValue result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        // Empty with a nullable type: null is a valid result.
        result = default!;
        var nombre = DisplayName ?? FieldIdentifier.FieldName;
        if (string.IsNullOrWhiteSpace(value))
        {
            if (DateValue<TValue>.IsNullable)
            {
                validationErrorMessage = null;
                return true;
            }

            validationErrorMessage = FormatTextOr(ParsingErrorMessage, ParsingKey, nombre);
            return false;
        }

        DateTime fecha;
        if (CurrentMode == DatePickerMode.Time)
        {
            if (!TryParseTime(value, out var hora))
            {
                if (!TryParseDateTime(value, out var conFecha))
                {
                    validationErrorMessage = FormatTextOr(ParsingErrorMessage, ParsingKey, nombre);
                    return false;
                }

                hora = TimeOnly.FromDateTime(conFecha);
            }

            fecha = (CurrentDateTime?.Date ?? Today.ToDateTime(TimeOnly.MinValue)).Add(hora.ToTimeSpan());
        }
        else
        {
            if (!TryParseDateTime(value, out fecha))
            {
                validationErrorMessage = FormatTextOr(ParsingErrorMessage, ParsingKey, nombre);
                return false;
            }

            if (CurrentMode == DatePickerMode.Date)
            {
                fecha = fecha.Date;
            }

            if (IsUnavailable(DateOnly.FromDateTime(fecha)))
            {
                validationErrorMessage = FormatTextOr(UnavailableErrorMessage, Ph4TextKeys.ValidationDateUnavailable, nombre);
                return false;
            }
        }

        result = DateValue<TValue>.FromDateTime(fecha, CurrentValue, TimeProvider.LocalTimeZone);
        validationErrorMessage = null;
        return true;
    }

    private string ParsingKey => CurrentMode == DatePickerMode.Time ? Ph4TextKeys.ValidationTime : Ph4TextKeys.ValidationDate;

    private bool TryParseTime(string text, out TimeOnly value)
    {
        var texto = text.Trim();
        string[] iso = ["HH:mm", "HH:mm:ss", "H:mm"];
        if (TimeOnly.TryParseExact(texto, iso, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
        {
            return true;
        }

        if (Format is { Length: > 0 } formato && TimeOnly.TryParseExact(texto, formato, Culture, DateTimeStyles.AllowWhiteSpaces, out value))
        {
            return true;
        }

        return TimeOnly.TryParse(texto, Culture, DateTimeStyles.AllowWhiteSpaces, out value);
    }
}
