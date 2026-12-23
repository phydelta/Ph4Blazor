using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme native dropdown (<c>form-select</c>): a Blazor <see cref="InputSelect{TValue}"/> with the classes, the size,
/// and the <c>id</c> and <c>aria-describedby</c> of the <see cref="FormField"/>, and the form's validation. With an
/// array as <typeparamref name="TValue"/>, it is multiple-selection (as in <see cref="InputSelect{TValue}"/>). The
/// list with search and tags is another component (#21).
/// </summary>
/// <typeparam name="TValue">Bound value type (string, number, enum, <see cref="Guid"/>... or an array).</typeparam>
/// <example>
/// <code>
/// &lt;FormSelect @bind-Value="model.Country" aria-label="Country"&gt;
///   &lt;option value=""&gt;Choose...&lt;/option&gt;
///   &lt;option value="es"&gt;Spain&lt;/option&gt;
/// &lt;/FormSelect&gt;
/// </code>
/// </example>
/// <remarks><b>Render modes:</b> those of <see cref="InputSelect{TValue}"/>; in Static SSR it is submitted with the form.</remarks>
public partial class FormSelect<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TValue>;
