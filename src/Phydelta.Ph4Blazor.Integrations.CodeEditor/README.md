# Phydelta.Ph4Blazor.Integrations.CodeEditor

Optional integration of `Phydelta.Ph4Blazor` with **CodeMirror 6** (MIT): `CodeEditor`, a plain-text editor with
syntax highlighting for applications that edit Markdown, YAML, JSON or text without WYSIWYG. CodeMirror ships **inside
the package** (a single ESM module, no CDN) and the `Phydelta.Ph4Blazor` package doesn't depend on it.

```sh
dotnet add package Phydelta.Ph4Blazor.Integrations.CodeEditor
```

```razor
@* _Imports.razor *@
@using Phydelta.Ph4Blazor.Integrations.CodeEditor
```

Nothing needs to be registered: the styles are in the package's isolated CSS, which the application already links via
`{App}.styles.css`, and take their colors from the active theme's variables (light or dark).

## Usage

```razor
<FormField Label="Note">
  <CodeEditor @ref="editor" @bind-Value="note.Text" Language="CodeEditorLanguage.Markdown" LineWrapping="true"
              CompletionTriggers="@(["[[", "[@", "#"])" CompletionProvider="SuggestAsync" Diagnostics="errors" />
</FormField>
<Button OnClick="@(() => editor.WrapSelectionAsync("**", "**"))">Bold</Button>

@code {
    CodeEditor editor = default!;
    IReadOnlyList<CodeDiagnostic> errors = [new(4, 1, "Missing ':'.") { EndLine = 4 }];

    async Task<IEnumerable<CodeCompletionItem>> SuggestAsync(CodeCompletionContext c, CancellationToken ct) =>
        c.Trigger == "[["
            ? (await notes.SearchAsync(c.Query, ct)).Select(n => new CodeCompletionItem(n.Title)
                { Detail = n.Folder, InsertText = n.Title + "]]" })
            : [];
}
```

| Parameter | What it does |
|---|---|
| `@bind-Value` | The text. Reaches `ValueChanged` after `Debounce` (300 ms by default; `TimeSpan.Zero` = on every change) without typing, and always on leaving the editor. A new `Value` set from outside is applied as a minimal change (only the range that differs), so the cursor, selection and scroll position are kept and Ctrl+Z undoes just that change. Text the user typed that had not yet reached `ValueChanged` is kept and merged with the external change. Inside an `EditForm` it notifies the `EditContext` and renders the theme's validation styling. |
| `Language` | `PlainText`, `Markdown` (with GFM; Enter continues lists and quotes), `Yaml`, `Json`. |
| `ReadOnly`, `ShowLineNumbers` (on), `LineWrapping`, `Placeholder`, `TabIndents` | Editor behavior. |
| `CompletionProvider`, `CompletionTriggers` | Autocompletion from C#: receives a `CodeCompletionContext` (`TextBeforeCursor`, `Trigger`, `Query`, `Line`, `Column`, `Explicit`) and a `CancellationToken` (canceled if another request arrives) and returns already filtered `CodeCompletionItem`s (`Label`, `Detail`, `InsertText`, `CursorOffset`, `Info`, `Type`). `CursorOffset` places the cursor inside the inserted text instead of at its end: `InsertText = "my-note]]"` with `CursorOffset = 7` leaves `[[my-note|]]`, ready to type a `#section`. With triggers, the query is the text typed after the last trigger on the line (it ends at the closing bracket if it starts with a bracket, at a space otherwise); without them, the word being typed. Ctrl+Space always requests suggestions. |
| `Diagnostics` | `CodeDiagnostic` (1-based line and column, message, `CodeDiagnosticSeverity`, `EndLine`/`EndColumn`, `Source`): gutter marker and underline. |
| `AriaLabel` | Accessible name (defaults to the `FormField` label). |
| `Rows` | Lines of the Static SSR `<textarea>`. |
| `Nonce` | CSP nonce for CodeMirror's styles (see below). |

Commands: `InsertAsync(text)`, `WrapSelectionAsync(before, after)`, `GoToLineAsync(line, column)`, `FocusAsync()` and
`StartCompletionAsync()`; `IsReady` indicates whether the editor is mounted. Height: `--p4b-code-editor-min-height` (10rem) and
`--p4b-code-editor-max-height` (32rem); more `--p4b-code-editor-*` variables in `CodeEditor.razor.css`.

## Keyboard and accessibility

The editable area is a `contenteditable` with `role="textbox"`, `aria-multiline`, a name, `aria-describedby` (help and
errors from the `FormField`) and `aria-invalid`/`aria-readonly`. **Tab leaves the editor** unless `TabIndents="true"`; even
then, Esc followed by Tab, or Ctrl+M (Shift+Alt+M on macOS), restores Tab's default behavior. On macOS, Cmd instead of Ctrl.

| Shortcut | Action |
|---|---|
| Ctrl+Space | Request suggestions (↑/↓, Enter to accept, Esc to close) |
| Ctrl+F · F3 / Shift+F3 | Find and replace · next / previous match |
| Ctrl+Alt+G | Go to line |
| F8 · Ctrl+Shift+M | Next diagnostic · diagnostics panel |
| Ctrl+Z / Ctrl+Y | Undo / redo |
| Ctrl+[ / Ctrl+] | Decrease / increase indentation |
| Ctrl+/ | Comment the line (YAML) |
| Alt+↑ / Alt+↓ | Move the line |
| Ctrl+D | Select the next match |
| Esc, Tab · Ctrl+M | Leave with Tab when Tab indents · toggle that mode |

CodeMirror's texts (search, go to line, diagnostics…) are translated using the library's texts
(`Ph4TextKeys.CodeEditor*`, Spanish and English).

## Render modes

With interactivity (Server, WebAssembly, Auto) the module is loaded after the first interactive render; during prerendering
the same container is rendered, empty. In **Static SSR** there is no JavaScript: a `<textarea>` is rendered with the `name` of
`@bind-Value`, which is submitted with the form (no highlighting, suggestions or diagnostics).

## CSP

`CodeEditor.razor.js` and `vendor/codemirror/codemirror.js` are same-origin files (`script-src 'self'`) and don't use
`eval`. CodeMirror injects its base styles with a `<style>` element: with `style-src 'self'` without `'unsafe-inline'`, add the
request's nonce to `style-src` and expose it in the page's head:

```razor
@* App.razor *@
<meta property="csp-nonce" nonce="@Nonce" />
```

(or pass it in the `Nonce` parameter). Details in the repository's `docs/csp.md`.

## Updating CodeMirror

`node scripts/actualizar-codemirror.mjs` (versions pinned in the script) regenerates the bundle and `LICENSE.txt`.
License notices in `THIRD-PARTY-NOTICES.md`.
