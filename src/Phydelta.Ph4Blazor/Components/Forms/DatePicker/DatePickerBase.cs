using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Base of <see cref="DatePicker{TValue}"/> and <see cref="DateRangePicker"/>: an <see cref="Ph4InputBase{TValue}"/>
/// with the text field, the button that opens the dialog with the calendar, the limits (<see cref="Min"/>,
/// <see cref="Max"/>, disabled days), and the dialog's JavaScript (positioning with Floating UI, closing with Escape,
/// click outside or focus outside, Tab cycling).
/// </summary>
/// <typeparam name="TValue">Type of the bound value.</typeparam>
/// <remarks>
/// <para>Additional attributes (<c>id</c>, <c>class</c>, <c>placeholder</c>, <c>disabled</c>, <c>aria-*</c>…) go to the
/// text field (to the native control in Static SSR), as in Blazor's <c>Input*</c> components; <c>class</c> is added to
/// the theme's classes. See <c>docs/forms.md</c>.</para>
/// </remarks>
public abstract class DatePickerBase<TValue> : Ph4InputBase<TValue>, IAsyncDisposable
{
    private OverlayJsModule? _overlay;
    private DatePickerJsModule? _module;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _position;
    private OverlayJsHandle? _dismiss;
    private OverlayJsHandle? _cycle;
    private bool _attached;
    private bool _syncing;
    private bool _resync;
    private volatile bool _disposed;
    private FocusTarget _focusPending;

    private enum FocusTarget
    {
        None,
        Toggle,
        Input,
    }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Clock for today and the time zone of new <see cref="DateTimeOffset"/> values.</summary>
    [Inject] protected TimeProvider TimeProvider { get; set; } = default!;

    /// <summary>First day that can be chosen (<c>minDate</c> in flatpickr). Anything typed before it is a validation error.</summary>
    [Parameter] public DateOnly? Min { get; set; }

    /// <summary>Last day that can be chosen (<c>maxDate</c> in flatpickr).</summary>
    [Parameter] public DateOnly? Max { get; set; }

    /// <summary>Individual days that cannot be chosen (<c>disable</c> in flatpickr).</summary>
    [Parameter] public IEnumerable<DateOnly>? DisabledDates { get; set; }

    /// <summary>Rule for the days that cannot be chosen (for example, weekends).</summary>
    [Parameter] public Func<DateOnly, bool>? ItemDisabled { get; set; }

    /// <summary>First day of the week in the calendar. Without it, the culture's.</summary>
    [Parameter] public DayOfWeek? FirstDayOfWeek { get; set; }

    /// <summary>
    /// Calendar always visible on the page, with no field or dialog (<c>inline</c> in flatpickr). In Static SSR it renders
    /// the native control.
    /// </summary>
    [Parameter] public bool Inline { get; set; }

    /// <summary>Side of the field on which the dialog opens (default: below; if it does not fit, on the opposite side).</summary>
    [Parameter] public Placement Placement { get; set; } = Placement.Bottom;

    /// <summary>
    /// Date format in the field (<see cref="DateTime.ToString(string, IFormatProvider)"/> with the component's culture;
    /// flatpickr's <c>dateFormat</c>). Without it, the culture's short format. What is typed is parsed with this format
    /// or, if it does not match, with the culture's formats.
    /// </summary>
    [Parameter] public string? Format { get; set; }

    /// <summary>Whether the dialog's footer has the "Clear" (es: "Borrar") button (default: if the value accepts null).</summary>
    [Parameter] public bool? Clearable { get; set; }

    /// <summary>Accessible name of the button and of the dialog. Without a value, the localized text according to the mode.</summary>
    [Parameter] public string? ToggleLabel { get; set; }

    /// <summary>Content of the button (default: a calendar or clock icon).</summary>
    [Parameter] public RenderFragment? ToggleContent { get; set; }

    /// <summary>Accessible name of the previous-month button. Without a value, the localized text.</summary>
    [Parameter] public string? PreviousMonthLabel { get; set; }

    /// <summary>Accessible name of the next-month button. Without a value, the localized text.</summary>
    [Parameter] public string? NextMonthLabel { get; set; }

    /// <summary>Text of the "Clear" (es: "Borrar") button. Without a value, the localized text (<see cref="Ph4TextKeys.DatePickerClear"/>).</summary>
    [Parameter] public string? ClearLabel { get; set; }

    /// <summary>
    /// Message if the typed text is not a date (<c>{0}</c> = field name). Without a value, the localized text
    /// (<see cref="Ph4TextKeys.ValidationDate"/> or <see cref="Ph4TextKeys.ValidationTime"/>).
    /// </summary>
    [Parameter] public string? ParsingErrorMessage { get; set; }

    /// <summary>
    /// Message if the typed date cannot be chosen (<c>{0}</c> = field name). Without a value, the localized text
    /// (<see cref="Ph4TextKeys.ValidationDateUnavailable"/>).
    /// </summary>
    [Parameter] public string? UnavailableErrorMessage { get; set; }

