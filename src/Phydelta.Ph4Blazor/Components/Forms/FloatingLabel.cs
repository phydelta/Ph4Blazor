namespace Phydelta.Ph4Blazor;

/// <summary>
/// Field with a floating label (<c>form-floating</c>): the label is rendered inside the control and rises when typing.
/// It is a <see cref="FormField"/> with the same parameters (help, validation messages,
/// <see cref="FormField.Icon"/>...).
/// </summary>
/// <example>
/// <code>
/// &lt;FloatingLabel Label="Email"&gt;
///   &lt;FormInput Type="email" @bind-Value="model.Email" /&gt;
/// &lt;/FloatingLabel&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The control goes before the label and needs a <c>placeholder</c> (Bootstrap uses it to know whether it is
/// empty): the theme's controls set the label's text if none is given. With a Blazor <c>Input*</c>, set the
/// <c>placeholder</c> and the <c>id</c> (<see cref="FormField.InputId"/>) yourself. It works with
/// <see cref="FormInput"/>, <see cref="FormTextArea"/> (with a fixed height set by a class, not by <c>rows</c>), and
/// <see cref="FormSelect{TValue}"/>.</para>
/// <para>Markup and CSS only: the same in all render modes.</para>
/// </remarks>
public class FloatingLabel : FormField
{
    /// <inheritdoc />
    protected override bool IsFloating => true;
}
