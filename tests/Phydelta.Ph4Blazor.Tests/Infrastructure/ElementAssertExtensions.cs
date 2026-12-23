using AngleSharp.Dom;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// Assertions on rendered elements that repeat in every component: combined classes
/// (the generated ones plus those of the <c>Class</c> parameter) and accessibility attributes. They return the element
/// so they can be chained.
/// </summary>
public static class ElementAssertExtensions
{
    /// <summary>
    /// Checks that the element has all the indicated classes, in any order and even if it has others.
    /// </summary>
    public static IElement ShouldHaveClasses(this IElement element, params string[] expected)
    {
        ArgumentNullException.ThrowIfNull(element);
        var faltan = expected.Where(c => !element.ClassList.Contains(c)).ToArray();
        Assert.True(faltan.Length == 0,
            $"Faltan las clases [{string.Join(", ", faltan)}] en <{element.LocalName} class=\"{element.ClassName}\">.");
        return element;
    }

    /// <summary>Checks that the element has none of the indicated classes.</summary>
    public static IElement ShouldNotHaveClasses(this IElement element, params string[] unexpected)
    {
        ArgumentNullException.ThrowIfNull(element);
        var sobran = unexpected.Where(element.ClassList.Contains).ToArray();
        Assert.True(sobran.Length == 0,
            $"Sobran las clases [{string.Join(", ", sobran)}] en <{element.LocalName} class=\"{element.ClassName}\">.");
        return element;
    }

    /// <summary>
    /// Checks that the <c>class</c> attribute does not repeat any class (a sign of a bad combination of the
    /// <c>Class</c> parameter with the generated classes).
    /// </summary>
    public static IElement ShouldHaveNoDuplicateClasses(this IElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        var duplicadas = (element.GetAttribute("class") ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .GroupBy(c => c, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToArray();
        Assert.True(duplicadas.Length == 0,
            $"Clases repetidas [{string.Join(", ", duplicadas)}] en <{element.LocalName}>.");
        return element;
    }

    /// <summary>
    /// Checks the value of an <c>aria-*</c> attribute. <paramref name="name"/> may or may not carry the prefix
    /// (<c>"expanded"</c> or <c>"aria-expanded"</c>).
    /// </summary>
    public static IElement ShouldHaveAria(this IElement element, string name, string expectedValue)
    {
        ArgumentNullException.ThrowIfNull(element);
        var atributo = AriaName(name);
        Assert.True(element.HasAttribute(atributo), $"<{element.LocalName}> no tiene el atributo {atributo}.");
        Assert.Equal(expectedValue, element.GetAttribute(atributo));
        return element;
    }

    /// <summary>Checks that the element does not have the indicated <c>aria-*</c> attribute.</summary>
    public static IElement ShouldNotHaveAria(this IElement element, string name)
    {
        ArgumentNullException.ThrowIfNull(element);
        var atributo = AriaName(name);
        Assert.False(element.HasAttribute(atributo), $"<{element.LocalName}> no debería tener {atributo}.");
        return element;
    }

    /// <summary>Checks the <c>role</c> attribute.</summary>
    public static IElement ShouldHaveRole(this IElement element, string expectedRole)
    {
        ArgumentNullException.ThrowIfNull(element);
        Assert.Equal(expectedRole, element.GetAttribute("role"));
        return element;
    }

    private static string AriaName(string name) =>
        name.StartsWith("aria-", StringComparison.Ordinal) ? name : "aria-" + name;
}