    /// <summary>
    /// Raised when the dialog opens (<see langword="true"/>) or closes. It is an event, not a link: the state is read in
    /// <see cref="IsOpen"/> and changed with <see cref="OpenAsync"/>/<see cref="CloseAsync"/>.
    /// </summary>
    [Parameter] public EventCallback<bool> OnOpenChanged { get; set; }

    /// <summary>Whether the dialog is open.</summary>
    public bool IsOpen { get; private set; }

    /// <summary>The text field, to give it focus with <c>FocusAsync()</c> (no value in Static SSR or inline).</summary>
    public ElementReference? Element { get; protected set; }

    /// <summary>Container (field, button, and dialog).</summary>
    protected ElementReference ContainerElement { get; set; }

    /// <summary>Button that opens the dialog.</summary>
    protected ElementReference ToggleElement { get; set; }

    /// <summary>Text field (positioning reference).</summary>
    protected ElementReference InputElement { get; set; }

    /// <summary>The dialog.</summary>
    protected ElementReference PopupElement { get; set; }

    /// <summary>Whether the calendar should get the focus when it appears (opened with the button or the keyboard).</summary>
    protected bool FocusCalendar { get; private set; }

    /// <summary>Id of the dialog (for <c>aria-controls</c>).</summary>
    protected string PopupId { get; } = ElementIds.Next("datepicker");

    /// <summary>Today according to <see cref="TimeProvider"/>.</summary>
    protected DateOnly Today => DateOnly.FromDateTime(TimeProvider.GetLocalNow().DateTime);

    /// <summary>
    /// <c>placeholder</c> of the field: that of the attributes or, in a <see cref="FloatingLabel"/>, the label.
    /// </summary>
    protected string? PlaceholderText => AdditionalAttributes is not null && AdditionalAttributes.TryGetValue("placeholder", out var valor)
        ? Convert.ToString(valor, CultureInfo.InvariantCulture)
        : FormField is { Floating: true } campo ? campo.Label : null;

    /// <summary>Localized text of the button and of the dialog according to the mode.</summary>
    protected abstract string DefaultToggleLabel { get; }

    /// <summary>Accessible name of the button and of the dialog.</summary>
    protected string CurrentToggleLabel => ToggleLabel ?? DefaultToggleLabel;

    /// <summary>Whether the "Clear" (es: "Borrar") button is rendered.</summary>
    protected abstract bool CanClear { get; }

    /// <summary>Whether <paramref name="date"/> cannot be chosen (outside <see cref="Min"/>/<see cref="Max"/> or disabled).</summary>
    protected bool IsUnavailable(DateOnly date) =>
        IsOutOfRange(date) || DisabledDates?.Contains(date) == true || (ItemDisabled?.Invoke(date) ?? false);

    private bool IsOutOfRange(DateOnly date) => (Min is { } min && date < min) || (Max is { } max && date > max);

    /// <summary>Format of a date in the field: <see cref="Format"/> or <paramref name="defaultFormat"/>, with the component's culture.</summary>
    protected string FormatDate(DateTime value, string defaultFormat) => value.ToString(Format ?? defaultFormat, Culture);

