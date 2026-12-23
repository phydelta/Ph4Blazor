using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Base of <see cref="Select{TItem, TValue}"/> and <see cref="MultiSelect{TItem, TValue}"/>: the theme's searchable list
/// (what other templates do with Choices.js) built in Blazor, without third-party JavaScript. It renders the control's
/// box (<c>form-select</c>) with the value or the labels and a search field with ARIA's <i>combobox</i> pattern, and
/// below it the list of options (<c>role="listbox"</c>) with groups, local or remote search, label creation, and
/// virtualization.
/// </summary>
/// <typeparam name="TItem">Type of the list's items.</typeparam>
/// <typeparam name="TValue">Type of each item's value (<see cref="ItemValue"/>).</typeparam>
/// <typeparam name="TBound">Bound value type: <typeparamref name="TValue"/> or a list of them.</typeparam>
/// <remarks>
/// <para><b>Options.</b> <see cref="Items"/> with <see cref="ItemValue"/> (without it, the item itself is the value),
/// <see cref="ItemText"/> (without it, <c>ToString()</c>), <see cref="ItemTemplate"/> for the content of each option,
/// <see cref="ItemGroup"/> to group them, and <see cref="ItemDisabled"/> for those that cannot be chosen.</para>
/// <para><b>Search.</b> By default it filters <see cref="Items"/> by the text (ignoring case and accents, with the
/// component's culture) or with <see cref="Filter"/>. With <see cref="Search"/> the search is remote: it waits
/// <see cref="Debounce"/> after the last key, calls it with a <see cref="CancellationToken"/> that is canceled if the
/// user keeps typing, and discards late results. With <see cref="AllowCreate"/> and <see cref="CreateItem"/>, the typed
/// text can be added as a new item (labels).</para>
/// <para><b>Keyboard</b> (ARIA <i>combobox</i> pattern with a listbox): Down and Up arrows open the list and move through
/// the options (the active one is announced with <c>aria-activedescendant</c>), PageUp and PageDown jump ten at a time,
/// Enter chooses the active one (or creates the typed text), Escape closes the list and, when closed, clears the search;
/// Tab leaves and closes. In <see cref="MultiSelect{TItem, TValue}"/>, Backspace with an empty search removes the last
/// label. Without <see cref="Searchable"/>, the field is read-only and Home, End, and Space also respond.</para>
/// <para><b>Render modes.</b> In <b>Static SSR</b> it degrades to a native <c>&lt;select&gt;</c> (with <c>multiple</c> in
/// the multiple one, an <c>&lt;optgroup&gt;</c> per group, and the field's <c>name</c>) that is submitted with the form;
/// without remote search or label creation (only the options of <see cref="Items"/> are there). In <b>prerendering</b>
/// the interactive control is rendered with hidden fields (<c>name</c>) per value, so a submission before interactivity
/// also arrives. The JavaScript is a module of its own (so that Enter does not submit the form, the arrows do not move
/// the cursor or the page, and the list scrolls to the active option), which loads on the first interactive render,
/// along with the popup support module that closes it on a click outside, only while the list is open.</para>
/// <para><see cref="Class"/> and <see cref="Style"/> go to the control's box (to the <c>&lt;select&gt;</c> in Static SSR)
/// and are added to the theme's classes and the validation ones; the rest of the attributes (<c>id</c>,
/// <c>aria-label</c>, <c>disabled</c>, <c>autofocus</c>...) go to the search field (or to the <c>&lt;select&gt;</c>).
/// With <see cref="Virtualize"/>, the spacers of
/// <see cref="Microsoft.AspNetCore.Components.Web.Virtualization.Virtualize{TItem}"/> carry a <c>style</c> attribute
/// (see <c>docs/csp.md</c>).</para>
/// </remarks>
public abstract partial class SelectBase<TItem, TValue, TBound> : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/Forms/Select/SelectBase.razor.js";
    internal const string AttachFunction = "attach";
    internal const string ScrollFunction = "scrollToOption";
    private const int PageSize = 10;

    private readonly string _baseId = $"p4b-select-{Guid.NewGuid():N}"[..19];
    private readonly List<TItem> _options = [];
    private readonly List<SelectRow> _rows = [];
    private readonly List<TItem> _created = [];
    private readonly List<TItem> _chosen = [];
    private IReadOnlyList<TItem> _remote = [];
    private IReadOnlyDictionary<string, object>? _inputAttributes;

    private ElementReference _control;
    private ElementReference _menu;
    private ElementReference _input;
    private ElementReference _list;
    private string? _query;
    private int _active = -1;
    private bool _open;
    private bool _searching;
    private bool _scrollPending;
    private CancellationTokenSource? _search;

    private Task<IJSObjectReference?>? _module;
    private volatile IJSObjectReference? _keyboard;
    private OverlayJsModule? _overlay;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _dismiss;
    private bool _attached;
    private bool _syncing;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    /// <summary>Items of the list. With <see cref="Search"/>, the ones shown before searching (and the chosen ones, to render their text).</summary>
    [Parameter] public IEnumerable<TItem>? Items { get; set; }

    /// <summary>Value of each item. Without it, the item itself (when <typeparamref name="TItem"/> is <typeparamref name="TValue"/>).</summary>
    [Parameter] public Func<TItem, TValue>? ItemValue { get; set; }

    /// <summary>Text of each item (option, label, local search). Without it, <c>ToString()</c>.</summary>
    [Parameter] public Func<TItem, string?>? ItemText { get; set; }

    /// <summary>Content of each option in the list. Without it, the text (<see cref="ItemText"/>).</summary>
    [Parameter] public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>Content of the chosen value in the box (or of each label in the multiple). Without it, the text.</summary>
    [Parameter] public RenderFragment<TItem>? SelectedItemTemplate { get; set; }

    /// <summary>Group of each item (group title, or <see langword="null"/> for none). Groups appear in the order they occur.</summary>
    [Parameter] public Func<TItem, string?>? ItemGroup { get; set; }

    /// <summary>Whether an item cannot be chosen (it is rendered disabled).</summary>
    [Parameter] public Func<TItem, bool>? ItemDisabled { get; set; }

    /// <summary>Whether it is possible to type to search (default: yes). Without search the field is read-only.</summary>
    [Parameter] public bool Searchable { get; set; } = true;

    /// <summary>Filter for the local search: receives the item and the text. Without it, the text contains what was typed (ignoring case and accents).</summary>
    [Parameter] public Func<TItem, string, bool>? Filter { get; set; }

    /// <summary>
    /// Remote search: receives the text (with at least <see cref="MinSearchLength"/> characters) and a
    /// <see cref="CancellationToken"/> that is canceled if the user keeps typing, and returns the items.
    /// </summary>
    [Parameter] public Func<string, CancellationToken, Task<IEnumerable<TItem>>>? Search { get; set; }

    /// <summary>Wait after the last key before calling <see cref="Search"/> (default 300 ms; <see cref="TimeSpan.Zero"/>: no wait).</summary>
    [Parameter] public TimeSpan Debounce { get; set; } = TimeSpan.FromMilliseconds(300);

    /// <summary>Minimum characters to call <see cref="Search"/> (default 1).</summary>
    [Parameter] public int MinSearchLength { get; set; } = 1;

    /// <summary>Whether the typed text can be added as a new item with Enter (requires <see cref="CreateItem"/>).</summary>
    [Parameter] public bool AllowCreate { get; set; }

    /// <summary>Creates the item from a typed text (with <see cref="AllowCreate"/>), or returns <see langword="null"/> to reject it.</summary>
    [Parameter] public Func<string, TItem?>? CreateItem { get; set; }

    /// <summary>Raised when an item is created (before it is chosen), so that the application saves it or adds it to <see cref="Items"/>.</summary>
    [Parameter] public EventCallback<TItem> OnItemCreated { get; set; }

    /// <summary>Text of the field with no value chosen (in Static SSR, the empty first option of the <see cref="Select{TItem, TValue}"/>).</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>No-results text. Without a value, the localized text (<see cref="Ph4TextKeys.SelectNoResults"/>).</summary>
    [Parameter] public string? NoResultsText { get; set; }

    /// <summary>Text when there are no options left to choose. Without a value, the localized text (<see cref="Ph4TextKeys.SelectNoChoices"/>).</summary>
    [Parameter] public string? NoChoicesText { get; set; }

    /// <summary>Text while searching. Without a value, the localized text (<see cref="Ph4TextKeys.SelectSearching"/>).</summary>
    [Parameter] public string? SearchingText { get; set; }

    /// <summary>
    /// Renders the options with <see cref="Microsoft.AspNetCore.Components.Web.Virtualization.Virtualize{TItem}"/> (only the
    /// visible ones), for long lists. The options must measure <see cref="ItemSize"/> px high.
    /// </summary>
    [Parameter] public bool Virtualize { get; set; }

    /// <summary>Height of each row in px with <see cref="Virtualize"/> (default 28, that of a one-line theme option).</summary>
    [Parameter] public float ItemSize { get; set; } = 28;

    /// <summary>Classes of the control's box (on the <c>&lt;select&gt;</c> in Static SSR), added to the theme's.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>Inline style of the control's box (on the <c>&lt;select&gt;</c> in Static SSR).</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Whether the options list is open now.</summary>
    public bool IsOpen => _open;

    /// <summary>Whether it is multiple selection.</summary>
    protected abstract bool Multiple { get; }

    /// <summary>Whether the options already chosen are removed from the list (as in Choices.js with multiple selection).</summary>
    protected virtual bool HideSelectedOptions => false;

    /// <summary>Maximum number of values, or <see langword="null"/> for no limit.</summary>
    protected virtual int? MaxSelected => null;

    /// <summary>Chosen values of the bound value.</summary>
    protected abstract IReadOnlyList<TValue> FromBound(TBound? value);

    /// <summary>Bound value with the chosen values.</summary>
    protected abstract TBound? ToBound(IReadOnlyList<TValue> values);

    /// <summary>Content of the box before the search field (the labels in the multiple).</summary>
    protected virtual RenderFragment? RenderBeforeSearch() => null;

    /// <summary>Content of the box after the search field (the clear button in the single).</summary>
    protected virtual RenderFragment? RenderAfterSearch() => null;

    /// <summary>Value of the search field with the list closed (the value's text in the single).</summary>
    protected virtual string? IdleSearchText => null;

    /// <summary>Values chosen now.</summary>
    protected IReadOnlyList<TValue> SelectedValues => FromBound(CurrentValue);

    /// <summary>Whether there are already as many values as <see cref="MaxSelected"/>.</summary>
    protected bool IsMaxReached => Multiple && MaxSelected is { } max && SelectedValues.Count >= max;

    private string ListId => $"{_baseId}-list";

    private string StatusId => $"{_baseId}-status";

    private string ComboboxId => InputId ?? $"{_baseId}-input";

    private string OptionId(int index) => $"{_baseId}-option-{index}";

    private bool IsRemote => Search is not null && (_query?.Length ?? 0) >= Math.Max(1, MinSearchLength);

    private int CreateOffset => CanCreate ? 1 : 0;

    private int OptionCount => CreateOffset + _options.Count;

    private bool CanCreate => AllowCreate && CreateItem is not null && !IsMaxReached
        && _query?.Trim() is { Length: > 0 } texto
        && !AllItems.Any(i => string.Equals(TextOf(i), texto, StringComparison.CurrentCultureIgnoreCase));

    private IEnumerable<TItem> AllItems
    {
        get
        {
            var items = Items ?? [];
            return _created.Count == 0
                ? items
                : items.Concat(_created.Where(c => !items.Any(i => AreEqual(ValueOf(i), ValueOf(c)))));
        }
    }

    private string? ListLabel => AdditionalAttributes is not null && AdditionalAttributes.TryGetValue("aria-label", out var etiqueta)
        ? Convert.ToString(etiqueta, CultureInfo.InvariantCulture)
        : FormField?.Label;

    /// <summary>Value of an item (<see cref="ItemValue"/> or the item itself).</summary>
    protected TValue ValueOf(TItem item) => ItemValue is not null
        ? ItemValue(item)
        : item is TValue valor
            ? valor
            : throw new InvalidOperationException(
                $"{GetType().Name} requires ItemValue: {typeof(TItem).Name} is not {typeof(TValue).Name}.");

    /// <summary>Text of an item (<see cref="ItemText"/> or <c>ToString()</c>).</summary>
    protected string TextOf(TItem item) => ItemText?.Invoke(item) ?? item?.ToString() ?? string.Empty;

    /// <summary>Whether two values are equal (<see cref="EqualityComparer{T}.Default"/>).</summary>
    protected static bool AreEqual(TValue? a, TValue? b) => EqualityComparer<TValue>.Default.Equals(a, b);

    /// <summary>Whether a value is chosen.</summary>
    protected bool IsSelected(TValue value)
    {
        foreach (var elegido in SelectedValues)
        {
            if (AreEqual(elegido, value))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// The item of a value: from <see cref="Items"/>, from the created ones, from the chosen ones with the control, or from
    /// the latest remote results; or <see langword="false"/> if it is not known.
    /// </summary>
    protected bool TryFindItem(TValue value, [MaybeNullWhen(false)] out TItem item)
    {
        foreach (var fuente in new[] { Items ?? [], _created, _chosen, _remote })
        {
            foreach (var candidato in fuente)
            {
                if (AreEqual(ValueOf(candidato), value))
                {
                    item = candidato;
                    return true;
                }
            }
        }

        item = default;
        return false;
    }

    /// <summary>
    /// Chosen values shown: those with a known item and the others except the default value of
    /// <typeparamref name="TValue"/> (an <see cref="int"/> at 0 without an item with that value is "no value").
    /// </summary>
    protected IEnumerable<(TValue Value, TItem? Item, bool Known)> DisplayedValues()
    {
        foreach (var valor in SelectedValues)
        {
            if (TryFindItem(valor, out var item))
            {
                yield return (valor, item, true);
            }
            else if (!AreEqual(valor, default))
            {
                yield return (valor, default, false);
            }
        }
    }

    /// <summary>Text of a chosen value: that of its item or the value itself.</summary>
    protected string DisplayText((TValue Value, TItem? Item, bool Known) entry) =>
        entry.Known ? TextOf(entry.Item!) : FormatValue(entry.Value);

    /// <summary>Content of a chosen value (<see cref="SelectedItemTemplate"/> or the text).</summary>
    protected RenderFragment RenderSelected((TValue Value, TItem? Item, bool Known) entry) => entry.Known && SelectedItemTemplate is not null
        ? SelectedItemTemplate(entry.Item!)
        : builder => builder.AddContent(0, DisplayText(entry));

    /// <summary>Text of a value for the <c>value</c> attribute (<see cref="IFormattable"/> with the invariant culture, as the form binding expects).</summary>
    protected static string FormatValue(TValue? value) => value switch
    {
        null => string.Empty,
        IFormattable formateable => formateable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };

    /// <summary>Finds the value whose text (<see cref="FormatValue"/>) is <paramref name="text"/> among the known items.</summary>
    protected bool TryParseOption(string? text, [MaybeNullWhen(false)] out TValue value)
    {
        foreach (var item in AllItems.Concat(_chosen).Concat(_remote))
        {
            var candidato = ValueOf(item);
            if (string.Equals(FormatValue(candidato), text, StringComparison.Ordinal))
            {
                value = candidato;
                return true;
            }
        }

        value = default;
        return false;
    }

    /// <summary>Invalid value message (<see cref="Ph4TextKeys.ValidationSelect"/>).</summary>
    protected string InvalidValueMessage() =>
        FormatText(Ph4TextKeys.ValidationSelect, DisplayName ?? FieldIdentifier.FieldName);

    /// <summary>Changes the chosen values (notifies <c>ValueChanged</c> and the <see cref="EditContext"/>).</summary>
    protected void SetSelection(IReadOnlyList<TValue> values) => CurrentValue = ToBound(values);

    /// <summary>Removes a chosen value.</summary>
    protected async Task RemoveAsync(TValue value)
    {
        if (IsDisabled)
        {
            return;
        }

        SetSelection(SelectedValues.Where(v => !AreEqual(v, value)).ToList());
        if (_open)
        {
            RefreshOptions();
        }
        await Task.CompletedTask;
    }

    /// <summary>Removes all values.</summary>
    protected Task ClearAsync()
    {
        if (!IsDisabled)
        {
            SetSelection([]);
            _query = null;
            if (_open)
            {
                RefreshOptions();
            }
        }
        return Task.CompletedTask;
    }

    /// <summary>Localized text.</summary>
    protected string Text(string key) => GetText(key);

    /// <summary>Localized text with formatting.</summary>
    protected string Text(string key, params object?[] args) => FormatText(key, args);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        _inputAttributes = AdditionalAttributes?
            .Where(a => !string.Equals(a.Key, "name", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(a => a.Key, a => a.Value, StringComparer.OrdinalIgnoreCase);
        if (_open)
        {
            RefreshOptions();
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive)
        {
            return;
        }

        if (firstRender)
        {
            await EnsureKeyboardAsync();
        }

        await SyncDismissAsync();
        if (_scrollPending && _open && _active >= 0 && _module is not null)
        {
            _scrollPending = false;
            var module = await _module;
            if (module is not null && !_disposed)
            {
                try
                {
                    await module.InvokeVoidAsync(ScrollFunction, _list, OptionId(_active), RowIndex(_active), Virtualize ? ItemSize : 0);
                }
                catch (JSDisconnectedException)
                {
                    // The circuit is closed: there is no page left to talk to.
                }
                catch (JSException)
                {
                    // The browser rejected the call: the component keeps its state.
                }
                catch (OperationCanceledException)
                {
                    // The call was canceled (closing circuit or timeout): nothing else to do.
                }
            }
        }
    }

    // -----------------------------------------------------------------------------------------------------
    // Options
    // -----------------------------------------------------------------------------------------------------

    private void RefreshOptions()
    {
        var query = _query?.Trim() ?? string.Empty;
        IEnumerable<TItem> fuente;
        if (IsRemote)
        {
            fuente = _remote;
        }
        else
        {
            fuente = AllItems;
            if (query.Length > 0 && Searchable)
            {
                fuente = fuente.Where(i => Matches(i, query));
            }
        }

        if (HideSelectedOptions)
        {
            fuente = fuente.Where(i => !IsSelected(ValueOf(i)));
        }

        _options.Clear();
        _rows.Clear();
        if (ItemGroup is null)
        {
            _options.AddRange(fuente);
        }
        else
        {
            // Groups in the order they appear; within each one, the order of the items.
            var grupos = new List<(string? Titulo, List<TItem> Items)>();
            foreach (var item in fuente)
            {
                var titulo = ItemGroup(item);
                var grupo = grupos.FindIndex(g => string.Equals(g.Titulo, titulo, StringComparison.Ordinal));
                if (grupo < 0)
                {
                    grupos.Add((titulo, [item]));
                }
                else
                {
                    grupos[grupo].Items.Add(item);
                }
            }

            foreach (var (titulo, items) in grupos)
            {
                if (titulo is not null)
                {
                    _rows.Add(new SelectRow(-1, titulo));
                }
                foreach (var item in items)
                {
                    _rows.Add(new SelectRow(_options.Count, titulo));
                    _options.Add(item);
                }
            }
        }

        if (ItemGroup is null)
        {
            for (var i = 0; i < _options.Count; i++)
            {
                _rows.Add(new SelectRow(i, null));
            }
        }

        if (_active >= OptionCount)
        {
            _active = OptionCount - 1;
        }
    }

    private bool Matches(TItem item, string query) => Filter?.Invoke(item, query)
        ?? Culture.CompareInfo.IndexOf(TextOf(item), query, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private bool IsOptionDisabled(TItem item) => ItemDisabled?.Invoke(item) ?? false;

    // Index (of the options, with the create option in front) of the first option that can be chosen from start in the direction of step.
    private int NextEnabled(int start, int step)
    {
        for (var i = start; i >= 0 && i < OptionCount; i += step)
        {
            if (i < CreateOffset || !IsOptionDisabled(_options[i - CreateOffset]))
            {
                return i;
            }
        }
        return -1;
    }

    private int FirstActive()
    {
        if (!Multiple && SelectedValues is [var valor])
        {
            var elegido = _options.FindIndex(i => AreEqual(ValueOf(i), valor));
            if (elegido >= 0)
            {
                return elegido + CreateOffset;
            }
        }

        // With typed text, the first match goes before the create option.
        var primera = NextEnabled(CreateOffset, 1);
        return primera >= 0 ? primera : NextEnabled(0, 1);
    }

    // Row of option index in the painted list (to scroll to it with Virtualize).
    private int RowIndex(int index)
    {
        if (index < CreateOffset)
        {
            return 0;
        }

        var opcion = index - CreateOffset;
        var fila = _rows.FindIndex(r => r.Option == opcion);
        return CreateOffset + Math.Max(fila, 0);
    }

    // -----------------------------------------------------------------------------------------------------
    // Open, close and choose
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Opens the list (and activates the chosen option or the first one).</summary>
    public Task OpenAsync() => OpenCoreAsync(null);

    /// <summary>Closes the list and discards the search.</summary>
    public Task CloseAsync()
    {
        Close();
        return Task.CompletedTask;
    }

    private Task OpenCoreAsync(int? active)
    {
        if (IsDisabled || _disposed)
        {
            return Task.CompletedTask;
        }

        _open = true;
        RefreshOptions();
        _active = active ?? FirstActive();
        _scrollPending = true;
        return Task.CompletedTask;
    }

    private void Close()
    {
        CancelSearch();
        _open = false;
        _active = -1;
        _query = null;
        _remote = [];
        _searching = false;
    }

    private async Task ChooseAsync(int index)
    {
        if (index < 0 || index >= OptionCount)
        {
            return;
        }

        if (index < CreateOffset)
        {
            await CreateAsync();
            return;
        }

        var item = _options[index - CreateOffset];
        if (!IsOptionDisabled(item))
        {
            await ChooseItemAsync(item);
        }
    }

    private async Task ChooseItemAsync(TItem item)
    {
        var valor = ValueOf(item);
        if (!_chosen.Contains(item))
        {
            _chosen.Add(item);
        }

        if (!Multiple)
        {
            SetSelection([valor]);
            Close();
            return;
        }

        var valores = SelectedValues.ToList();
        var posicion = valores.FindIndex(v => AreEqual(v, valor));
        if (posicion >= 0)
        {
            if (HideSelectedOptions)
            {
                return;
            }
            valores.RemoveAt(posicion);
        }
        else
        {
            if (IsMaxReached)
            {
                return;
            }
            valores.Add(valor);
        }

        SetSelection(valores);
        CancelSearch();
        _query = null;
        _searching = false;
        if (IsMaxReached)
        {
            Close();
            return;
        }

        RefreshOptions();
        _active = Math.Min(Math.Max(_active, 0), OptionCount - 1);
        if (_active >= 0 && NextEnabled(_active, 1) is var siguiente and >= 0)
        {
            _active = siguiente;
        }
        await Task.CompletedTask;
    }

    private async Task CreateAsync()
    {
        var texto = _query?.Trim();
        if (string.IsNullOrEmpty(texto) || CreateItem is null || !CanCreate)
        {
            return;
        }

        var item = CreateItem(texto);
        if (item is null)
        {
            return;
        }

        _created.Add(item);
        await OnItemCreated.InvokeAsync(item);
        await ChooseItemAsync(item);
    }

    // -----------------------------------------------------------------------------------------------------
    // Field events
    // -----------------------------------------------------------------------------------------------------

    private async Task OnControlClickAsync()
    {
        if (IsDisabled)
        {
            return;
        }

        if (!_open)
        {
            await OpenCoreAsync(null);
        }
        else if (!Searchable)
        {
            Close();
        }

        try
        {
            await _input.FocusAsync();
        }
        catch (JSException)
        {
            // The element is no longer on the page.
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

    private async Task OnInputAsync(ChangeEventArgs args)
    {
        if (IsDisabled || !Searchable)
        {
            return;
        }

        // The value text is not rewritten on open (with Interactive Server, what is typed while the render arrives would
        // be lost): the JS module selects it entirely on the first key, so what is typed replaces it.
        _query = args.Value?.ToString() ?? string.Empty;
        _open = true;
        _scrollPending = true;
        if (IsRemote)
        {
            await StartSearchAsync(_query.Trim());
            return;
        }

        CancelSearch();
        _searching = false;
        _remote = [];
        RefreshOptions();
        _active = string.IsNullOrWhiteSpace(_query) ? FirstActive() : (NextEnabled(CreateOffset, 1) is var primera and >= 0 ? primera : NextEnabled(0, 1));
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs args)
    {
        if (IsDisabled)
        {
            return;
        }

        switch (args.Key)
        {
            case "ArrowDown":
                if (!_open)
                {
                    await OpenCoreAsync(null);
                }
                else
                {
                    Move(1);
                }
                break;
            case "ArrowUp":
                if (!_open)
                {
                    await OpenCoreAsync(null);
                    if (SelectedValues.Count == 0 || Multiple)
                    {
                        _active = NextEnabled(OptionCount - 1, -1);
                    }
                }
                else
                {
                    Move(-1);
                }
                break;
            case "PageDown":
                if (_open)
                {
                    MoveTo(Math.Min(OptionCount - 1, Math.Max(_active, 0) + PageSize), -1);
                }
                break;
            case "PageUp":
                if (_open)
                {
                    MoveTo(Math.Max(0, _active - PageSize), 1);
                }
                break;
            case "Home":
                if (_open && !Searchable)
                {
                    MoveTo(0, 1);
                }
                break;
            case "End":
                if (_open && !Searchable)
                {
                    MoveTo(OptionCount - 1, -1);
                }
                break;
            case "Enter":
                if (_open && _active >= 0)
                {
                    await ChooseAsync(_active);
                }
                else if (CanCreate)
                {
                    await CreateAsync();
                }
                break;
            case " ":
                if (!Searchable)
                {
                    if (!_open)
                    {
                        await OpenCoreAsync(null);
                    }
                    else if (_active >= 0)
                    {
                        await ChooseAsync(_active);
                    }
                }
                break;
            case "Escape":
                if (_open)
                {
                    Close();
                }
                else if (!string.IsNullOrEmpty(_query))
                {
                    _query = null;
                }
                break;
            case "Tab":
                if (_open)
                {
                    Close();
                }
                break;
            case "Backspace":
                if (Multiple && string.IsNullOrEmpty(_query) && SelectedValues is { Count: > 0 } valores)
                {
                    await RemoveAsync(valores[^1]);
                }
                break;
        }
    }

    private void Move(int step)
    {
        if (OptionCount == 0)
        {
            _active = -1;
            return;
        }

        var inicio = _active < 0 ? (step > 0 ? 0 : OptionCount - 1) : _active + step;
        // Moving past the end goes back to the start (and vice versa), as in SearchBox.
        if (inicio >= OptionCount)
        {
            inicio = 0;
        }
        else if (inicio < 0)
        {
            inicio = OptionCount - 1;
        }

        var siguiente = NextEnabled(inicio, step);
        if (siguiente < 0)
        {
            siguiente = NextEnabled(step > 0 ? 0 : OptionCount - 1, step);
        }
        _active = siguiente;
        _scrollPending = true;
    }

    private void MoveTo(int index, int fallbackStep)
    {
        if (OptionCount == 0)
        {
            return;
        }

        var destino = NextEnabled(index, fallbackStep);
        if (destino < 0)
        {
            destino = NextEnabled(index, -fallbackStep);
        }
        _active = destino;
        _scrollPending = true;
    }

    private void OnOptionHover(int index)
    {
        _active = index;
    }

    // -----------------------------------------------------------------------------------------------------
    // Remote search
    // -----------------------------------------------------------------------------------------------------

    private async Task StartSearchAsync(string query)
    {
        CancelSearch();
        if (Search is null)
        {
            return;
        }

        using var cts = new CancellationTokenSource();
        _search = cts;
        _searching = true;
        RefreshOptions();
        _active = CanCreate ? 0 : -1;
        try
        {
            if (Debounce > TimeSpan.Zero)
            {
                StateHasChanged();
                await Task.Delay(Debounce, TimeProvider, cts.Token);
            }

            var resultados = (await Search(query, cts.Token)).ToList();
            if (cts.IsCancellationRequested || _disposed)
            {
                return;
            }

            _remote = resultados;
            _searching = false;
            RefreshOptions();
            _active = NextEnabled(CreateOffset, 1) is var primera and >= 0 ? primera : NextEnabled(0, 1);
            _scrollPending = true;
            StateHasChanged();
        }
        catch (OperationCanceledException)
        {
            // Another key arrived or the list was closed: the results of this search are no longer valid.
        }
        finally
        {
            if (ReferenceEquals(_search, cts))
            {
                _search = null;
            }
        }
    }

    private void CancelSearch()
    {
        var actual = _search;
        _search = null;
        actual?.Cancel();
    }

    // -----------------------------------------------------------------------------------------------------
    // JavaScript: keyboard (Enter and arrows without their default effect) and closing on a click outside
    // -----------------------------------------------------------------------------------------------------

    private async Task EnsureKeyboardAsync()
    {
        if (_disposed || !RendererInfo.IsInteractive || _keyboard is not null)
        {
            return;
        }

        var module = await (_module ??= ImportModuleAsync());
        if (module is null || _disposed || _keyboard is not null)
        {
            return;
        }

        try
        {
            _keyboard = await module.InvokeAsync<IJSObjectReference>(AttachFunction, _input);
            if (_disposed)
            {
                await DisposeReferenceAsync(_keyboard);
                _keyboard = null;
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (JSException)
        {
            // The browser rejected the call: the component keeps its state.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
    }

    private async Task<IJSObjectReference?> ImportModuleAsync()
    {
        try
        {
            return await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (JSException)
        {
            // The module could not be loaded: the component works without it.
        }
        catch (InvalidOperationException)
        {
            // JavaScript is not available yet (prerendering).
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }

        _module = null;
        return null;
    }

    private Task OnDismissedAsync(OverlayDismissReason reason) => InvokeAsync(() =>
    {
        if (reason is OverlayDismissReason.ClickOutside or OverlayDismissReason.FocusOutside && _open && !_disposed)
        {
            Close();
            StateHasChanged();
        }
    });

    // Closes on a click outside or when focus leaves: only while the list is open (as in SearchBox).
    private async Task SyncDismissAsync()
    {
        if (_syncing)
        {
            return;
        }

        _syncing = true;
        try
        {
            while (!_disposed && _open != _attached)
            {
                if (_open)
                {
                    _attached = true;
                    _overlay ??= new OverlayJsModule(JS);
                    _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks { Dismissed = OnDismissedAsync });
                    var handle = await _overlay.DismissAsync(_control, _menu, _callbacks, escape: false);
                    if (handle is not null && (_disposed || !_attached))
                    {
                        await handle.DisposeAsync();
                    }
                    else
                    {
                        _dismiss = handle;
                    }
                }
                else
                {
                    _attached = false;
                    var handle = _dismiss;
                    _dismiss = null;
                    if (handle is not null)
                    {
                        await handle.DisposeAsync();
                    }
                }
            }
        }
        finally
        {
            _syncing = false;
        }
    }

    private static async Task DisposeReferenceAsync(IJSObjectReference? reference)
    {
        if (reference is null)
        {
            return;
        }

        try
        {
            await reference.InvokeVoidAsync(OverlayJsHandle.DisposeFunction);
            await reference.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (JSException)
        {
            // The browser side is already gone: nothing to release.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            CancelSearch();
        }
        base.Dispose(disposing);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        // The renderer only calls DisposeAsync if the component implements both interfaces: what InputBase does is released too
        // (the EditContext subscription).
        ((IDisposable)this).Dispose();

        var dismiss = _dismiss;
        _dismiss = null;
        if (dismiss is not null)
        {
            await dismiss.DisposeAsync();
        }
        if (_overlay is not null)
        {
            await _overlay.DisposeAsync();
            _overlay = null;
        }
        _callbacks?.Dispose();
        _callbacks = null;

        var keyboard = _keyboard;
        _keyboard = null;
        await DisposeReferenceAsync(keyboard);
        if (_module is not null)
        {
            var module = await _module;
            _module = null;
            if (module is not null)
            {
                try
                {
                    await module.DisposeAsync();
                }
                catch (JSDisconnectedException)
                {
                    // The circuit is closed: there is no page left to talk to.
                }
                catch (OperationCanceledException)
                {
                    // The call was canceled (closing circuit or timeout): nothing else to do.
                }
            }
        }
        GC.SuppressFinalize(this);
    }

    // A row of the list: the title of a group (Option = -1) or an option.
    private readonly record struct SelectRow(int Option, string? Group);
}
