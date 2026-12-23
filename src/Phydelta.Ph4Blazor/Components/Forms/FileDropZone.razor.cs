using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Drop zone for dragging and dropping files (replaces <c>dropzone</c>) over Blazor's <see cref="InputFile"/>: drag and
/// drop or click to choose, several files (<see cref="Multiple"/>), image thumbnails, type limits (<see cref="Accept"/>),
/// size (<see cref="MaxFileSize"/>) and count (<see cref="MaxFiles"/>) limits, and upload with progress and per-file
/// cancellation (<see cref="OnUpload"/>).
/// </summary>
/// <example>
/// <code>
/// &lt;FileDropZone Multiple="true" Accept="image/*,.pdf" MaxFileSize="5_000_000" OnUpload="Upload" /&gt;
///
/// @code {
///     private async Task Upload(FileUploadEventArgs e)
///     {
///         using var content = new MultipartFormDataContent();
///         // …or copy it to disk: await e.CopyToAsync(destination);
///         await using var stream = e.OpenReadStream();
///         content.Add(new StreamContent(stream), "file", e.File.Name);
///         using var response = await http.PostAsync("api/files", content, e.CancellationToken);
///         if (!response.IsSuccessStatusCode) e.Fail("The server did not accept it.");
///     }
/// }
/// </code>
/// </example>
/// <remarks>
/// <para><b>Files.</b> Each selection adds <see cref="FileDropZoneItem"/> to <see cref="Files"/> (those that break the
/// limits, as <see cref="FileUploadStatus.Rejected"/> with the reason) and notifies with <see cref="OnFilesAdded"/>.
/// With <see cref="AutoUpload"/> (default), the accepted ones are uploaded right away by calling
/// <see cref="OnUpload"/> once per file, in parallel; otherwise, with <see cref="UploadAsync"/>. While uploading, the file
/// shows a progress bar (<c>&lt;progress&gt;</c>, without <c>style</c> attributes) and a button to cancel, which cancels
/// the <see cref="FileUploadEventArgs.CancellationToken"/>. With a single file (without <see cref="Multiple"/> or with
/// <see cref="MaxFiles"/> = 1), the new one replaces the previous one.</para>
/// <para><b>Forms.</b> It is a <see cref="FormControlBase{TValue}"/>: with <c>@bind-Value</c> it receives the list of
/// accepted files that have not been canceled or failed (<see langword="null"/> if there are none: <c>[Required]</c> is
/// enough) to validate it with the <see cref="EditContext"/>, and inside a <see cref="FormField"/> it takes its
/// <c>id</c>, help, and errors.</para>
/// <para><b>Accessibility.</b> The zone is a transparent native <c>&lt;input type="file"&gt;</c> (focus, Enter, and Space
/// open the dialog) with the message as its accessible name; the remove and cancel buttons carry the file's name, and
/// errors are announced (<c>role="alert"</c>).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/>, and the additional attributes go to
/// the container.</para>
/// <para><b>Render modes.</b> Reading files requires interactivity. In <b>Static SSR</b> it degrades to a normal
/// <c>&lt;input type="file" class="form-control"&gt;</c> (with <see cref="Name"/>, <see cref="Multiple"/>, and
/// <see cref="Accept"/>) that is submitted with a <c>enctype="multipart/form-data"</c> form; there is no visual drag,
/// thumbnails, browser limits, progress, or events. In prerendering it is rendered as in interactive; a file chosen
/// before interactivity arrives is not processed. <see cref="InputFile"/> uses Blazor's JavaScript.</para>
/// </remarks>
public partial class FileDropZone
{
    private const long KiB = 1024;
    private const long PreviewFallbackLimit = 256 * KiB;

    private readonly List<FileDropZoneItem> _items = [];
    private bool _dragOver;
    private volatile bool _disposed;

    /// <summary>Appearance: list of files (default) or an image that fills the zone.</summary>
    [Parameter] public FileDropZoneVariant Variant { get; set; }

    /// <summary>Allows choosing or dropping several files at once.</summary>
    [Parameter] public bool Multiple { get; set; }

    /// <summary>
    /// Accepted types, like the <c>accept</c> attribute: extensions (<c>.pdf</c>) and MIME types (<c>image/png</c>,
    /// <c>image/*</c>) separated by commas. It is also checked when the file is received. Without a value, all.
    /// </summary>
    [Parameter] public string? Accept { get; set; }

