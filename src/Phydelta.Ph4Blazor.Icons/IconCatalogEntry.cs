namespace Phydelta.Ph4Blazor.Icons;

/// <summary>Entry of an icon catalog (see <see cref="FeatherIconCatalog"/>).</summary>
/// <param name="Name">Original name of the icon (<c>"arrow-down-circle"</c>).</param>
/// <param name="MemberName">Name of the C# property (<c>"ArrowDownCircle"</c>).</param>
/// <param name="Source">The icon.</param>
/// <param name="Tags">Search tags from the original set (may be empty).</param>
public sealed record IconCatalogEntry(string Name, string MemberName, IconSource Source, IReadOnlyList<string> Tags);
