// Module of CodeEditor (Phydelta.Ph4Blazor.Integrations.CodeEditor, issue #68): mounts CodeMirror 6 inside the container
// that Blazor paints (Blazor does not paint children in it, so it does not touch the CodeMirror DOM) and reports the
// changes to .NET with a wait (debounce). The component loads it after its first interactive render; never during
// prerendering or in Static SSR.
//
// CSP: CodeMirror injects its base styles with a <style> (style-mod). With `style-src 'self'` a nonce is needed:
// options.nonce (Nonce parameter) or the one of <meta property="csp-nonce" nonce="…">. See docs/csp.md.

import {
  EditorState, EditorSelection, Compartment, Annotation, Prec, ChangeSet,
  EditorView, keymap, lineNumbers, highlightActiveLineGutter, highlightSpecialChars, drawSelection, dropCursor,
  rectangularSelection, crosshairCursor, highlightActiveLine, placeholder,
  defaultKeymap, history, historyKeymap, indentWithTab, isolateHistory,
  indentOnInput, syntaxHighlighting, bracketMatching, foldKeymap, LanguageSupport,
  autocompletion, completionKeymap, closeBrackets, closeBracketsKeymap, startCompletion, pickedCompletion,
  search, searchKeymap, highlightSelectionMatches,
  lintGutter, lintKeymap, setDiagnostics,
  markdownLanguage, markdownKeymap, yaml, json,
  tags, tagHighlighter,
} from './vendor/codemirror/codemirror.js';

// Changes that come from .NET: they are not sent back to .NET.
const external = Annotation.define();

// Text before the cursor that the autocompletion provider receives (CodeCompletionContext.TextBeforeCursor).
const CONTEXT_LENGTH = 1000;
const MAX_QUERY = 200;

// Versions of the text kept as a possible base for an external Value (#129): .NET uses the last one it has received,
// so a few recent ones are enough (if an older one were requested, the current text is taken as the base).
const MAX_VERSIONS = 16;

// Token classes (tok-*): the package CSS gives the colors with the theme variables, so they follow the active
// theme and dark mode without inline styles.
const highlighter = tagHighlighter([
  { tag: tags.heading, class: 'tok-heading' },
  { tag: tags.emphasis, class: 'tok-emphasis' },
  { tag: tags.strong, class: 'tok-strong' },
  { tag: tags.strikethrough, class: 'tok-strikethrough' },
  { tag: tags.link, class: 'tok-link' },
  { tag: tags.url, class: 'tok-url' },
  { tag: tags.monospace, class: 'tok-monospace' },
  { tag: tags.quote, class: 'tok-quote' },
  { tag: [tags.processingInstruction, tags.contentSeparator], class: 'tok-meta' },
  { tag: tags.keyword, class: 'tok-keyword' },
  { tag: [tags.atom, tags.bool, tags.null], class: 'tok-atom' },
  { tag: tags.number, class: 'tok-number' },
  { tag: [tags.string, tags.special(tags.string)], class: 'tok-string' },
  { tag: [tags.propertyName, tags.definition(tags.propertyName)], class: 'tok-propertyName' },
  { tag: tags.labelName, class: 'tok-labelName' },
  { tag: tags.typeName, class: 'tok-typeName' },
  { tag: tags.variableName, class: 'tok-variableName' },
  { tag: tags.operator, class: 'tok-operator' },
  { tag: tags.punctuation, class: 'tok-punctuation' },
  { tag: tags.comment, class: 'tok-comment' },
  { tag: tags.meta, class: 'tok-meta' },
  { tag: tags.invalid, class: 'tok-invalid' },
]);

const OPENERS = { '[': ']', '(': ')', '{': '}', '<': '>' };

/**
 * Trigger closest to the cursor on the line: returns { trigger, query } or null. The query is the text between the
 * trigger and the cursor; it ends at the closer if the trigger starts with a bracket ("[[" → "]") and at a space
 * otherwise ("#").
 */
