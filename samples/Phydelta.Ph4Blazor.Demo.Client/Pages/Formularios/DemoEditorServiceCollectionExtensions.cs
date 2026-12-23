using Phydelta.Ph4Blazor;

namespace Microsoft.Extensions.DependencyInjection;

public static class DemoEditorServiceCollectionExtensions
{
    /// <summary>
    /// Demo editor (#35): TinyMCE hosted on the demo server (<c>wwwroot/lib/tinymce</c>, copied with
    /// <c>node scripts/actualizar-tinymce.mjs</c>), with no CDN, with TinyMCE's GPL license and the language pack in
    /// Spanish. The same registration on the server and on the client.
    /// </summary>
    public static IPh4BlazorBuilder AddDemoEditor(this IPh4BlazorBuilder builder) =>
        builder.AddTinyMceEditor(o =>
        {
            o.ScriptPath = "lib/tinymce/tinymce.min.js";
            o.LicenseKey = "gpl";
            o.Languages.Add("es");
        });
}
