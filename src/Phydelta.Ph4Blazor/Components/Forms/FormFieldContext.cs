using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// What a <see cref="FormField"/> (or a <see cref="FloatingLabel"/>) passes in cascade to the control it contains: the
/// <c>id</c> its label expects, the <c>id</c>s of the help and of the error message for <c>aria-describedby</c>, the
/// size, and whether the label is floating. The control returns its field (<see cref="SetField"/>) so that the
/// <see cref="FormField"/> renders its validation messages without needing <c>For</c>.
/// </summary>
/// <remarks>
/// Used by the theme's controls (<see cref="FormControlBase{TValue}"/>, <see cref="Ph4InputBase{TValue}"/>), and
/// custom controls can use it too: <c>[CascadingParameter] public FormFieldContext? FormField { get; set; }</c>.
/// </remarks>
public sealed class FormFieldContext
{
    private readonly Action _onFieldChanged;
    private readonly Func<bool> _isInvalid;
    private FieldIdentifier? _field;

    internal FormFieldContext(string inputId, Action onFieldChanged, Func<bool> isInvalid)
    {
        InputId = inputId;
        _onFieldChanged = onFieldChanged;
        _isInvalid = isInvalid;
    }

    /// <summary><c>id</c> of the control (the <c>for</c> of the label).</summary>
    public string InputId { get; internal set; }

    /// <summary><c>id</c> of the help text, or <see langword="null"/> if the field has none.</summary>
    public string? HelpId { get; internal set; }

    /// <summary><c>id</c> of the error message (it only exists on the page while the field has errors).</summary>
    public string ErrorId => $"{InputId}-error";

    /// <summary>Label text, if it is text (controls with a floating label use it as <c>placeholder</c>).</summary>
    public string? Label { get; internal set; }

    /// <summary>Size of the field; the controls use it if they have none of their own.</summary>
    public Size Size { get; internal set; }

    /// <summary>Whether the label is floating (<see cref="FloatingLabel"/>): the control needs a <c>placeholder</c>.</summary>
    public bool Floating { get; internal set; }

    /// <summary>Whether the field has an icon at the start: the control leaves room for it.</summary>
    public bool HasIcon { get; internal set; }

    /// <summary>Whether the field has validation errors (those of the registered field or of <c>For</c>).</summary>
    public bool IsInvalid => _isInvalid();

    /// <summary>The control's field (registered with <see cref="SetField"/>), or <see langword="null"/>.</summary>
    public FieldIdentifier? Field => _field;

    /// <summary>
    /// <c>aria-describedby</c> value of the control: the help and, if there are errors, the error message.
    /// <see langword="null"/> if there is none.
    /// </summary>
    public string? DescribedBy => Join(HelpId, IsInvalid ? ErrorId : null);

    /// <summary>
    /// Registers the control's field (the <see cref="FieldIdentifier"/> of its <c>ValueExpression</c>): the
    /// <see cref="FormField"/> renders its validation messages. Calling it with the same field does nothing.
    /// </summary>
    public void SetField(FieldIdentifier field)
    {
        if (_field.HasValue && _field.Value.Equals(field))
        {
            return;
        }

        _field = field;
        _onFieldChanged();
    }

    /// <summary>Joins <c>aria-describedby</c> values (or other lists of <c>id</c>s) without empty or repeated entries.</summary>
    internal static string? Join(params string?[] ids)
    {
        var lista = new List<string>();
        foreach (var valor in ids)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                continue;
            }

            foreach (var id in valor.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (!lista.Contains(id, StringComparer.Ordinal))
                {
                    lista.Add(id);
                }
            }
        }

        return lista.Count == 0 ? null : string.Join(' ', lista);
    }
}
