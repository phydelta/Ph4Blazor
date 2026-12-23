using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme text field (<c>form-control</c>): a Blazor <see cref="InputText"/> with the classes of
/// <see cref="Styling.IStyleProvider.FormInput"/>, the size, and the <c>id</c> and <c>aria-describedby</c> of the
/// <see cref="FormField"/>, and the form's validation. It works for <c>text</c>, <c>email</c>, <c>url</c>, <c>tel</c>,
/// <c>search</c> and, without the show button, <c>password</c> (<see cref="Type"/>).
/// </summary>
/// <example>
/// <code>
/// &lt;FormField Label="Email"&gt;
///   &lt;FormInput Type="email" @bind-Value="model.Email" placeholder="name@example.com" /&gt;
/// &lt;/FormField&gt;
/// </code>
/// </example>
/// <remarks>
/// Additional attributes (<c>placeholder</c>, <c>autocomplete</c>, <c>maxlength</c>, <c>disabled</c>...) go to the
/// <c>&lt;input&gt;</c>. <b>Render modes:</b> those of <see cref="InputText"/>; in Static SSR it is submitted with the
/// form (the <c>name</c> comes from <c>@bind-Value</c>).
/// </remarks>
public partial class FormInput
{
    /// <summary>Type of the <c>&lt;input&gt;</c>: <c>text</c> (default), <c>email</c>, <c>url</c>, <c>tel</c>, <c>search</c>...</summary>
    [Parameter] public string Type { get; set; } = "text";

    /// <summary>
    /// Read-only text with no field look (<c>form-control-plaintext</c>, "Readonly plain text"). Implies <c>readonly</c>.
    /// </summary>
    [Parameter] public bool Plaintext { get; set; }
}