export function findTrigger(before, triggers) {
  let best = null;
  for (const trigger of triggers ?? []) {
    if (!trigger) {
      continue;
    }

    const index = before.lastIndexOf(trigger);
    if (index < 0) {
      continue;
    }

    const query = before.slice(index + trigger.length);
    const closer = OPENERS[trigger[0]];
    const valid = query.length <= MAX_QUERY && (closer ? !query.includes(closer) : !/\s/.test(query));
    if (valid && (!best || index > best.index || (index === best.index && trigger.length > best.trigger.length))) {
      best = { index, trigger, query };
    }
  }

  return best && { trigger: best.trigger, query: best.query };
}

/**
 * How many closing characters that already follow the cursor are repeated by the end of the inserted text: when typing "[[" the
 * editor closes it by itself ("[[|]]"), and a suggestion "My note]]" must not leave "My note]]]]".
 */
export function closingOverlap(insert, after) {
  let best = 0;
  for (let k = 1; k <= Math.min(insert.length, after.length); k++) {
    const tail = after.slice(0, k);
    if (!/^[\])}>"'`]+$/.test(tail)) {
      break;
    }

    if (insert.endsWith(tail)) {
      best = k;
    }
  }

  return best;
}

function isHighSurrogate(code) {
  return code >= 0xd800 && code <= 0xdbff;
}

function isLowSurrogate(code) {
  return code >= 0xdc00 && code <= 0xdfff;
}

/**
 * Minimal change that turns `current` into `next` (issue #129): the differing span left after removing the common prefix
 * and suffix, as { from, to, insert } in positions of `current`, or null if they are equal. It does not split surrogate
 * pairs (UTF-16), so a changed emoji is replaced whole.
 */
export function minimalChange(current, next) {
  if (current === next) {
    return null;
  }

  const max = Math.min(current.length, next.length);
  let start = 0;
  while (start < max && current.charCodeAt(start) === next.charCodeAt(start)) {
    start++;
  }

  if (start > 0 && isHighSurrogate(current.charCodeAt(start - 1))) {
    start--;
  }

  // The common suffix cannot overlap the prefix.
  let end = 0;
  const maxEnd = max - start;
  while (end < maxEnd && current.charCodeAt(current.length - 1 - end) === next.charCodeAt(next.length - 1 - end)) {
    end++;
  }

  if (end > 0 && isLowSurrogate(current.charCodeAt(current.length - end))) {
    end--;
  }

  return { from: start, to: current.length - end, insert: next.slice(start, next.length - end) };
}

/** Cursor position inside the inserted text (CodeCompletionItem.CursorOffset): the end by default, within its limits. */
export function completionCursor(insert, offset) {
  return clamp(offset ?? insert.length, 0, insert.length);
}

function applyCompletion(view, completion, insert, cursorOffset, from, to) {
  const after = view.state.sliceDoc(to, to + insert.length);
  const end = to + closingOverlap(insert, after);
  view.dispatch({
    changes: { from, to: end, insert },
    selection: EditorSelection.cursor(from + completionCursor(insert, cursorOffset)),
    scrollIntoView: true,
    userEvent: 'input.complete',
    annotations: pickedCompletion.of(completion),
  });
}

function clamp(value, min, max) {
  return Math.min(Math.max(value, min), max);
}

/** .NET diagnostic (line and column from 1) → @codemirror/lint diagnostic (positions). */
export function toLintDiagnostic(doc, d, wordAt) {
  const line = doc.line(clamp(d.line | 0 || 1, 1, doc.lines));
  const from = line.from + clamp((d.column | 0 || 1) - 1, 0, line.length);
  let to;
  if (d.endLine) {
    const end = doc.line(clamp(d.endLine | 0, 1, doc.lines));
    to = end.from + clamp((d.endColumn ? d.endColumn | 0 : end.length + 1) - 1, 0, end.length);
  } else {
    // No end: the word that starts at the column or, if there is none, one character.
    const word = wordAt?.(from);
    to = word && word.from <= from && word.to > from ? word.to : Math.min(line.to, from + 1);
  }

  return {
    from,
    to: Math.max(from, to),
    severity: ['error', 'warning', 'info', 'hint'].includes(d.severity) ? d.severity : 'error',
    message: d.message ?? '',
    source: d.source || undefined,
  };
}

function detectNonce(explicit) {
  if (explicit) {
    return explicit;
  }

  // Convention of Vite and other tools: <meta property="csp-nonce" nonce="…">. The browser hides the nonce attribute,
  // but the property is still available to scripts.
  const meta = document.querySelector('meta[property="csp-nonce"]');
  return meta ? (meta.nonce || meta.getAttribute('nonce') || '') : '';
}