    /// <summary>
    /// Parses a typed date (or date and time): ISO (<c>yyyy-MM-dd</c>, <c>yyyy-MM-ddTHH:mm</c>, the format of the native
    /// controls), <see cref="Format"/>, or the culture's formats.
    /// </summary>
    protected bool TryParseDateTime(string text, out DateTime value)
    {
        var texto = text.Trim();
        string[] iso = ["yyyy-MM-dd", "yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm"];
        if (DateTime.TryParseExact(texto, iso, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
        {
            return true;
        }

        if (Format is { Length: > 0 } formato
            && DateTime.TryParseExact(texto, formato, Culture, DateTimeStyles.AllowWhiteSpaces, out value))
        {
            return true;
        }

        return DateTime.TryParse(texto, Culture, DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.NoCurrentDateDefault, out value)
            && value != DateTime.MinValue;
    }

    /// <summary>Opens the dialog (does nothing inline, in Static SSR, disabled, or read-only).</summary>
    public Task OpenAsync() => SetOpenAsync(true, focusCalendar: false);

    /// <summary>Closes the dialog.</summary>
    public Task CloseAsync() => SetOpenAsync(false);

    /// <summary>Click on the button: opens it (with the focus on the calendar) or closes it.</summary>
    protected Task OnToggleClickAsync() => IsOpen
        ? SetOpenAsync(false, FocusTarget.Toggle)
        : SetOpenAsync(true, focusCalendar: true);

    /// <summary>Click on the field: opens the dialog without taking its focus (you can keep typing).</summary>
    protected Task OnInputClickAsync() => IsOpen ? Task.CompletedTask : SetOpenAsync(true, focusCalendar: false);

    /// <summary>Down arrow (or Alt+down arrow) on the field: opens the dialog with the focus on the calendar.</summary>
    protected Task OnInputKeyDownAsync(KeyboardEventArgs e) =>
        e.Key == "ArrowDown" && !e.CtrlKey && !e.MetaKey
            ? IsOpen ? FocusPopupAsync() : SetOpenAsync(true, focusCalendar: true)
            : Task.CompletedTask;

    /// <summary>Moves the focus to the calendar of the open dialog.</summary>
    protected virtual Task FocusPopupAsync() => Task.CompletedTask;

    /// <summary>Closes the dialog after choosing and returns the focus to the button.</summary>
    protected Task CloseAfterSelectAsync() => SetOpenAsync(false, FocusTarget.Toggle);

    /// <summary>Called when the dialog opens (to prepare the calendar's state).</summary>
    protected virtual void OnOpening()
    {
    }

    /// <summary>Called when the dialog closes (to discard anything left half-done).</summary>
    protected virtual void OnClosing()
    {
    }

    private Task SetOpenAsync(bool open, FocusTarget returnFocus = FocusTarget.None, bool focusCalendar = false)
    {
        if (open && (Inline || IsStaticRendering || IsDisabled || IsReadOnly))
        {
            return Task.CompletedTask;
        }

        return SetOpenCoreAsync(open, returnFocus, focusCalendar);
    }

    private async Task SetOpenCoreAsync(bool open, FocusTarget returnFocus, bool focusCalendar)
    {
        if (IsOpen == open || _disposed)
        {
            return;
        }

        if (open)
        {
            OnOpening();
        }
        else
        {
            OnClosing();
        }

        IsOpen = open;
        FocusCalendar = open && focusCalendar;
        _focusPending = open ? FocusTarget.None : returnFocus;
        StateHasChanged();
        await OnOpenChanged.InvokeAsync(open);
    }

    private Task OnDismissedAsync(OverlayDismissReason reason) => InvokeAsync(() => reason switch
    {
        OverlayDismissReason.Escape => SetOpenAsync(false, FocusCalendar ? FocusTarget.Toggle : FocusTarget.Input),
        OverlayDismissReason.ClickOutside or OverlayDismissReason.FocusOutside => SetOpenAsync(false),
        _ => Task.CompletedTask,
    });

    /// <inheritdoc />
    protected override Task OnAfterRenderAsync(bool firstRender) =>
        RendererInfo.IsInteractive ? SyncJsAsync() : Task.CompletedTask;

    private async Task SyncJsAsync()
    {
        if (_syncing)
        {
            _resync = true;
            return;
        }

        _syncing = true;
        try
        {
            do
            {
                _resync = false;
                if (_disposed)
                {
                    return;
                }

                if (IsOpen && !_attached)
                {
                    await AttachAsync();
                }
                else if (!IsOpen && _attached)
                {
                    await DetachAsync();
                }

                if (!IsOpen && _focusPending != FocusTarget.None)
                {
                    var destino = _focusPending == FocusTarget.Toggle ? ToggleElement : InputElement;
                    _focusPending = FocusTarget.None;
                    await FocusElementAsync(destino);
                }
            }
            while (_resync);
        }
        finally
        {
            _syncing = false;
        }
    }

    private async Task AttachAsync()
    {
        _attached = true;
        _overlay ??= new OverlayJsModule(JS);
        _module ??= new DatePickerJsModule(JS);
        var opciones = new FloatingOptions { Side = Placement, Alignment = FloatingAlignment.Start, Offset = 4 };
        _position = await KeepAsync(_overlay.PositionAsync(InputElement, PopupElement, opciones));
        _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks { Dismissed = OnDismissedAsync });
        _dismiss = await KeepAsync(_overlay.DismissAsync(ContainerElement, PopupElement, _callbacks));
        _cycle = await KeepAsync(_module.CycleFocusAsync(PopupElement));
    }

    private async Task DetachAsync()
    {
        _attached = false;
        await DisposeHandleAsync(ref _cycle);
        await DisposeHandleAsync(ref _dismiss);
        await DisposeHandleAsync(ref _position);
    }

    private static async Task FocusElementAsync(ElementReference element)
    {
        if (string.IsNullOrEmpty(element.Id))
        {
            return;
        }

        try
        {
            await element.FocusAsync();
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

    private async Task<OverlayJsHandle?> KeepAsync(ValueTask<OverlayJsHandle?> pending)
    {
        var handle = await pending;
        if (handle is not null && _disposed)
        {
            await handle.DisposeAsync();
            return null;
        }
        return handle;
    }

    private static ValueTask DisposeHandleAsync(ref OverlayJsHandle? handle)
    {
        var actual = handle;
        handle = null;
        return actual?.DisposeAsync() ?? ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        await DisposeHandleAsync(ref _cycle);
        await DisposeHandleAsync(ref _dismiss);
        await DisposeHandleAsync(ref _position);
        if (_module is not null)
        {
            await _module.DisposeAsync();
            _module = null;
        }

        if (_overlay is not null)
        {
            await _overlay.DisposeAsync();
            _overlay = null;
        }

        _callbacks?.Dispose();
        _callbacks = null;
        // With IAsyncDisposable the renderer no longer calls Dispose(): what InputBase does is done here (removing the listener
        // from the EditContext).
        ((IDisposable)this).Dispose();
        GC.SuppressFinalize(this);
    }
}
