namespace Phydelta.Ph4Blazor;

/// <summary>
/// Date range of a <see cref="DateRangePicker"/>: start and end, both included. While it is being chosen, the end
/// may be missing.
/// </summary>
/// <remarks>
/// It has a single public constructor (without parameters), so form binding in Static SSR
/// (<c>[SupplyParameterFromForm]</c>) fills it from the <c>{name}.Start</c> and <c>{name}.End</c> fields.
/// </remarks>
/// <example><code>var week = new DateRange { Start = new(2026, 11, 9), End = new(2026, 11, 15) };</code></example>
public sealed record DateRange
{
    /// <summary>First day of the range.</summary>
    public DateOnly? Start { get; init; }

    /// <summary>Last day of the range (included).</summary>
    public DateOnly? End { get; init; }

    /// <summary>Whether it has a start and an end.</summary>
    public bool IsComplete => Start is not null && End is not null;

    /// <summary>Whether <paramref name="date"/> is within the full range (both ends included).</summary>
    public bool Contains(DateOnly date) => Start is { } inicio && End is { } fin && date >= inicio && date <= fin;
}