class CodeEditorHandle {
  constructor(host, dotnet, options) {
    this.host = host;
    this.dotnet = dotnet;
    this.options = { ...options };
    this.timer = 0;
    this.pending = false;
    this.completionId = 0;
    this.disposed = false;
    // Versions of the text that .NET can take as the base of an external Value (#129): those the editor sends to it
    // (positive, in order) and those .NET sets (.NET numbers them, negative). The initial one is 0.
    this.versions = new Map();
    this.sentVersion = 0;

    this.language = new Compartment();
    this.editable = new Compartment();
    this.gutters = new Compartment();
    this.wrapping = new Compartment();
    this.placeholderText = new Compartment();
    this.attributes = new Compartment();
    this.dark = new Compartment();
    this.phrases = new Compartment();
    this.tabKeys = new Compartment();

    const nonce = detectNonce(options.nonce);
    const state = EditorState.create({
      doc: options.value ?? '',
      extensions: [
        nonce ? EditorView.cspNonce.of(nonce) : [],
        this.phrases.of(EditorState.phrases.of(options.phrases ?? {})),
        this.gutters.of(this.gutterExtensions(options)),
        highlightSpecialChars(),
        history(),
        drawSelection(),
        dropCursor(),
        EditorState.allowMultipleSelections.of(true),
        indentOnInput(),
        syntaxHighlighting(highlighter),
        bracketMatching(),
        closeBrackets(),
        autocompletion({ override: [context => this.complete(context)], activateOnTyping: true, icons: false }),
        rectangularSelection(),
        crosshairCursor(),
        highlightActiveLine(),
        highlightSelectionMatches(),
        search({ top: true }),
        this.tabKeys.of(options.tabIndents ? keymap.of([indentWithTab]) : []),
        keymap.of([
          ...closeBracketsKeymap,
          ...defaultKeymap,
          ...searchKeymap,
          ...historyKeymap,
          ...foldKeymap,
          ...completionKeymap,
          ...lintKeymap,
        ]),
        this.language.of(this.languageExtensions(options.language)),
        this.editable.of(this.editableExtensions(options.readOnly)),
        this.wrapping.of(options.lineWrapping ? EditorView.lineWrapping : []),
        this.placeholderText.of(options.placeholder ? placeholder(options.placeholder) : []),
        this.attributes.of(EditorView.contentAttributes.of(this.contentAttributes(options))),
        this.dark.of(EditorView.darkTheme.of(!!options.dark)),
        EditorView.updateListener.of(update => this.onUpdate(update)),
      ],
    });

    this.view = new EditorView({ state, parent: host });
    this.versions.set(0, this.view.state.doc.toString());
    if (options.diagnostics?.length) {
      this.setDiagnostics(options.diagnostics);
    }

    // The label of a FormField points (for) to the container, which is not focusable: a click on it focuses the editor.
    this.onLabelClick = event => {
      const label = event.target.closest?.('label[for]');
      if (label && host.id && label.htmlFor === host.id) {
        event.preventDefault();
        this.view.focus();
      }
    };
    document.addEventListener('click', this.onLabelClick);
  }

  gutterExtensions(o) {
    return o.lineNumbers ? [lineNumbers(), highlightActiveLineGutter(), lintGutter()] : [];
  }

  languageExtensions(language) {
    switch (language) {
      case 'markdown':
        // Markdown with GFM (tables, strikethrough, task lists) and list and quote continuation with Enter.
        return [new LanguageSupport(markdownLanguage), Prec.high(keymap.of(markdownKeymap))];
      case 'yaml':
        return yaml();
      case 'json':
        return json();
      default:
        return [];
    }
  }

  editableExtensions(readOnly) {
    return [EditorState.readOnly.of(!!readOnly)];
  }

  contentAttributes(o) {
    const attributes = { 'aria-multiline': 'true', spellcheck: 'false' };
    if (o.ariaLabel) {
      attributes['aria-label'] = o.ariaLabel;
    }

    if (o.ariaDescribedBy) {
      attributes['aria-describedby'] = o.ariaDescribedBy;
    }

    if (o.invalid) {
      attributes['aria-invalid'] = 'true';
    }

    if (o.readOnly) {
      attributes['aria-readonly'] = 'true';
    }

    return attributes;
  }

