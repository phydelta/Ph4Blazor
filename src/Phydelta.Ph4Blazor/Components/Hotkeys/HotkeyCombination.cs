using System.Text;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Key combination of a shortcut: modifiers and a key, such as <c>"Mod+K"</c>, <c>"Ctrl+Shift+S"</c>, <c>"?"</c>
/// or <c>"Escape"</c>. <see cref="Mod"/> is <c>Cmd</c> (⌘) on Mac and <c>Ctrl</c> on the rest.
/// </summary>
/// <param name="Key">
/// Key normalized like the browser's <c>KeyboardEvent.key</c>, in lowercase: <c>"k"</c>, <c>"?"</c>,
/// <c>"escape"</c>, <c>"arrowup"</c>, <c>"f2"</c>, <c>" "</c> (space).
/// </param>
/// <param name="Ctrl">Control.</param>
/// <param name="Alt">Alt (Option on Mac).</param>
/// <param name="Shift">Shift. For single-character keys that are neither letters nor digits (<c>?</c>, <c>/</c>), it is not
/// checked unless specified: depending on the keyboard layout, it may or may not be needed to type them.</param>
/// <param name="Meta">Cmd on Mac, Windows on PC.</param>
/// <param name="Mod">Cmd on Mac and Ctrl on the rest.</param>
public sealed record HotkeyCombination(
    string Key,
    bool Ctrl = false,
    bool Alt = false,
    bool Shift = false,
    bool Meta = false,
    bool Mod = false)
{
    private static readonly Dictionary<string, string> KeyAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["esc"] = "escape",
        ["space"] = " ",
        ["spacebar"] = " ",
        ["up"] = "arrowup",
        ["down"] = "arrowdown",
        ["left"] = "arrowleft",
        ["right"] = "arrowright",
        ["del"] = "delete",
        ["ins"] = "insert",
        ["return"] = "enter",
        ["plus"] = "+",
        ["pgup"] = "pageup",
        ["pgdn"] = "pagedown",
    };

    private static readonly Dictionary<string, string> KeyLabels = new(StringComparer.Ordinal)
    {
        ["escape"] = "Esc",
        [" "] = "Space",
        ["arrowup"] = "↑",
        ["arrowdown"] = "↓",
        ["arrowleft"] = "←",
        ["arrowright"] = "→",
        ["pageup"] = "PgUp",
        ["pagedown"] = "PgDn",
        ["delete"] = "Del",
        ["+"] = "+",
    };

    private static readonly Dictionary<string, string> MacKeyLabels = new(StringComparer.Ordinal)
    {
        ["enter"] = "↩",
        ["backspace"] = "⌫",
        ["delete"] = "⌦",
        ["tab"] = "⇥",
        ["escape"] = "⎋",
    };

    /// <summary>
    /// Reads a combination: modifiers (<c>Mod</c>, <c>Ctrl</c>/<c>Control</c>, <c>Alt</c>/<c>Option</c>,
    /// <c>Shift</c>, <c>Meta</c>/<c>Cmd</c>/<c>Command</c>/<c>Win</c>) and a key separated by <c>+</c>, case-insensitive.
    /// The <c>+</c> key is written <c>"Ctrl++"</c> or <c>"Ctrl+Plus"</c>.
    /// </summary>
    /// <exception cref="FormatException">If it is not a valid combination.</exception>
    public static HotkeyCombination Parse(string text) =>
        TryParse(text, out var combinacion)
            ? combinacion
            : throw new FormatException($"'{text}' is not a valid key combination (examples: \"Mod+K\", \"Ctrl+Shift+S\", \"?\").");

    /// <summary>Like <see cref="Parse"/>, without exceptions.</summary>
    public static bool TryParse(string? text, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out HotkeyCombination? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var valor = text.Trim();
        string tecla;
        string modificadores;
        if (valor == "+")
        {
            tecla = "+";
            modificadores = "";
        }
        else if (valor.EndsWith("++", StringComparison.Ordinal))
        {
            tecla = "+";
            modificadores = valor[..^2];
        }
        else
        {
            var ultimo = valor.LastIndexOf('+');
            tecla = valor[(ultimo + 1)..].Trim();
            modificadores = ultimo < 0 ? "" : valor[..ultimo];
        }

        if (tecla.Length == 0)
        {
            return false;
        }

        bool ctrl = false, alt = false, shift = false, meta = false, mod = false;
        foreach (var parte in modificadores.Split('+', StringSplitOptions.TrimEntries))
        {
            if (parte.Length == 0 && modificadores.Length == 0)
            {
                continue;
            }

            switch (parte.ToLowerInvariant())
            {
                case "mod":
                    mod = true;
                    break;
                case "ctrl" or "control":
                    ctrl = true;
                    break;
                case "alt" or "option" or "opt":
                    alt = true;
                    break;
                case "shift":
                    shift = true;
                    break;
                case "meta" or "cmd" or "command" or "win" or "super":
                    meta = true;
                    break;
                default:
                    return false;
            }
        }

        var normalizada = KeyAliases.TryGetValue(tecla, out var alias) ? alias : tecla.ToLowerInvariant();
        result = new HotkeyCombination(normalizada, ctrl, alt, shift, meta, mod);
        return true;
    }

    /// <summary>Whether the key is a letter or a digit (for those, <see cref="Shift"/> is always checked).</summary>
    internal bool IsLetterOrDigit => Key.Length == 1 && char.IsAsciiLetterOrDigit(Key[0]);

    /// <summary>
    /// Key labels for display, in the usual order of each system: on Mac with symbols
    /// (<c>⌃ ⌥ ⇧ ⌘ K</c>) and elsewhere with names (<c>Ctrl Alt Shift K</c>).
    /// </summary>
    /// <param name="mac">Whether they are shown as on Mac.</param>
    public IReadOnlyList<string> GetKeyLabels(bool mac)
    {
        var etiquetas = new List<string>(5);
        var ctrl = Ctrl || (Mod && !mac);
        var meta = Meta || (Mod && mac);
        if (mac)
        {
            AddIf(etiquetas, ctrl, "⌃");
            AddIf(etiquetas, Alt, "⌥");
            AddIf(etiquetas, Shift, "⇧");
            AddIf(etiquetas, meta, "⌘");
        }
        else
        {
            AddIf(etiquetas, ctrl, "Ctrl");
            AddIf(etiquetas, Alt, "Alt");
            AddIf(etiquetas, Shift, "Shift");
            AddIf(etiquetas, meta, "Win");
        }

        etiquetas.Add(KeyLabel(mac));
        return etiquetas;
    }

    /// <summary>Display text: <c>"Ctrl+K"</c> or, on Mac, <c>"⌘K"</c>.</summary>
    public string ToDisplayString(bool mac) => string.Join(mac ? "" : "+", GetKeyLabels(mac));

    /// <summary>Canonical form, which <see cref="Parse"/> reads back: <c>"Mod+Shift+K"</c>.</summary>
    public override string ToString()
    {
        var sb = new StringBuilder();
        Append(sb, Mod, "Mod");
        Append(sb, Ctrl, "Ctrl");
        Append(sb, Alt, "Alt");
        Append(sb, Shift, "Shift");
        Append(sb, Meta, "Meta");
        sb.Append(Key switch
        {
            " " => "Space",
            "+" => "Plus",
            { Length: 1 } => Key.ToUpperInvariant(),
            _ => string.Concat(Key[..1].ToUpperInvariant(), Key[1..]),
        });
        return sb.ToString();
    }

    private string KeyLabel(bool mac)
    {
        if (mac && MacKeyLabels.TryGetValue(Key, out var simbolo))
        {
            return simbolo;
        }

        if (KeyLabels.TryGetValue(Key, out var etiqueta))
        {
            return etiqueta;
        }

        return Key.Length == 1
            ? Key.ToUpperInvariant()
            : string.Concat(Key[..1].ToUpperInvariant(), Key[1..]);
    }

    private static void AddIf(List<string> labels, bool when, string label)
    {
        if (when)
        {
            labels.Add(label);
        }
    }

    private static void Append(StringBuilder sb, bool when, string text)
    {
        if (when)
        {
            sb.Append(text).Append('+');
        }
    }

    internal Dictionary<string, object?> ToJs() => new()
    {
        ["key"] = Key,
        ["ctrl"] = Ctrl,
        ["alt"] = Alt,
        ["shift"] = Shift,
        ["meta"] = Meta,
        ["mod"] = Mod,
        ["strictShift"] = Shift || IsLetterOrDigit || Key.Length > 1,
    };
}
