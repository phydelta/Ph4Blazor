using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>A file of a <see cref="FileDropZone"/>: the <see cref="IBrowserFile"/> and its state.</summary>
public sealed class FileDropZoneItem
{
    internal FileDropZoneItem(IBrowserFile file)
    {
        File = file;
    }

    /// <summary>The browser file (read it with <see cref="IBrowserFile.OpenReadStream"/> or in <see cref="FileDropZone.OnUpload"/>).</summary>
    public IBrowserFile File { get; }

    /// <summary>File name.</summary>
    public string Name => File.Name;

    /// <summary>Size in bytes.</summary>
    public long Size => File.Size;

    /// <summary>MIME type reported by the browser (may be empty).</summary>
    public string ContentType => File.ContentType;

    /// <summary>Whether the browser identifies it as an image (<c>image/*</c>).</summary>
    public bool IsImage => File.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);

    /// <summary>State: pending, uploading, uploaded, failed, canceled, or rejected.</summary>
    public FileUploadStatus Status { get; internal set; }

    /// <summary>Upload progress, from 0 to 100.</summary>
    public double Progress { get; internal set; }

    /// <summary>Reason for the rejection, failure, or cancellation; <see langword="null"/> if there is none.</summary>
    public string? Error { get; internal set; }

    /// <summary>Thumbnail of an image (<c>data:</c> URL), or <see langword="null"/>.</summary>
    public string? PreviewUrl { get; internal set; }

    /// <summary>Free data of the application (for example, the identifier the server returns when uploading it).</summary>
    public object? Tag { get; set; }

    internal CancellationTokenSource? Cancellation { get; set; }

    internal int? LastReportedProgress { get; set; }
}
