using System.Collections;
using System.Linq.Expressions;

namespace Phydelta.Ph4Blazor.Tests.Tables;

/// <summary>Test row of the tables (#31): the data of <c>advance-tables.pug</c>.</summary>
public sealed record PersonaDePrueba(int Id, string Nombre, string Email, int Edad, decimal Saldo = 0m)
{
    /// <summary>The first 12 rows of <c>advance-tables.pug</c> (with a name that has an accent).</summary>
    public static List<PersonaDePrueba> Lista() =>
    [
        new(1, "Anna", "anna@example.com", 18, 1234.5m),
        new(2, "Homer", "homer@example.com", 35),
        new(3, "Oscar", "oscar@example.com", 52),
        new(4, "Emily", "emily@example.com", 30),
        new(5, "Jara", "jara@example.com", 25),
        new(6, "Clark", "clark@example.com", 39),
        new(7, "Jennifer", "jennifer@example.com", 52),
        new(8, "Tony", "tony@example.com", 30),
        new(9, "Tom", "tom@example.com", 25),
        new(10, "Michael", "michael@example.com", 39),
        new(11, "Antony", "antony@example.com", 39),
        new(12, "Ramón", "ramon@example.com", 52),
    ];
}

/// <summary>
/// <see cref="IQueryable{T}"/> that is not an <see cref="EnumerableQuery{T}"/>: the table treats it as the query of a
/// provider (Entity Framework…) and applies the search, the sort and the page to it with expressions.
/// </summary>
public sealed class ConsultaDePrueba<T>(IEnumerable<T> datos) : IQueryable<T>
{
    private readonly IQueryable<T> _interna = datos.AsQueryable();

    public Type ElementType => _interna.ElementType;

    public Expression Expression => _interna.Expression;

    public IQueryProvider Provider => _interna.Provider;

    public IEnumerator<T> GetEnumerator() => _interna.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
