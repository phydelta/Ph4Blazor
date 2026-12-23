using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Data of <see cref="FileDropZone.OnUpload"/>: the file to upload, the cancellation token (triggered by the file's
/// cancel button, by removing it, or by disposing the component), and how to report progress.
/// </summary>
/// <example>
/// <code>
/// private async Task Upload(FileUploadEventArgs e)
/// {
///     await using var destination = File.Create(Path.Combine(folder, Path.GetRandomFileName()));
///     await e.CopyToAsync(destination); // reads in blocks, reports progress, and honors cancellation
/// }
/// </code>
/// </example>
public sealed class FileUploadEventArgs : EventArgs
{
    private readonly Action<FileDropZoneItem, double> _progress;

    internal FileUploadEventArgs(FileDropZoneItem item, long maxFileSize, CancellationToken cancellationToken,
        Action<FileDropZoneItem, double> progress)
    {
        Item = item;
        MaxFileSize = maxFileSize;
        CancellationToken = cancellationToken;
        _progress = progress;
    }

    /// <summary>The file and its state in the zone.</summary>
    public FileDropZoneItem Item { get; }

    /// <summary>The browser file.</summary>
    public IBrowserFile File => Item.File;

    /// <summary>Maximum size allowed (the zone's <see cref="FileDropZone.MaxFileSize"/>).</summary>
    public long MaxFileSize { get; }

    /// <summary>Canceled when the cancel button is pressed, when the file is removed, or when the component is disposed.</summary>
    public CancellationToken CancellationToken { get; }

    internal string? FailureMessage { get; private set; }

    /// <summary>Opens the file's content with the zone's limit and its cancellation token.</summary>
    public Stream OpenReadStream() => File.OpenReadStream(MaxFileSize, CancellationToken);

    /// <summary>Reports the upload progress (from 0 to 100): the file's progress bar is updated.</summary>
    public void ReportProgress(double percent) => _progress(Item, Math.Clamp(percent, 0, 100));

    /// <summary>
    /// Copies the file to <paramref name="destination"/> in blocks, reporting progress and honoring the
    /// <see cref="CancellationToken"/>.
    /// </summary>
    public async Task CopyToAsync(Stream destination, int bufferSize = 81920)
    {
        ArgumentNullException.ThrowIfNull(destination);
        await using var origen = OpenReadStream();
        var buffer = new byte[Math.Max(1024, bufferSize)];
        long leidos = 0;
        int n;
        while ((n = await origen.ReadAsync(buffer, CancellationToken)) > 0)
        {
            await destination.WriteAsync(buffer.AsMemory(0, n), CancellationToken);
            leidos += n;
            ReportProgress(File.Size > 0 ? leidos * 100d / File.Size : 100);
        }

        ReportProgress(100);
    }

    /// <summary>
    /// Marks the upload as failed with <paramref name="message"/> (shown below the file) without throwing an exception.
    /// If the handler throws one, the file also fails, but with a generic message (the exception's message is not shown).
    /// </summary>
    public void Fail(string message) => FailureMessage = message;
}