    /// <summary>Maximum size of each file in bytes. Default 10 MiB.</summary>
    [Parameter] public long MaxFileSize { get; set; } = 10 * KiB * KiB;

    /// <summary>Maximum number of files accepted in the zone (without a value, no limit; 1 = the new one replaces the previous one).</summary>
    [Parameter] public int? MaxFiles { get; set; }

    /// <summary>Whether accepted files are uploaded as soon as they are chosen (with <see cref="OnUpload"/>). Default: yes.</summary>
    [Parameter] public bool AutoUpload { get; set; } = true;

    /// <summary>Whether images show their thumbnail. Default: yes.</summary>
    [Parameter] public bool ShowPreviews { get; set; } = true;

    /// <summary>Maximum side of the thumbnail in pixels (the browser reduces it). Default 96 in the list and 1024 in the image.</summary>
    [Parameter] public int? PreviewMaxSize { get; set; }


    /// <summary><c>name</c> of the <c>&lt;input type="file"&gt;</c> in Static SSR (the field of the multipart form).</summary>
    [Parameter] public string? Name { get; set; }

    /// <summary>
    /// Text of the box. Without a value, the localized text (<see cref="Ph4TextKeys.FileDropZoneMessage"/> or, with a single
    /// file, <see cref="Ph4TextKeys.FileDropZoneMessageSingle"/>). It is also the accessible name of the zone.
    /// </summary>
    [Parameter] public string? Message { get; set; }

    /// <summary>Content of the box instead of the icon and <see cref="Message"/>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Text of the button to change the image. Without a value, the localized one (<see cref="Ph4TextKeys.FileDropZoneChange"/>).</summary>
    [Parameter] public string? ChangeLabel { get; set; }

    /// <summary>Called for each accepted file that has to be uploaded (in parallel); see <see cref="FileUploadEventArgs"/>.</summary>
    [Parameter] public EventCallback<FileUploadEventArgs> OnUpload { get; set; }

    /// <summary>Called after each selection with the files added (also the rejected ones, with their reason).</summary>
    [Parameter] public EventCallback<IReadOnlyList<FileDropZoneItem>> OnFilesAdded { get; set; }

    /// <summary>Called when a file is removed (remove button, <see cref="RemoveAsync"/>, or when it is replaced by another).</summary>
    [Parameter] public EventCallback<FileDropZoneItem> OnFileRemoved { get; set; }

    /// <summary>The files of the zone, in the order they were added.</summary>
    public IReadOnlyList<FileDropZoneItem> Files => _items;

    /// <inheritdoc />
    protected override string? ControlId => Id is null ? FormField?.InputId : $"{Id}-input";

    private bool IsSingle => !Multiple || MaxFiles == 1;

    private bool AllowsMultiple => !IsSingle;

    private FileDropZoneItem? ImageItem => _items.LastOrDefault(i => i.Status != FileUploadStatus.Rejected);

    private string MessageOrDefault =>
        Message ?? GetText(IsSingle ? Ph4TextKeys.FileDropZoneMessageSingle : Ph4TextKeys.FileDropZoneMessage);

    private string ChangeLabelOrDefault => ChangeLabel ?? GetText(Ph4TextKeys.FileDropZoneChange);

    /// <summary>Uploads the pending files (without <see cref="AutoUpload"/>, or after a failure or a cancellation: it retries).</summary>
    public Task UploadAsync() =>
        UploadAllAsync(_items.Where(i => i.Status is FileUploadStatus.Pending or FileUploadStatus.Failed or FileUploadStatus.Canceled).ToList());