  onUpdate(update) {
    if (update.docChanged && !update.transactions.some(t => t.annotation(external))) {
      this.pending = true;
      clearTimeout(this.timer);
      const delay = this.options.debounce | 0;
      if (delay <= 0) {
        this.flush();
      } else {
        this.timer = setTimeout(() => this.flush(), delay);
      }
    }

    // Leaving the editor does not wait: the value arrives before the user submits the form.
    if (update.focusChanged && !update.view.hasFocus) {
      this.flush();
    }
  }

  /** Sends the pending text to .NET, if there is any. */
  flush() {
    clearTimeout(this.timer);
    if (!this.pending || this.disposed) {
      return Promise.resolve();
    }

    this.pending = false;
    const text = this.view.state.doc.toString();
    const version = ++this.sentVersion;
    this.remember(version, text);
    return this.dotnet.invokeMethodAsync('OnEditorChanged', text, version).catch(() => { });
  }

  remember(version, text) {
    this.versions.set(version, text);
    if (this.versions.size > MAX_VERSIONS) {
      this.versions.delete(this.versions.keys().next().value);
    }
  }

  async complete(context) {
    const o = this.options;
    if (!o.completion) {
      return null;
    }

    const line = context.state.doc.lineAt(context.pos);
    const before = line.text.slice(0, context.pos - line.from);
    let trigger = null;
    let query;
    const found = findTrigger(before, o.triggers);
    if (found) {
      ({ trigger, query } = found);
    } else {
      // No trigger: the word before the cursor, only if no triggers are configured or with Ctrl+Space.
      const word = context.matchBefore(/[\p{L}\p{N}_-]+$/u);
      if (!context.explicit && ((o.triggers?.length ?? 0) > 0 || !word)) {
        return null;
      }

      query = word ? word.text : '';
    }

    const id = ++this.completionId;
    let items;
    try {
      items = await this.dotnet.invokeMethodAsync('OnCompletionRequested',
        context.state.sliceDoc(Math.max(0, context.pos - CONTEXT_LENGTH), context.pos),
        trigger, query, line.number, context.pos - line.from + 1, !!context.explicit);
    } catch {
      return null;
    }

    if (context.aborted || id !== this.completionId || !items || items.length === 0) {
      return null;
    }

    return {
      from: context.pos - query.length,
      options: items.map(i => ({
        label: i.label,
        detail: i.detail || undefined,
        info: i.info || undefined,
        type: i.type || undefined,
        apply: (view, completion, from, to) =>
          applyCompletion(view, completion, i.insertText ?? i.label, i.cursorOffset, from, to),
      })),
      // The provider already filters by the query: CodeMirror asks again on each keystroke.
      filter: false,
    };
  }

  // ----- API for .NET -----

  /**
   * New Value from .NET (#129). `base` is the version of the text on which .NET computed it and `version` the one
   * .NET gives it. Only the span that differs from the base is applied, transferred over what the user has typed
   * since then (not yet sent or in transit): nothing typed is lost. CodeMirror maps the selection, the scroll and the
   * diagnostics through the change, and the change is a step of its own in the history (Ctrl+Z undoes it without
   * touching what was typed before or after).
   */
  setValue(text, base, version) {
    // With the line breaks of the document (CodeMirror converts them all to LF), to compare texts.
    text = this.view.state.toText(text ?? '').toString();
    const doc = this.view.state.doc.toString();
    const baseText = this.versions.get(base) ?? doc;
    // .NET will no longer use the versions before `base` as a base.
    if (this.versions.has(base)) {
      for (const key of this.versions.keys()) {
        if (key === base) {
          break;
        }

        this.versions.delete(key);
      }
    }

    if (version !== undefined && version !== null) {
      this.remember(version, text);
    }

    const change = minimalChange(baseText, text);
    if (change) {
      let changes = ChangeSet.of(change, baseText.length);
      const local = minimalChange(baseText, doc);
      if (local) {
        changes = changes.map(ChangeSet.of(local, baseText.length));
      }

      this.view.dispatch({
        changes,
        annotations: [external.of(true), isolateHistory.of('full')],
      });
    }

    // If there is user text that .NET does not have (typed before this value arrived), it is sent right away.
    clearTimeout(this.timer);
    this.pending = this.view.state.doc.toString() !== text;
    if (this.pending) {
      this.flush();
    }
  }

