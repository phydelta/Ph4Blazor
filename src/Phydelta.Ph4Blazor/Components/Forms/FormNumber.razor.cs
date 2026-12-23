using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme numeric field (<c>form-control</c>): a Blazor <see cref="InputNumber{TValue}"/> (the same types:
/// <see cref="int"/>, <see cref="long"/>, <see cref="short"/>, <see cref="float"/>, <see cref="double"/>,
/// <see cref="decimal"/>, and their nullable versions) with the classes, the size, the <c>id</c> and
/// <c>aria-describedby</c> of the <see cref="FormField"/>, and the form's validation. For a number with − and +
/// buttons, use <see cref="InputQuantity{TValue}"/>.
/// </summary>
/// <typeparam name="TValue">Bound numeric type.</typeparam>
/// <remarks>
/// <c>min</c>, <c>max</c>, and <c>step</c> are passed as attributes. <b>Render modes:</b> those of
/// <see cref="InputNumber{TValue}"/>; in Static SSR it is submitted with the form.
/// </remarks>
public partial class FormNumber<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TValue>;