    /// <summary>Cancels the upload of <paramref name="item"/> (if it is uploading).</summary>
    public void Cancel(FileDropZoneItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Status == FileUploadStatus.Uploading)
        {
            item.Cancellation?.Cancel();
        }
    }

    /// <summary>Removes <paramref name="item"/> from the zone (canceling its upload) and notifies with <see cref="OnFileRemoved"/>.</summary>
    public async Task RemoveAsync(FileDropZoneItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!_items.Remove(item))
        {
            return;
        }

        Cancel(item);
        await OnFileRemoved.InvokeAsync(item);
        await NotifyValueAsync();
        StateHasChanged();
    }

    /// <summary>Removes all files (canceling the uploads in progress).</summary>
    public async Task ClearAsync()
    {
        foreach (var item in _items.ToList())
        {
            await RemoveAsync(item);
        }
    }

    private void SetDragOver(bool value) => _dragOver = value && !IsDisabled;

    private async Task OnChangeAsync(InputFileChangeEventArgs e)
    {
        _dragOver = false;
        if (IsDisabled)
        {
            return;
        }

        IReadOnlyList<IBrowserFile> elegidos = IsSingle ? [e.File] : e.GetMultipleFiles(int.MaxValue);
        if (IsSingle)
        {
            foreach (var anterior in _items.ToList())
            {
                _items.Remove(anterior);
                Cancel(anterior);
                await OnFileRemoved.InvokeAsync(anterior);
            }
        }

        var nuevos = new List<FileDropZoneItem>();
        foreach (var fichero in elegidos)
        {
            var item = new FileDropZoneItem(fichero) { Error = Validate(fichero) };
            item.Status = item.Error is null ? FileUploadStatus.Pending : FileUploadStatus.Rejected;
            _items.Add(item);
            nuevos.Add(item);
        }

        StateHasChanged();
        if (ShowPreviews)
        {
            foreach (var item in nuevos.Where(i => i.Status != FileUploadStatus.Rejected && i.IsImage))
            {
                item.PreviewUrl = await CreatePreviewAsync(item.File);
            }
        }

        await OnFilesAdded.InvokeAsync(nuevos);
        await NotifyValueAsync();
        if (AutoUpload)
        {
            // Without waiting: the InputFile event ends now and each upload repaints the zone as it advances. UploadOneAsync
            // catches all exceptions.
            _ = UploadAllAsync(nuevos.Where(i => i.Status == FileUploadStatus.Pending).ToList());
        }
    }

    // Type, size and count; null if accepted.
    private string? Validate(IBrowserFile file)
    {
        if (!IsAccepted(file, Accept))
        {
            return GetText(Ph4TextKeys.FileDropZoneRejectedType);
        }

        if (file.Size > MaxFileSize)
        {
            return FormatText(Ph4TextKeys.FileDropZoneRejectedSize, FormatSize(MaxFileSize));
        }

        if (MaxFiles is { } maximo && maximo > 1
            && _items.Count(i => i.Status is not (FileUploadStatus.Rejected or FileUploadStatus.Canceled or FileUploadStatus.Failed)) >= maximo)
        {
            return FormatText(Ph4TextKeys.FileDropZoneRejectedCount, maximo);
        }

        return null;
    }

    /// <summary>Whether <paramref name="file"/> meets <paramref name="accept"/> (syntax of the <c>accept</c> attribute).</summary>
    internal static bool IsAccepted(IBrowserFile file, string? accept)
    {
        if (string.IsNullOrWhiteSpace(accept))
        {
            return true;
        }

        foreach (var parte in accept.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (parte.StartsWith('.'))
            {
                if (file.Name.EndsWith(parte, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            else if (parte.EndsWith("/*", StringComparison.Ordinal))
            {
                if (file.ContentType.StartsWith(parte[..^1], StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            else if (string.Equals(file.ContentType, parte, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    // Thumbnail reduced by the browser; if that is not possible (a custom IBrowserFile), the original image if it is small.
    private async Task<string?> CreatePreviewAsync(IBrowserFile file)
    {
        var lado = PreviewMaxSize ?? (Variant == FileDropZoneVariant.Image ? 1024 : 96);
        try
        {
            IBrowserFile imagen;
            try
            {
                imagen = await file.RequestImageFileAsync("image/png", lado, lado);
            }
            catch (InvalidOperationException) when (file.Size <= PreviewFallbackLimit)
            {
                imagen = file;
            }

            await using var flujo = imagen.OpenReadStream(Math.Max(MaxFileSize, imagen.Size));
            using var memoria = new MemoryStream();
            await flujo.CopyToAsync(memoria);
            var tipo = string.IsNullOrEmpty(imagen.ContentType) ? "image/png" : imagen.ContentType;
            return $"data:{tipo};base64,{Convert.ToBase64String(memoria.GetBuffer(), 0, (int)memoria.Length)}";
        }
#pragma warning disable CA1031 // The thumbnail is optional: any failure (JS, format, size) leaves the file icon.
        catch (Exception)
#pragma warning restore CA1031
        {
            return null;
        }
    }

    private Task UploadAllAsync(List<FileDropZoneItem> items) =>
        OnUpload.HasDelegate && items.Count > 0 ? Task.WhenAll(items.Select(UploadOneAsync)) : Task.CompletedTask;

    private async Task UploadOneAsync(FileDropZoneItem item)
    {
        using var cancelacion = new CancellationTokenSource();
        item.Cancellation = cancelacion;
        item.Status = FileUploadStatus.Uploading;
        item.Progress = 0;
        item.LastReportedProgress = 0;
        item.Error = null;
        StateHasChanged();

        var args = new FileUploadEventArgs(item, MaxFileSize, cancelacion.Token, OnProgress);
        try
        {
            await OnUpload.InvokeAsync(args);
            cancelacion.Token.ThrowIfCancellationRequested();
            if (args.FailureMessage is { } motivo)
            {
                item.Status = FileUploadStatus.Failed;
                item.Error = motivo;
            }
            else
            {
                item.Status = FileUploadStatus.Completed;
                item.Progress = 100;
            }
        }
        catch (OperationCanceledException) when (cancelacion.IsCancellationRequested)
        {
            item.Status = FileUploadStatus.Canceled;
            item.Error = GetText(Ph4TextKeys.FileDropZoneCanceled);
        }
#pragma warning disable CA1031 // A handler failure marks the file as failed; it must not break the zone or the circuit.
        catch (Exception)
#pragma warning restore CA1031
        {
            item.Status = FileUploadStatus.Failed;
            item.Error = GetText(Ph4TextKeys.FileDropZoneFailed);
        }
        finally
        {
            item.Cancellation = null;
        }

        if (!_disposed)
        {
            await NotifyValueAsync();
            StateHasChanged();
        }
    }

    // Progress from the handler (it may come from another thread): repaints only when the whole percentage changes.
    private void OnProgress(FileDropZoneItem item, double percent)
    {
        item.Progress = percent;
        var entero = (int)percent;
        if (item.LastReportedProgress != entero && !_disposed)
        {
            item.LastReportedProgress = entero;
            _ = InvokeAsync(StateHasChanged);
        }
    }

    private async Task NotifyValueAsync()
    {
        // No files: null, so [Required] is enough to require one.
        var aceptados = _items
            .Where(i => i.Status is FileUploadStatus.Pending or FileUploadStatus.Uploading or FileUploadStatus.Completed)
            .Select(i => i.File)
            .ToList();
        await ValueChanged.InvokeAsync(aceptados.Count == 0 ? null : aceptados);
        if (EditContext is not null && FieldIdentifier is { } campo)
        {
            EditContext.NotifyFieldChanged(campo);
        }
    }

    private static string Percent(FileDropZoneItem item) => Math.Round(item.Progress).ToString(CultureInfo.InvariantCulture);

    private string RemoveLabel(FileDropZoneItem item) => FormatText(Ph4TextKeys.FileDropZoneRemove, item.Name);

    private string CancelLabel(FileDropZoneItem item) => FormatText(Ph4TextKeys.FileDropZoneCancel, item.Name);

    private string ProgressLabel(FileDropZoneItem item) => FormatText(Ph4TextKeys.FileDropZoneProgress, item.Name);

    /// <summary>Readable size (<c>1.5 MB</c>) with the component's culture, in multiples of 1024.</summary>
    internal string FormatSize(long bytes) => bytes switch
    {
        < KiB => string.Format(Culture, "{0} B", bytes),
        < KiB * KiB => string.Format(Culture, "{0:0.#} KB", bytes / (double)KiB),
        < KiB * KiB * KiB => string.Format(Culture, "{0:0.#} MB", bytes / (double)(KiB * KiB)),
        _ => string.Format(Culture, "{0:0.#} GB", bytes / (double)(KiB * KiB * KiB)),
    };

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing && !_disposed)
        {
            _disposed = true;
            foreach (var item in _items)
            {
                item.Cancellation?.Cancel();
            }
        }

        base.Dispose(disposing);
    }
}
