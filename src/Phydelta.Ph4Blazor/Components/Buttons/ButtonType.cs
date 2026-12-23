namespace Phydelta.Ph4Blazor;

/// <summary>Attribute <c>type</c> of a <see cref="Button"/>.</summary>
public enum ButtonType
{
    /// <summary><c>type="button"</c>: does not submit forms (default).</summary>
    Button,

    /// <summary><c>type="submit"</c>: submits the form that contains it.</summary>
    Submit,

    /// <summary><c>type="reset"</c>: resets the form that contains it.</summary>
    Reset,
}
