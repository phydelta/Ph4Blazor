using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme file picker (<c>form-control</c> of type file, "File input" from <c>modules/forms/basic/form-control</c>): a
/// Blazor <see cref="InputFile"/> with the classes, the size, and the <c>id</c> and <c>aria-describedby</c> of the
/// <see cref="FormField"/>. The drag-and-drop zone is another component (#23).
/// </summary>
/// <example>
/// <code>
/// &lt;FormField Label="Attachments"&gt;
///   &lt;FormFile Multiple="true" OnChange="Load" accept=".pdf,image/*" /&gt;
/// &lt;/FormField&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Render modes.</b> With interactivity, <see cref="OnChange"/> receives the files
/// (<see cref="InputFileChangeEventArgs"/>; <see cref="InputFile"/> uses Blazor's JavaScript). In <b>Static SSR</b>,
/// <see cref="OnChange"/> is not raised: the control is a normal <c>&lt;input type="file"&gt;</c> that is submitted
/// with the form if the form has <c>enctype="multipart/form-data"</c> and the control has a <c>name</c>; the page
/// receives it with <c>[SupplyParameterFromForm]</c> (<see cref="IBrowserFile"/>) or from an endpoint.</para>
/// </remarks>
public partial class FormFile
{
    /// <summary>Called when files are chosen (only with interactivity).</summary>
    [Parameter] public EventCallback<InputFileChangeEventArgs> OnChange { get; set; }

    /// <summary>Allows choosing several files (<c>multiple</c>).</summary>
    [Parameter] public bool Multiple { get; set; }

    /// <summary>Size of the control. Without it, that of the containing <see cref="FormField"/>.</summary>
    [Parameter] public Size? Size { get; set; }

    [CascadingParameter] private FormFieldContext? FormField { get; set; }

    [CascadingParameter] private InputGroup? InputGroup { get; set; }

    private Size CurrentSize => InputGroup is not null ? Phydelta.Ph4Blazor.Size.Medium : Size ?? FormField?.Size ?? Phydelta.Ph4Blazor.Size.Medium;
}
