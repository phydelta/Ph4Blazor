using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Column of <see cref="DataTable{TItem}"/> that shows a property (or a calculation) of each row as text, with an
/// optional <see cref="Format"/>. It sorts by it and searches its text.
/// </summary>
/// <typeparam name="TItem">Type of the rows (inferred from the table).</typeparam>
/// <typeparam name="TProp">Type of the value (inferred from <see cref="Property"/>).</typeparam>
/// <remarks>
/// <para>Default title and key: the name and path of the property (<c>p =&gt; p.Cliente.Nombre</c> →
/// "Nombre" and <c>Cliente.Nombre</c>).</para>
/// <para>With an <see cref="IQueryable{T}"/> (Entity Framework…), sorting is translated into the query with
/// <see cref="Property"/>, and the search only looks at text columns (<c>string</c>), with <c>Contains</c>: whether case or accents
/// are distinguished then depends on the database.</para>
/// </remarks>
public class PropertyColumn<TItem, TProp> : DataTableColumn<TItem>
{
    private Expression<Func<TItem, TProp>>? _lastProperty;
    private Func<TItem, TProp>? _getter;
    private DataTableSort<TItem>? _sort;
    private string? _path;
    private string? _name;

    /// <summary>Property shown: <c>Property="p =&gt; p.Nombre"</c>.</summary>
    [Parameter, EditorRequired] public Expression<Func<TItem, TProp>> Property { get; set; } = default!;

    /// <summary>Format of the value if it is <see cref="IFormattable"/> (<c>"C"</c>, <c>"d"</c>, <c>"N2"</c>…), with the table's culture.</summary>
    [Parameter] public string? Format { get; set; }

    /// <inheritdoc />
    internal override DataTableSort<TItem>? SortDefinition => _sort;

    /// <inheritdoc />
    private protected override string? DefaultKey => _path;

    /// <inheritdoc />
    private protected override string? DefaultTitle => _name;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Property is null)
        {
            throw new InvalidOperationException($"{nameof(PropertyColumn<TItem, TProp>)} requires {nameof(Property)}.");
        }

        if (!ReferenceEquals(Property, _lastProperty))
        {
            _lastProperty = Property;
            _getter = Property.Compile();
            _sort = DataTableSort<TItem>.By(Property);
            _path = MemberPath(Property.Body);
            _name = Property.Body is MemberExpression member ? member.Member.Name : null;
        }
    }

    /// <inheritdoc />
    internal override void RenderCell(RenderTreeBuilder builder, TItem item) => builder.AddContent(0, Text(item));

    /// <inheritdoc />
    internal override string? GetSearchText(TItem item) => Text(item);

    /// <inheritdoc />
    internal override Expression<Func<TItem, bool>>? ContainsExpression(string term)
    {
        if (Property is not Expression<Func<TItem, string?>> texto)
        {
            return null;
        }

        // s => s != null && s.Contains(term), with the property instead of s. The term goes into a closure so that the
        // the query provider parameterizes it.
        Expression<Func<string?, bool>> plantilla = s => s != null && s.Contains(term);
        var cuerpo = new ParameterReplacer(plantilla.Parameters[0], texto.Body).Visit(plantilla.Body);
        return Expression.Lambda<Func<TItem, bool>>(cuerpo, texto.Parameters);
    }

    private string? Text(TItem item)
    {
        var value = _getter!(item);
        var culture = Owner.FormatCulture;
        return value switch
        {
            null => null,
            IFormattable formattable when Format is not null => formattable.ToString(Format, culture),
            IFormattable formattable => formattable.ToString(null, culture),
            _ => value.ToString(),
        };
    }

    private static string? MemberPath(Expression expression)
    {
        var partes = new Stack<string>();
        while (expression is MemberExpression member)
        {
            partes.Push(member.Member.Name);
            expression = member.Expression!;
            if (expression is null)
            {
                break;
            }
        }

        if (expression is UnaryExpression { NodeType: ExpressionType.Convert } convert && partes.Count == 0)
        {
            return MemberPath(convert.Operand);
        }

        return partes.Count == 0 ? null : string.Join('.', partes);
    }
}

// Replaces a parameter of an expression with another expression.
internal sealed class ParameterReplacer(ParameterExpression parameter, Expression replacement) : ExpressionVisitor
{
    protected override Expression VisitParameter(ParameterExpression node) => node == parameter ? replacement : base.VisitParameter(node);
}
