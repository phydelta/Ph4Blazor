using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme text area (<c>form-control</c>): a Blazor <see cref="InputTextArea"/> with the classes, the size, the
/// <c>id</c> and <c>aria-describedby</c> of the <see cref="FormField"/>, and the form's validation.
/// </summary>
/// <remarks>
/// With a <see cref="FloatingLabel"/>, the height is set with a class (<c>rows</c> does not count in <c>form-floating</c>).
/// <b>Render modes:</b> those of <see cref="InputTextArea"/>; in Static SSR it is submitted with the form.
/// </remarks>
public partial class FormTextArea;
