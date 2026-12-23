using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Monthly calendar (like flatpickr's): a header with the month, the year, and the arrows, and a six-week table with
/// the days of the month and the ones that complete the weeks. It is the building block of
/// <see cref="DatePicker{TValue}"/> and <see cref="DateRangePicker"/>, and it can be used on its own with <c>@bind-Value</c>.
/// </summary>
/// <example>
/// <code>
/// &lt;DateCalendar @bind-Value="day" Min="today" ItemDisabled="d =&gt; d.DayOfWeek == DayOfWeek.Sunday" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Culture.</b> Month and day names, the first day of the week, and the accessible name of each day come from
/// the component's culture (that of a <see cref="Ph4Culture"/> or <see cref="CultureInfo.CurrentCulture"/>).
/// "Today" (es: "Hoy") comes from the registered <see cref="TimeProvider"/> (local time in its time zone).</para>
/// <para><b>Accessibility</b> (ARIA <i>date picker dialog</i> pattern): <c>role="grid"</c> with the month as its name;
/// each day is a button with the full date as its name (<c>aria-label</c>), <c>aria-current="date"</c> on today,
/// <c>aria-selected</c> on the chosen cell, and <c>aria-disabled</c> on the days that cannot be chosen. Only one day
/// is in the tab order (<i>roving tabindex</i>). Keyboard: arrows (previous/next day, same column of the
/// previous/next week), Home/End (start and end of the week), PageUp/PageDown (previous/next month),
/// Shift+PageUp/PageDown (previous/next year), Enter and Space (choose).</para>
/// <para><b>Render modes.</b> In Static SSR the month is rendered as a read-only table: disabled days and no arrows
/// (they would do nothing). In prerendering, the same as in interactive. With interactivity it loads a small
/// JavaScript module (<c>DateCalendar.razor.js</c>) that only prevents the navigation keys from scrolling the page.</para>
/// </remarks>
public partial class DateCalendar : IAsyncDisposable
{
    private const int Weeks = 6;

    private readonly ElementReference[] _cells = new ElementReference[Weeks * 7];
    private ElementReference _grid;
    private DateOnly _month;
    private DateOnly _focus;
    private DateOnly? _anchor;
    private DateOnly? _monthParameter;
    private bool _initialized;
    private bool _focusPending;
    private DatePickerJsModule? _module;
    private OverlayJsHandle? _gridHandle;
    private volatile bool _disposed;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Chosen date. Supports <c>@bind-Value</c>. Not used with <see cref="RangeStart"/> or <see cref="RangeEnd"/>.</summary>
    [Parameter] public DateOnly? Value { get; set; }

    /// <summary>Raised when a day is chosen (click, Enter, or Space).</summary>
    [Parameter] public EventCallback<DateOnly?> ValueChanged { get; set; }

    /// <summary>First day of the marked range (<see cref="DateRangePicker"/>). With it, the calendar marks a range.</summary>
    [Parameter] public DateOnly? RangeStart { get; set; }

    /// <summary>Last day of the marked range.</summary>
    [Parameter] public DateOnly? RangeEnd { get; set; }

    /// <summary>Raised when a day is chosen, also in range mode (used by the pickers).</summary>
    [Parameter] public EventCallback<DateOnly> OnDateSelected { get; set; }

    /// <summary>
    /// Month shown (any day of the month). Supports <c>@bind-Month</c>. Without it, the month of the chosen date or of
    /// today, and the calendar manages it by itself.
    /// </summary>
    [Parameter] public DateOnly? Month { get; set; }

    /// <summary>Raised when the month changes (arrows, year, keyboard), with the first day of the month.</summary>
    [Parameter] public EventCallback<DateOnly> MonthChanged { get; set; }

    /// <summary>First day that can be chosen (<c>minDate</c> in flatpickr).</summary>
    [Parameter] public DateOnly? Min { get; set; }

    /// <summary>Last day that can be chosen (<c>maxDate</c> in flatpickr).</summary>
    [Parameter] public DateOnly? Max { get; set; }

    /// <summary>Individual days that cannot be chosen (<c>disable</c> in flatpickr).</summary>
    [Parameter] public IEnumerable<DateOnly>? DisabledDates { get; set; }

    /// <summary>Rule for the days that cannot be chosen (for example, weekends).</summary>
    [Parameter] public Func<DateOnly, bool>? ItemDisabled { get; set; }

    /// <summary>First day of the week. Without it, the culture's (Monday in <c>es-ES</c>, Sunday in <c>en-US</c>).</summary>
    [Parameter] public DayOfWeek? FirstDayOfWeek { get; set; }

    /// <summary>Whether the days of the previous and next month that complete the weeks are rendered (default: yes).</summary>
    [Parameter] public bool ShowOutsideDays { get; set; } = true;

    /// <summary>
    /// Standalone on the page, with its own border and background (default). <see langword="false"/> inside a picker's
    /// dialog, which already sets them.
    /// </summary>
    [Parameter] public bool Inline { get; set; } = true;

    /// <summary>Disables the whole calendar.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Moves the focus to the active day when it appears (the pickers use it when the dialog is opened with the button or the keyboard).</summary>
    [Parameter] public bool AutoFocus { get; set; }

    /// <summary>Accessible name of the previous-month button. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerPreviousMonth"/>).</summary>
    [Parameter] public string? PreviousMonthLabel { get; set; }

    /// <summary>Accessible name of the next-month button. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerNextMonth"/>).</summary>
    [Parameter] public string? NextMonthLabel { get; set; }

    /// <summary>Accessible name of the year field. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerYear"/>).</summary>
    [Parameter] public string? YearLabel { get; set; }

    /// <summary>First day of the month shown.</summary>
    public DateOnly DisplayedMonth => _month;

    /// <summary>Active day (the one that has or will have the focus).</summary>
    public DateOnly ActiveDate => _focus;

    private DateOnly Today => DateOnly.FromDateTime(TimeProvider.GetLocalNow().DateTime);

    private DayOfWeek CurrentFirstDayOfWeek => FirstDayOfWeek ?? Culture.DateTimeFormat.FirstDayOfWeek;

    private DateOnly GridStart
    {
        get
        {
            var desfase = ((int)_month.DayOfWeek - (int)CurrentFirstDayOfWeek + 7) % 7;
            return _month.AddDays(-desfase);
        }
    }

    private string MonthName
    {
        get
        {
            var nombre = Culture.DateTimeFormat.GetMonthName(_month.Month);
            return nombre.Length == 0 ? nombre : Culture.TextInfo.ToUpper(nombre[0]) + nombre[1..];
        }
    }

    private string GridLabel => _month.ToDateTime(TimeOnly.MinValue).ToString("Y", Culture);

    private string? MinYear => Min?.Year.ToString(CultureInfo.InvariantCulture);

    private string? MaxYear => Max?.Year.ToString(CultureInfo.InvariantCulture);

    private bool CanGoPrevious => Min is not { } min || _month > FirstOfMonth(min);

    private bool CanGoNext => Max is not { } max || _month < FirstOfMonth(max);

    /// <summary>Whether <paramref name="date"/> cannot be chosen (outside <see cref="Min"/>/<see cref="Max"/> or disabled).</summary>
    public bool IsUnavailable(DateOnly date) =>
        IsOutOfRange(date) || DisabledDates?.Contains(date) == true || (ItemDisabled?.Invoke(date) ?? false);

    private bool IsOutOfRange(DateOnly date) => (Min is { } min && date < min) || (Max is { } max && date > max);

    /// <summary>Moves the focus to the active day (with interactivity; without it does nothing).</summary>
    public async Task FocusAsync()
    {
        var indice = _focus.DayNumber - GridStart.DayNumber;
        if (indice < 0 || indice >= _cells.Length || string.IsNullOrEmpty(_cells[indice].Id))
        {
            return;
        }

        try
        {
            await _cells[indice].FocusAsync();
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

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        var ancla = Value ?? RangeStart ?? RangeEnd;
        if (!_initialized)
        {
            _initialized = true;
            _anchor = ancla;
            _monthParameter = Month is { } m ? FirstOfMonth(m) : null;
            var hoy = Today;
            var inicial = ancla ?? (_monthParameter is { } pedido && pedido != FirstOfMonth(hoy) ? pedido : hoy);
            _focus = Clamp(inicial);
            _month = _monthParameter ?? FirstOfMonth(_focus);
            if (FirstOfMonth(_focus) != _month)
            {
                _focus = Clamp(_month);
            }
            return;
        }

        var mesPedido = Month is { } p ? FirstOfMonth(p) : (DateOnly?)null;
        if (mesPedido != _monthParameter)
        {
            _monthParameter = mesPedido;
            if (mesPedido is { } nuevo && nuevo != _month)
            {
                _month = nuevo;
                _focus = Clamp(SameDayIn(nuevo, _focus));
            }
        }

        if (ancla != _anchor)
        {
            _anchor = ancla;
            if (ancla is { } fecha && fecha != _focus)
            {
                _focus = Clamp(fecha);
                _month = FirstOfMonth(_focus);
            }
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed)
        {
            return;
        }

        if (firstRender)
        {
            if (AutoFocus)
            {
                await FocusAsync();
            }

            _module = new DatePickerJsModule(JS);
            _gridHandle = await _module.GridAsync(_grid);
            if (_disposed && _gridHandle is not null)
            {
                await _gridHandle.DisposeAsync();
                _gridHandle = null;
            }
        }
        else if (_focusPending)
        {
            _focusPending = false;
            await FocusAsync();
        }
    }

    private DateCalendarDayState GetState(DateOnly date)
    {
        var estado = DateCalendarDayState.None;
        if (date == Today)
        {
            estado |= DateCalendarDayState.Today;
        }

        if (date.Month != _month.Month || date.Year != _month.Year)
        {
            estado |= DateCalendarDayState.OutsideMonth;
        }

        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            estado |= DateCalendarDayState.Weekend;
        }

        if (IsUnavailable(date))
        {
            estado |= DateCalendarDayState.Disabled;
        }

        if (RangeStart is not null || RangeEnd is not null)
        {
            if (date == RangeStart)
            {
                estado |= DateCalendarDayState.Selected | DateCalendarDayState.RangeStart;
            }

            if (date == RangeEnd)
            {
                estado |= DateCalendarDayState.Selected | DateCalendarDayState.RangeEnd;
            }

            if (RangeStart is { } inicio && RangeEnd is { } fin && date > inicio && date < fin)
            {
                estado |= DateCalendarDayState.InRange;
            }
        }
        else if (date == Value)
        {
            estado |= DateCalendarDayState.Selected;
        }

        return estado;
    }

    private async Task SelectAsync(DateOnly date)
    {
        if (Disabled || IsUnavailable(date))
        {
            return;
        }

        _focus = date;
        if (FirstOfMonth(date) != _month)
        {
            // A day of another month: the pressed button becomes another day; focus follows the date.
            _focusPending = true;
            await SetMonthAsync(FirstOfMonth(date));
        }
        _anchor = RangeStart is null && RangeEnd is null ? date : _anchor;
        await ValueChanged.InvokeAsync(date);
        await OnDateSelected.InvokeAsync(date);
    }

    private Task PreviousMonthAsync() => MoveMonthAsync(-1);

    private Task NextMonthAsync() => MoveMonthAsync(1);

    private async Task MoveMonthAsync(int months)
    {
        var mes = _month.AddMonths(months);
        _focus = Clamp(SameDayIn(mes, _focus));
        await SetMonthAsync(FirstOfMonth(_focus));
    }

    private async Task OnYearChangedAsync(ChangeEventArgs e)
    {
        if (!int.TryParse(Convert.ToString(e.Value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out var anio)
            || anio < DateOnly.MinValue.Year || anio > DateOnly.MaxValue.Year)
        {
            return;
        }

        var mes = new DateOnly(anio, _month.Month, 1);
        _focus = Clamp(SameDayIn(mes, _focus));
        await SetMonthAsync(FirstOfMonth(_focus));
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        if (Disabled || e.AltKey || e.CtrlKey || e.MetaKey)
        {
            return;
        }

        DateOnly? destino = e.Key switch
        {
            "ArrowLeft" => Add(_focus, -1),
            "ArrowRight" => Add(_focus, 1),
            "ArrowUp" => Add(_focus, -7),
            "ArrowDown" => Add(_focus, 7),
            "Home" => Add(_focus, -(((int)_focus.DayOfWeek - (int)CurrentFirstDayOfWeek + 7) % 7)),
            "End" => Add(_focus, 6 - (((int)_focus.DayOfWeek - (int)CurrentFirstDayOfWeek + 7) % 7)),
            "PageUp" => SafeAddMonths(_focus, e.ShiftKey ? -12 : -1),
            "PageDown" => SafeAddMonths(_focus, e.ShiftKey ? 12 : 1),
            _ => null,
        };

        if (destino is not { } fecha)
        {
            return;
        }

        _focus = Clamp(fecha);
        _focusPending = true;
        await SetMonthAsync(FirstOfMonth(_focus));
    }

    private async Task SetMonthAsync(DateOnly month)
    {
        if (month == _month)
        {
            return;
        }

        _month = month;
        await MonthChanged.InvokeAsync(month);
    }

    private DateOnly Clamp(DateOnly date)
    {
        if (Min is { } min && date < min)
        {
            return min;
        }

        return Max is { } max && date > max ? max : date;
    }

    private static DateOnly FirstOfMonth(DateOnly date) => new(date.Year, date.Month, 1);

    private static DateOnly SameDayIn(DateOnly month, DateOnly day) =>
        new(month.Year, month.Month, Math.Min(day.Day, DateTime.DaysInMonth(month.Year, month.Month)));

    private static DateOnly Add(DateOnly date, int days)
    {
        var numero = Math.Clamp(date.DayNumber + days, DateOnly.MinValue.DayNumber, DateOnly.MaxValue.DayNumber);
        return DateOnly.FromDayNumber(numero);
    }

    private static DateOnly SafeAddMonths(DateOnly date, int months)
    {
        var total = date.Year * 12 + date.Month - 1 + months;
        if (total < 12 || total >= 10000 * 12)
        {
            return date;
        }

        return date.AddMonths(months);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_gridHandle is not null)
        {
            await _gridHandle.DisposeAsync();
            _gridHandle = null;
        }

        if (_module is not null)
        {
            await _module.DisposeAsync();
            _module = null;
        }

        GC.SuppressFinalize(this);
    }
}
