namespace Phydelta.Ph4Blazor.Integrations.CodeEditor;

/// <summary>Language of the <see cref="CodeEditor"/>: syntax highlighting, indentation and its own keys.</summary>
public enum CodeEditorLanguage
{
    /// <summary>Plain text without highlighting.</summary>
    PlainText,

    /// <summary>
    /// Markdown with GitHub's extensions (tables, strikethrough, task lists). Enter continues lists and quotes, and Backspace
    /// removes their marker.
    /// </summary>
    Markdown,

    /// <summary>YAML (for example, the header of a note or a configuration file).</summary>
    Yaml,

    /// <summary>JSON.</summary>
    Json,
}

/// <summary>Severity of a <see cref="CodeDiagnostic"/>: the margin icon and the underline color.</summary>
public enum CodeDiagnosticSeverity
{
    /// <summary>Error (red).</summary>
    Error,

    /// <summary>Warning (yellow).</summary>
    Warning,

    /// <summary>Information (blue).</summary>
    Info,

    /// <summary>Hint (gray, subtle).</summary>
    Hint,
}

/// <summary>
/// Validation mark of a <see cref="CodeEditor"/> (<see cref="CodeEditor.Diagnostics"/>): it is painted in the margin and
/// underlines the text; its message appears on hover, in the diagnostics panel (Ctrl+Shift+M), and the screen reader
/// announces it when reached with F8.
/// </summary>
/// <param name="Line">Line, from 1. Outside the document it is adjusted to the first or the last one.</param>
/// <param name="Column">Column, from 1 (in UTF-16 characters, like <see cref="string.Length"/>).</param>
/// <param name="Message">Message.</param>
/// <param name="Severity">Severity. By default <see cref="CodeDiagnosticSeverity.Error"/>.</param>
public sealed record CodeDiagnostic(int Line, int Column, string Message,
    CodeDiagnosticSeverity Severity = CodeDiagnosticSeverity.Error)
{
    /// <summary>
    /// Line where the marked span ends. Without it, the word that starts at <see cref="Column"/> (or one character) is marked.
    /// </summary>
    public int? EndLine { get; init; }

    /// <summary>Column (exclusive) where the span ends, with <see cref="EndLine"/>. Without it, the end of that line.</summary>
    public int? EndColumn { get; init; }

    /// <summary>Origin of the diagnostic (for example, "yaml" or "links"), shown with the message.</summary>
    public string? Source { get; init; }
}

/// <summary>
/// Suggestion returned by the <see cref="CodeEditor.CompletionProvider"/>: it is shown in the autocompletion list and,
/// when chosen, replaces the query (<see cref="CodeCompletionContext.Query"/>) with <see cref="InsertText"/>.
/// </summary>
/// <param name="Label">List text (and the text inserted if there is no <see cref="InsertText"/>).</param>
public sealed record CodeCompletionItem(string Label)
{
    /// <summary>Detail shown next to the label, more subtle (for example, a note's folder).</summary>
    public string? Detail { get; init; }

    /// <summary>
    /// Text inserted instead of the query. Without it, <see cref="Label"/>. It can close the marker (for example,
    /// <c>"My note]]"</c> after the trigger <c>"[["</c>).
    /// </summary>
    public string? InsertText { get; init; }

    /// <summary>
    /// Cursor position after inserting, in UTF-16 characters (like <see cref="string.Length"/>) from the start of the
    /// inserted text. Without it, the end; values outside the text are limited to its start or its end. It leaves the cursor
    /// before the closer of the marker, to keep typing inside it: with <c>InsertText = "my-note]]"</c> and
    /// <c>CursorOffset = 7</c>, the result is <c>[[my-note|]]</c>, whether or not the editor had already closed the brackets.
    /// </summary>
    public int? CursorOffset { get; init; }

    /// <summary>Extended information shown beside the list, for the selected suggestion.</summary>
    public string? Info { get; init; }

    /// <summary>
    /// Type of the suggestion (<c>keyword</c>, <c>variable</c>, <c>property</c>, <c>text</c>…): it is added as the class
    /// <c>cm-completionIcon-{type}</c> to style it on its own.
    /// </summary>
    public string? Type { get; init; }
}

/// <summary>What the <see cref="CodeEditor.CompletionProvider"/> receives on each request.</summary>
/// <param name="TextBeforeCursor">Up to 1000 characters of the document before the cursor (to check the context: the line,
/// the YAML header…).</param>
/// <param name="Trigger">The trigger from <see cref="CodeEditor.CompletionTriggers"/> that opened the request
/// (<c>"[["</c>, <c>"[@"</c>, <c>"#"</c>…), or <see langword="null"/> if it was requested with Ctrl+Space or on a word.</param>
/// <param name="Query">What was typed between the trigger (or the start of the word) and the cursor: what replaces the
/// chosen suggestion.</param>
/// <param name="Line">Cursor line, from 1.</param>
/// <param name="Column">Cursor column, from 1.</param>
/// <param name="Explicit">Whether it was requested with Ctrl+Space (or <see cref="CodeEditor.StartCompletionAsync"/>)
/// and not while typing.</param>
public sealed record CodeCompletionContext(string TextBeforeCursor, string? Trigger, string Query, int Line, int Column,
    bool Explicit);
