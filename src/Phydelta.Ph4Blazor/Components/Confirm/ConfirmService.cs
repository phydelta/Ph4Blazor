using System.Globalization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Confirmation dialogs from code: <see cref="ConfirmAsync(ConfirmOptions, CancellationToken)"/> opens a
/// <see cref="ConfirmDialog"/> and returns <see langword="true"/> if the user confirms. For destructive actions,
/// <see cref="ConfirmOptions.RequireTypedText"/> requires typing a text (name, slug, path) before enabling the
/// button. It relies on <see cref="ModalService"/>: the <see cref="ModalHost"/> of the layout paints it. It is registered by
/// <c>AddPh4Blazor()</c> as scoped.
/// </summary>
/// <example>
/// <code>
/// @* Layout (once, inside the interactive boundary): *@
/// &lt;ModalHost /&gt;
///
/// @inject ConfirmService Confirm
///
/// if (await Confirm.ConfirmAsync("Discard the changes?"))
/// {
///     …
/// }
///
/// var remove = await Confirm.ConfirmAsync(new ConfirmOptions
/// {
///     Title = "Remove the source",
///     Message = "The pages that cite it will stop linking to it.",
///     ConfirmText = "Remove",
///     Color = Color.Danger,
///     RequireTypedText = source.Path,
///     TypedTextComparison = StringComparison.OrdinalIgnoreCase,
/// });
/// </code>
/// </example>
/// <remarks>
/// <para><b>Result</b>: <see langword="true"/> only with the confirm button (or Enter in the typed field when it matches).
/// Canceling, the X button, Escape, a click on the backdrop, <see cref="ModalService.CancelAll"/>, the
/// <c>CancellationToken</c>, or disposing the <see cref="ModalHost"/> return <see langword="false"/>. The task
/// completes when the dialog has finished closing (after the animation).</para>
/// <para><b>Focus and keyboard</b>: focus starts in the typed-confirmation field or, if there is none, on the
/// cancel button (the safe choice); it is trapped in the dialog and returns to the element that had it when closed. Escape cancels.</para>
/// <para><b>Render modes</b> (<c>docs/render-modes.md</c>): requires interactivity, like
/// <see cref="ModalService"/>. It is <b>scoped</b> (one per circuit on Server, one per tab on WebAssembly) and needs
/// an interactive <see cref="ModalHost"/> in the same circuit or WebAssembly app. Without it (Static SSR, prerendering, or no host
/// in the layout) nothing opens and <see cref="ConfirmAsync(ConfirmOptions, CancellationToken)"/> immediately returns
/// <see langword="false"/>: check <see cref="IsAvailable"/> if you need to tell this apart, and in Static SSR
/// use a page or your own confirmation form.</para>
/// </remarks>
public sealed class ConfirmService
{
    private readonly ModalService _modals;

    /// <summary>Creates the service over the <see cref="ModalService"/> of the scope.</summary>
    public ConfirmService(ModalService modals)
    {
        ArgumentNullException.ThrowIfNull(modals);
        _modals = modals;
    }

    /// <summary>Whether there is an interactive <see cref="ModalHost"/> to paint the dialogs (if not, <see langword="false"/> is returned without asking).</summary>
    public bool IsAvailable => _modals.IsAvailable;

    /// <summary>Asks for confirmation with a message and, optionally, a title; the rest with the default values.</summary>
    /// <param name="message">Message of the dialog.</param>
    /// <param name="title">Title; without a value, the localized one.</param>
    /// <param name="cancellationToken">Cancels the open dialog (returns <see langword="false"/>).</param>
    /// <returns><see langword="true"/> if the user confirms.</returns>
    public Task<bool> ConfirmAsync(string message, string? title = null, CancellationToken cancellationToken = default) =>
        ConfirmAsync(new ConfirmOptions { Message = message, Title = title }, cancellationToken);

    /// <summary>Opens a confirmation dialog and waits for it to close.</summary>
    /// <param name="options">Texts, variant, typed confirmation and modal options.</param>
    /// <param name="cancellationToken">Cancels the open dialog (returns <see langword="false"/>).</param>
    /// <returns>
    /// <see langword="true"/> if the user confirms; <see langword="false"/> if they cancel in any way or if there is no
    /// interactive <see cref="ModalHost"/>.
    /// </returns>
    public async Task<bool> ConfirmAsync(ConfirmOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (cancellationToken.IsCancellationRequested || !_modals.IsAvailable)
        {
            return false;
        }

        var id = string.Create(CultureInfo.InvariantCulture, $"p4b-confirm-{Guid.NewGuid():N}")[..20];
        var referencia = _modals.Show<ConfirmDialog>(
            new Dictionary<string, object?>
            {
                [nameof(ConfirmDialog.Options)] = options,
                [nameof(ConfirmDialog.Id)] = id,
            },
            new ModalOptions
            {
                Size = options.Size,
                Centered = options.Centered,
                Backdrop = options.Backdrop,
                Class = options.Class,
                Style = options.Style,
                AdditionalAttributes = Attributes(options, id),
            });

        ModalResult resultado;
        using (cancellationToken.Register(referencia.Cancel))
        {
            resultado = await referencia.Result.ConfigureAwait(false);
        }
        return !resultado.Cancelled && resultado.Data is true;
    }

    // The message describes the dialog (aria-describedby); the consumer attributes take precedence.
    private static Dictionary<string, object> Attributes(ConfirmOptions options, string id)
    {
        var atributos = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        if (options.MessageContent is not null || !string.IsNullOrEmpty(options.Message))
        {
            atributos["aria-describedby"] = ConfirmDialog.MessageId(id);
        }
        if (options.AdditionalAttributes is not null)
        {
            foreach (var (nombre, valor) in options.AdditionalAttributes)
            {
                atributos[nombre] = valor;
            }
        }
        return atributos;
    }
}
