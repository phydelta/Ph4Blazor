namespace Phydelta.Ph4Blazor.Integrations.Editor;

/// <summary>
/// Global configuration of <see cref="TinyMceEditor"/>: where TinyMCE is loaded from, with which license, and which
/// language packages are available. It is registered with <c>AddPh4Blazor().AddTinyMceEditor(o =&gt; …)</c>.
/// </summary>
/// <remarks>
/// <para><b>The package does not include TinyMCE.</b> TinyMCE 7+ is distributed under GPLv2+ or a commercial license: the
/// application hosts it on its own origin (for example with <c>node scripts/actualizar-tinymce.mjs --destino wwwroot/lib/tinymce</c>,
/// or by copying the folder of the npm package <c>tinymce</c>) and declares its license in <see cref="LicenseKey"/>. No CDN
/// is used. See the package README and the editor's ADR.</para>
/// </remarks>
public sealed class TinyMceEditorOptions
{
    /// <summary>Default path of <see cref="ScriptPath"/>: <c>lib/tinymce/tinymce.min.js</c>.</summary>
    public const string DefaultScriptPath = "lib/tinymce/tinymce.min.js";

    /// <summary>
    /// Path of <c>tinymce.min.js</c>, relative to the document base (<c>&lt;base href&gt;</c>) or absolute. TinyMCE loads the
    /// theme, the model, the icons, the plugins, the skins and the languages from the same folder. By default,
    /// <see cref="DefaultScriptPath"/>.
    /// </summary>
    /// <remarks>If the path is from another origin, add it to <c>script-src</c> and <c>style-src</c> of the CSP (docs/csp.md).</remarks>
    public string ScriptPath { get; set; } = DefaultScriptPath;

    /// <summary>
    /// <c>license_key</c> of TinyMCE: <c>"gpl"</c> to accept the GPLv2+ license (open source), or the key of a commercial
    /// license (which also needs the <c>licensekeymanager</c> plugin from the commercial download). By default
    /// <see langword="null"/>: the library does not choose the application's license and, without a key, TinyMCE 8 disables
    /// the editor and warns in the console.
    /// </summary>
    public string? LicenseKey { get; set; }

    /// <summary>
    /// Codes of the language packages available in <c>{TinyMCE folder}/langs/{code}.js</c> (for example <c>"es"</c> or
    /// <c>"pt_BR"</c>). The editor picks the one for the interface culture (that of a <c>Ph4Culture</c> or
    /// <see cref="System.Globalization.CultureInfo.CurrentUICulture"/>); if there is none, TinyMCE shows English. Empty by
    /// default.
    /// </summary>
    public IList<string> Languages { get; } = [];
}
