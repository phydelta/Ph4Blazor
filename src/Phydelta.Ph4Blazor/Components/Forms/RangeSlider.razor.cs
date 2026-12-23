using System.Globalization;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Single or double slider with tooltips and marks (replaces <c>nouislider</c>). Single with <c>@bind-Value</c>; double
/// (a range) with <c>@bind-Lower</c> and <c>@bind-Upper</c>. Each handle is a native <c>&lt;input type="range"&gt;</c>,
/// so the keyboard, touch, accessibility (<c>role="slider"</c>), and submission with the form are the browser's.
/// </summary>
/// <typeparam name="TValue"><see cref="int"/>, <see cref="long"/>, <see cref="short"/>, <see cref="float"/>,
/// <see cref="double"/>, <see cref="decimal"/>, or their nullable versions.</typeparam>
/// <example>
/// <code>
/// &lt;RangeSlider @bind-Value="settings.Volume" /&gt;
/// &lt;RangeSlider @bind-Lower="filter.From" @bind-Upper="filter.To" Min="0" Max="250" MarkStep="50" Color="Color.Success" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Limits.</b> <see cref="Min"/>, <see cref="Max"/>, and <see cref="Step"/> are those of the range (default 0,
/// 100, and 1, like noUiSlider); <see cref="Lower"/> and <see cref="Upper"/> are the values chosen on the double slider.
/// The handles do not cross: the lower one does not go past the upper one, or the other way around.</para>
/// <para><b>Accessibility.</b> Each handle has a name (<see cref="LowerLabel"/>/<see cref="UpperLabel"/>; on the double,
/// "Minimum" and "Maximum" by default) and <c>aria-valuetext</c> with the formatted value (<see cref="Format"/>).
/// Inside a <see cref="FormField"/>, the label points to the first handle, and the help and the errors are linked with
/// <c>aria-describedby</c>. The tooltips and marks are decorative (<c>aria-hidden</c>).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/>, and the additional attributes go to
/// the container; <see cref="Ph4ComponentBase.Id"/> too (the handles take the one from the <see cref="FormField"/> or
/// <c>{Id}-lower</c>/<c>{Id}-upper</c>).</para>
/// <para><b>CSP.</b> The position of the colored track and of the tooltips is set by the <c>RangeSlider.razor.js</c>
/// module through CSSOM (properties <c>--p4b-range-start</c>/<c>--p4b-range-end</c>): it generates no <c>style</c>
/// attributes.</para>
/// <para><b>Render modes.</b> In Static SSR it degrades to one or two native
/// <c>&lt;input type="range" class="form-range"&gt;</c> (with its label in the double) that are submitted with the form,
/// and the marks go to a <c>&lt;datalist&gt;</c>; there is no colored track or tooltips, and the server must check that
/// the minimum does not exceed the maximum. In prerendering it is rendered as in interactive; the JS module (position of
/// the track and tooltips, and keeping the handles from crossing while dragging) loads on the first interactive
/// render.</para>
/// </remarks>
public partial class RangeSlider<TValue> : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/Forms/RangeSlider.razor.js";
    internal const string CreateFunction = "create";
    internal const string UpdateFunction = "update";
    internal const string DisposeFunction = "dispose";

    private readonly string _generatedId = ElementIds.Next("range");
    private readonly Expression<Func<TValue>> _ownValueExpression;
    private readonly Expression<Func<TValue>> _ownLowerExpression;
    private readonly Expression<Func<TValue>> _ownUpperExpression;
    private ElementReference _track;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private bool _dual;
    private volatile bool _disposed;
    private decimal? _liveLower;
    private decimal? _liveUpper;
    private (decimal?, decimal?) _positioned;

    /// <summary>Creates the component.</summary>
    public RangeSlider()
    {
        _ownValueExpression = () => Value!;
        _ownLowerExpression = () => Lower!;
        _ownUpperExpression = () => Upper!;
    }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Lower value of the double slider. Use <c>@bind-Lower</c> (with <c>@bind-Upper</c>).</summary>
    [Parameter] public TValue? Lower { get; set; }

    /// <summary>Called when <see cref="Lower"/> changes.</summary>
    [Parameter] public EventCallback<TValue> LowerChanged { get; set; }

    /// <summary>Expression of <see cref="Lower"/> (set by <c>@bind-Lower</c>): identifies the field for validation.</summary>
    [Parameter] public Expression<Func<TValue>>? LowerExpression { get; set; }

    /// <summary>Upper value of the double slider. Use <c>@bind-Upper</c> (with <c>@bind-Lower</c>).</summary>
    [Parameter] public TValue? Upper { get; set; }

    /// <summary>Called when <see cref="Upper"/> changes.</summary>
    [Parameter] public EventCallback<TValue> UpperChanged { get; set; }

    /// <summary>Expression of <see cref="Upper"/> (set by <c>@bind-Upper</c>).</summary>
    [Parameter] public Expression<Func<TValue>>? UpperExpression { get; set; }

    /// <summary>Start of the range (<c>min</c> of the handles). Default 0.</summary>
    [Parameter] public decimal Min { get; set; }

    /// <summary>End of the range (<c>max</c> of the handles). Default 100.</summary>
    [Parameter] public decimal Max { get; set; } = 100;

    /// <summary>Step (<c>step</c>). Default 1.</summary>
    [Parameter] public decimal Step { get; set; } = 1;

    /// <summary>Whether the bound values change while dragging (<c>oninput</c>) and not only on release.</summary>
    [Parameter] public bool Immediate { get; set; }

    /// <summary>Shows the value over the handle when hovering, dragging, or focusing. Default: yes.</summary>
    [Parameter] public bool Tooltips { get; set; } = true;

    /// <summary>
    /// Distance between marks below the track, from <see cref="Min"/> (without a value, none). The marks are evenly spread:
    /// use a divisor of <c>Max − Min</c>.
    /// </summary>
    [Parameter] public decimal? MarkStep { get; set; }

    /// <summary>Whether the marks show their value. Default: yes.</summary>
    [Parameter] public bool MarkLabels { get; set; } = true;

    /// <summary>Text of a value (tooltips, marks, and <c>aria-valuetext</c>). Default: the number with the component's culture.</summary>
    [Parameter] public Func<decimal, string>? Format { get; set; }

    /// <summary>Color of the selected range (the theme's colors; <c>noUi-primary</c>...). Default <see cref="Color.Primary"/>.</summary>
    [Parameter] public Color Color { get; set; } = Color.Primary;

    /// <summary>Thickness of the track.</summary>
    [Parameter] public RangeSliderTrack Track { get; set; }

    /// <summary>Shape of the handles.</summary>
    [Parameter] public RangeSliderHandle Handle { get; set; }

    /// <summary>Handles in the color of <see cref="Color"/> (<c>noUi-handle-primary</c>).</summary>
    [Parameter] public bool SolidHandle { get; set; }


    /// <summary>
    /// Accessible name of the lower (or only) handle. In the double, without a value, the localized text
    /// (<see cref="Ph4TextKeys.RangeSliderLower"/>); in the single, none (the <see cref="FormField"/>'s label provides it).
    /// </summary>
    [Parameter] public string? LowerLabel { get; set; }

    /// <summary>Accessible name of the upper handle. Without a value, the localized text (<see cref="Ph4TextKeys.RangeSliderUpper"/>).</summary>
    [Parameter] public string? UpperLabel { get; set; }

    /// <summary>
    /// Message if the value is not a number (<c>{0}</c> = field name). Without a value, the localized text
    /// (<see cref="Ph4TextKeys.ValidationNumber"/>).
    /// </summary>
    [Parameter] public string? ParsingErrorMessage { get; set; }

    /// <summary>Whether it is the double slider (<see cref="Lower"/>/<see cref="Upper"/> or their bindings were given).</summary>
    protected bool IsDual => _dual;

    /// <inheritdoc />
    protected override string? ControlId => FormField?.InputId ?? $"{Id ?? _generatedId}-lower";

    private string LowerId => ControlId!;

    private string UpperId => $"{Id ?? FormField?.InputId ?? _generatedId}-upper";

    private string MarksId => $"{Id ?? _generatedId}-marks";

    private TValue? LowerValue => _dual ? Lower : Value;

    private Expression<Func<TValue>> LowerFieldExpression =>
        _dual ? LowerExpression ?? _ownLowerExpression : ValueExpression ?? _ownValueExpression;

    private Expression<Func<TValue>> UpperFieldExpression => UpperExpression ?? _ownUpperExpression;

    private decimal ShownLower => _liveLower ?? NumericValue<TValue>.ToDecimal(LowerValue) ?? Min;

    private decimal ShownUpper => _liveUpper ?? NumericValue<TValue>.ToDecimal(Upper) ?? Max;

    private string LowerLabelOrDefault => LowerLabel ?? GetText(Ph4TextKeys.RangeSliderLower);

    private string UpperLabelOrDefault => UpperLabel ?? GetText(Ph4TextKeys.RangeSliderUpper);

    private string ParsingErrorTemplate => ParsingErrorMessage ?? GetText(Ph4TextKeys.ValidationNumber);

    private List<decimal> MarkValues
    {
        get
        {
            var marcas = new List<decimal>();
            if (MarkStep is { } paso && paso > 0 && Max > Min)
            {
                for (var v = Min; v <= Max && marcas.Count < 1000; v += paso)
                {
                    marcas.Add(v);
                }
            }

            return marcas;
        }
    }

    /// <inheritdoc />
    public override Task SetParametersAsync(ParameterView parameters)
    {
        // Double if either Lower/Upper or their bindings is given (TValue may not be nullable: looking at the value is not enough).
        foreach (var parametro in parameters)
        {
            if (parametro.Name is nameof(Lower) or nameof(Upper) or nameof(LowerChanged) or nameof(UpperChanged)
                or nameof(LowerExpression) or nameof(UpperExpression))
            {
                _dual = true;
                break;
            }
        }

        return base.SetParametersAsync(parameters);
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        NumericValue<TValue>.EnsureSupported(nameof(RangeSlider<TValue>));
        base.OnInitialized();
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        if (_dual && LowerExpression is not null)
        {
            FormField?.SetField(Microsoft.AspNetCore.Components.Forms.FieldIdentifier.Create(LowerExpression));
        }
    }

    /// <summary>Text of a value: <see cref="Format"/> or the number with the component's culture.</summary>
    protected string FormatValue(decimal value) => Format?.Invoke(value) ?? value.ToString("0.##", Culture);

    private static string Invariant(decimal value) => value.ToString(CultureInfo.InvariantCulture);

    private RenderFragment RenderLower(string cssClass) => RenderInput(cssClass, upper: false);

    private RenderFragment RenderUpper(string cssClass) => RenderInput(cssClass, upper: true);

    // The handles are internal components (RangeSliderInput): Razor does not see them, they are added with the RenderTreeBuilder.
    private RenderFragment RenderInput(string cssClass, bool upper) => builder =>
    {
        builder.OpenComponent<RangeSliderInput<TValue>>(0);
        builder.AddComponentParameter(1, nameof(RangeSliderInput<TValue>.Id), upper ? UpperId : LowerId);
        builder.AddComponentParameter(2, nameof(RangeSliderInput<TValue>.BaseClass), cssClass);
        builder.AddComponentParameter(3, nameof(RangeSliderInput<TValue>.Value), upper ? Upper : LowerValue);
        builder.AddComponentParameter(4, nameof(RangeSliderInput<TValue>.ValueChanged),
            EventCallback.Factory.Create<TValue>(this, upper ? OnUpperChangedAsync : OnLowerChangedAsync));
        builder.AddComponentParameter(5, nameof(RangeSliderInput<TValue>.ValueExpression), upper ? UpperFieldExpression : LowerFieldExpression);
        builder.AddComponentParameter(6, nameof(RangeSliderInput<TValue>.Min), Min);
        builder.AddComponentParameter(7, nameof(RangeSliderInput<TValue>.Max), Max);
        builder.AddComponentParameter(8, nameof(RangeSliderInput<TValue>.Step), Step);
        builder.AddComponentParameter(9, nameof(RangeSliderInput<TValue>.LowerBound), upper ? NumericValue<TValue>.ToDecimal(Lower) : null);
        builder.AddComponentParameter(10, nameof(RangeSliderInput<TValue>.UpperBound), !upper && _dual ? NumericValue<TValue>.ToDecimal(Upper) : null);
        builder.AddComponentParameter(11, nameof(RangeSliderInput<TValue>.Immediate), Immediate);
        builder.AddComponentParameter(12, nameof(RangeSliderInput<TValue>.Disabled), IsDisabled);
        builder.AddComponentParameter(13, nameof(RangeSliderInput<TValue>.List), IsStaticRendering && MarkValues.Count > 0 ? MarksId : null);
        builder.AddComponentParameter(14, nameof(RangeSliderInput<TValue>.AriaLabel),
            upper ? UpperLabelOrDefault : _dual ? LowerLabelOrDefault : LowerLabel);
        builder.AddComponentParameter(15, nameof(RangeSliderInput<TValue>.ValueText), FormatValue(upper ? ShownUpper : ShownLower));
        builder.AddComponentParameter(16, nameof(RangeSliderInput<TValue>.DescribedBy), DescribedBy);
        builder.AddComponentParameter(17, nameof(RangeSliderInput<TValue>.ParsingErrorMessage), ParsingErrorTemplate);
        builder.AddComponentParameter(18, nameof(RangeSliderInput<TValue>.OnLiveInput),
            EventCallback.Factory.Create<decimal?>(this, upper ? OnUpperLive : OnLowerLive));
        builder.CloseComponent();
    };

    private void OnLowerLive(decimal? value) => _liveLower = value;

    private void OnUpperLive(decimal? value) => _liveUpper = value;

    private Task OnLowerChangedAsync(TValue value)
    {
        _liveLower = null;
        if (_dual)
        {
            Lower = value;
            return LowerChanged.InvokeAsync(value);
        }

        Value = value;
        return ValueChanged.InvokeAsync(value);
    }

    private Task OnUpperChangedAsync(TValue value)
    {
        _liveUpper = null;
        Upper = value;
        return UpperChanged.InvokeAsync(value);
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed)
        {
            return;
        }

        try
        {
            if (firstRender)
            {
                _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
                if (_disposed)
                {
                    return;
                }

                _handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _track);
                _positioned = (NumericValue<TValue>.ToDecimal(LowerValue), NumericValue<TValue>.ToDecimal(Upper));
            }
            else if (_handle is not null)
            {
                // Values changed from outside (not while dragging, which the module already moves): reposition the span.
                var actuales = (NumericValue<TValue>.ToDecimal(LowerValue), NumericValue<TValue>.ToDecimal(Upper));
                if (actuales != _positioned)
                {
                    _positioned = actuales;
                    await _handle.InvokeVoidAsync(UpdateFunction);
                }
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // Without the module the handles keep working; the span and the tooltips are not positioned.
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Dispose();
        try
        {
            if (_handle is not null)
            {
                await _handle.InvokeVoidAsync(DisposeFunction);
                await _handle.DisposeAsync();
            }

            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit has already closed: the browser has released the objects.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // The browser side is already gone: nothing to release.
        }

        GC.SuppressFinalize(this);
    }
}