  setOptions(options) {
    const old = this.options;
    this.options = { ...old, ...options };
    const o = this.options;
    const effects = [];
    if (o.language !== old.language) {
      effects.push(this.language.reconfigure(this.languageExtensions(o.language)));
    }

    if (o.readOnly !== old.readOnly) {
      effects.push(this.editable.reconfigure(this.editableExtensions(o.readOnly)));
    }

    if (o.lineNumbers !== old.lineNumbers) {
      effects.push(this.gutters.reconfigure(this.gutterExtensions(o)));
    }

    if (o.lineWrapping !== old.lineWrapping) {
      effects.push(this.wrapping.reconfigure(o.lineWrapping ? EditorView.lineWrapping : []));
    }

    if (o.placeholder !== old.placeholder) {
      effects.push(this.placeholderText.reconfigure(o.placeholder ? placeholder(o.placeholder) : []));
    }

    if (o.tabIndents !== old.tabIndents) {
      effects.push(this.tabKeys.reconfigure(o.tabIndents ? keymap.of([indentWithTab]) : []));
    }

    if (o.ariaLabel !== old.ariaLabel || o.ariaDescribedBy !== old.ariaDescribedBy || o.invalid !== old.invalid
      || o.readOnly !== old.readOnly) {
      effects.push(this.attributes.reconfigure(EditorView.contentAttributes.of(this.contentAttributes(o))));
    }

    if (o.phrases !== old.phrases && options.phrases) {
      effects.push(this.phrases.reconfigure(EditorState.phrases.of(o.phrases)));
    }

    if (effects.length > 0) {
      this.view.dispatch({ effects });
    }
  }

  setDark(dark) {
    this.view.dispatch({ effects: this.dark.reconfigure(EditorView.darkTheme.of(!!dark)) });
  }

  setDiagnostics(list) {
    const state = this.view.state;
    const diagnostics = (list ?? []).map(d => toLintDiagnostic(state.doc, d, pos => state.wordAt(pos)));
    this.view.dispatch(setDiagnostics(state, diagnostics));
  }

  insert(text) {
    const state = this.view.state;
    this.view.dispatch(state.replaceSelection(text ?? ''), { scrollIntoView: true, userEvent: 'input' });
    this.view.focus();
  }

  wrap(before, after) {
    before ??= '';
    after ??= '';
    const state = this.view.state;
    const transaction = state.changeByRange(range => ({
      changes: [{ from: range.from, insert: before }, { from: range.to, insert: after }],
      // Without a selection, the cursor stays between the two marks; with a selection, the text stays selected.
      range: EditorSelection.range(range.from + before.length, range.to + before.length),
    }));
    this.view.dispatch(transaction, { scrollIntoView: true, userEvent: 'input' });
    this.view.focus();
  }

  goToLine(lineNumber, column) {
    const doc = this.view.state.doc;
    const line = doc.line(clamp(lineNumber | 0 || 1, 1, doc.lines));
    const pos = line.from + clamp((column | 0 || 1) - 1, 0, line.length);
    this.view.dispatch({
      selection: EditorSelection.cursor(pos),
      effects: EditorView.scrollIntoView(pos, { y: 'center' }),
    });
    this.view.focus();
  }

  focus() {
    this.view.focus();
  }

  startCompletion() {
    this.view.focus();
    startCompletion(this.view);
  }

  getValue() {
    return this.view.state.doc.toString();
  }

  dispose() {
    if (this.disposed) {
      return;
    }

    // The pending text is not sent: the component no longer exists.
    this.disposed = true;
    clearTimeout(this.timer);
    document.removeEventListener('click', this.onLabelClick);
    this.view.destroy();
  }
}

/** Creates the editor inside host. Returns the object that .NET handles (setValue, setOptions, insert…). */
export function create(host, dotnet, options) {
  return new CodeEditorHandle(host, dotnet, options ?? {});
}
