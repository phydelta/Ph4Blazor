using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Two-step verification form: one input box per digit of the code (6 by default, with a dash in the middle),
/// "Don't ask again on this device" (es: "No volver a preguntar en este dispositivo"), verify, and a link to resend
/// the code. Data in <see cref="TwoFactorModel"/> (<see cref="TwoFactorModel.Code"/> is the full code).
/// </summary>
/// <remarks>
/// <para>Template without logic: the application checks the code in <see cref="AuthFormBase{TModel}.OnValidSubmit"/>
/// (with Identity, <c>SignInManager.TwoFactorAuthenticatorSignInAsync</c>). Default form name:
/// <c>two-factor</c>. The input boxes are submitted as <c>{ModelName}.Digits[0]</c>…, which
/// <c>[SupplyParameterFromForm]</c> converts into <see cref="TwoFactorModel.Digits"/>.</para>
/// <para><b>Render modes.</b> In Static SSR the input boxes are normal single-character fields (<c>maxlength="1"</c>,
/// <c>inputmode="numeric"</c>): you move from one to the next with Tab, the button is always enabled, and the server
/// validates the code. With interactivity (and already in prerendering, with the same markup) it behaves like
/// <c>2fa-verification.js</c>: typing a digit jumps to the next box, a pasted code is spread across the boxes,
/// Backspace in an empty box goes back to the previous one, the arrow keys move the focus, and
/// "Verify" (es: "Verificar") is disabled until the code is complete. Focus uses Blazor's
/// <c>ElementReference.FocusAsync()</c>; there is no custom JS.</para>
/// <para>Accessibility: the input boxes form a named group (<see cref="CodeLabel"/>), each with its label
/// ("Digit {0} of {1}" (es: "Dígito {0} de {1}")...); the first has <c>autocomplete="one-time-code"</c> and
/// <c>autofocus</c> (if <see cref="AutoFocus"/>).</para>
/// </remarks>
public partial class TwoFactorForm
{
    private ElementReference[] _inputs = [];

    /// <summary>Creates the form with its default texts.</summary>
    public TwoFactorForm()
    {
        FormName = "two-factor";
    }

    /// <inheritdoc />
    protected override string? DefaultTitle => GetText(Ph4TextKeys.TwoFactorTitle);

    /// <inheritdoc />
    protected override string? DefaultSubtitle => FormatText(Ph4TextKeys.TwoFactorSubtitle, Length);

    /// <inheritdoc />
    protected override string? DefaultSubmitText => GetText(Ph4TextKeys.TwoFactorSubmit);

    /// <summary>Content below the subtitle (for example, "Don't have access? Use another method").</summary>
    [Parameter] public RenderFragment? Help { get; set; }

    /// <summary>Accessible name of the input group. Without a value, the localized text (<see cref="Ph4TextKeys.TwoFactorCode"/>).</summary>
    [Parameter] public string? CodeLabel { get; set; }

    /// <summary>Whether the dash in the middle of the input boxes is rendered. Default <see langword="true"/>.</summary>
    [Parameter] public bool ShowSeparator { get; set; } = true;

    /// <summary>Whether the first input box gets focus when the page loads (<c>autofocus</c>). Default <see langword="true"/>.</summary>
    [Parameter] public bool AutoFocus { get; set; } = true;

    /// <summary>Whether the "Don't ask again on this device" (es: "No volver a preguntar en este dispositivo") checkbox is rendered. Default <see langword="true"/>.</summary>
    [Parameter] public bool ShowRememberDevice { get; set; } = true;

    /// <summary>Text of the device-remember checkbox. Without a value, the localized text (<see cref="Ph4TextKeys.TwoFactorRememberDevice"/>).</summary>
    [Parameter] public string? RememberDeviceLabel { get; set; }

    /// <summary>Address of "Didn't receive the code?" (es: "¿No has recibido el código?"). Without it (and without a custom footer) there is no footer.</summary>
    [Parameter] public string? ResendHref { get; set; }

    /// <summary>Text of the link to resend the code. Without a value, the localized text (<see cref="Ph4TextKeys.TwoFactorResend"/>).</summary>
    [Parameter] public string? ResendText { get; set; }

    /// <summary>Number of digits in the code (the length of <see cref="TwoFactorModel.Digits"/>).</summary>
    protected int Length => CurrentModel.Digits.Length;

    /// <summary>Whether all input boxes have a digit.</summary>
    protected bool IsComplete => Length > 0 && CurrentModel.Digits.All(d => !string.IsNullOrEmpty(d));

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        CurrentModel.Digits ??= new string?[6];
        if (_inputs.Length != Length)
        {
            _inputs = new ElementReference[Length];
        }
    }

    private string DigitId(int index) => $"{FieldId(nameof(TwoFactorModel.Digits))}-{index}";

    private string DigitName(int index) =>
        string.Create(CultureInfo.InvariantCulture, $"{FieldName(nameof(TwoFactorModel.Digits))}[{index}]");

    private string DigitLabel(int index) => FormatText(Ph4TextKeys.TwoFactorDigit, index + 1, Length);

    /// <summary>
    /// A digit typed (or a pasted code) in the input box <paramref name="index"/>: spreads the digits from that box
    /// and moves the focus to the next free one, like <c>2fa-verification.js</c>.
    /// </summary>
    private async Task SetDigitAsync(int index, string? value)
    {
        var digits = CurrentModel.Digits;
        var nuevos = (value ?? "").Where(char.IsAsciiDigit).ToArray();
        var destino = index;
        if (nuevos.Length == 0)
        {
            digits[index] = null;
        }
        else
        {
            var ultimo = index;
            for (var k = 0; k < nuevos.Length && index + k < digits.Length; k++)
            {
                digits[index + k] = nuevos[k].ToString();
                ultimo = index + k;
            }
            destino = Math.Min(ultimo + 1, digits.Length - 1);
        }

        var campo = new FieldIdentifier(CurrentModel, nameof(TwoFactorModel.Code));
        if (IsComplete || IsInvalid(nameof(TwoFactorModel.Code)))
        {
            // It is only validated when the code is complete or to clear an error, not while typing.
            EditContext.NotifyFieldChanged(campo);
        }

        if (destino != index)
        {
            await FocusAsync(destino);
        }
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs e, int index)
    {
        var destino = e.Key switch
        {
            "Backspace" when string.IsNullOrEmpty(CurrentModel.Digits[index]) => index - 1,
            "ArrowLeft" => index - 1,
            "ArrowRight" => index + 1,
            _ => -1,
        };
        if (destino >= 0 && destino < Length && destino != index)
        {
            await FocusAsync(destino);
        }
    }

    private async Task FocusAsync(int index)
    {
        try
        {
            await _inputs[index].FocusAsync();
        }
        catch (JSDisconnectedException)
        {
            // Circuit closed: there is no one to give focus to.
        }
        catch (TaskCanceledException)
        {
            // Circuit closing.
        }
    }
}
