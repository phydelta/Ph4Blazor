using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Native date or time of the theme (<c>form-control</c>): a Blazor <see cref="InputDate{TValue}"/>
/// (<see cref="DateTime"/>, <see cref="DateTimeOffset"/>, <see cref="DateOnly"/>, <see cref="TimeOnly"/>, and their
/// nullable versions) with the classes, the size, the <c>id</c> and <c>aria-describedby</c> of the
/// <see cref="FormField"/>, and the form's validation. The date picker with its own calendar and ranges is another
/// component (#22).
/// </summary>
/// <typeparam name="TValue">Bound date type.</typeparam>
/// <remarks>
/// The browser draws the calendar. <b>Render modes:</b> those of <see cref="InputDate{TValue}"/>; in Static SSR it is
/// submitted with the form.
/// </remarks>
public partial class FormDate<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TValue>;
