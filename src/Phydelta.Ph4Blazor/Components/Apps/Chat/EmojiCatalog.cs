namespace Phydelta.Ph4Blazor;

/// <summary>A category of an <see cref="EmojiPicker"/>: a key, its title and its emojis.</summary>
/// <param name="Key">Stable key (also part of the <c>id</c> of its title). The keys of <see cref="EmojiCatalog"/> get a localized title.</param>
/// <param name="Emojis">Emojis of the category, in order.</param>
/// <param name="Title">Visible title. Without it, the localized one of the key (or the key itself).</param>
public sealed record EmojiCategory(string Key, IReadOnlyList<string> Emojis, string? Title = null);

/// <summary>The emojis that an <see cref="EmojiPicker"/> offers by default: a short selection of the most used ones.</summary>
public static class EmojiCatalog
{
    /// <summary>Key of the category of faces.</summary>
    public const string Smileys = "smileys";

    /// <summary>Key of the category of hands and people.</summary>
    public const string Gestures = "gestures";

    /// <summary>Key of the category of animals and nature.</summary>
    public const string Animals = "animals";

    /// <summary>Key of the category of food and drink.</summary>
    public const string Food = "food";

    /// <summary>Key of the category of activities.</summary>
    public const string Activities = "activities";

    /// <summary>Key of the category of travel and places.</summary>
    public const string Travel = "travel";

    /// <summary>Key of the category of objects.</summary>
    public const string Objects = "objects";

    /// <summary>Key of the category of symbols.</summary>
    public const string Symbols = "symbols";

    /// <summary>The default categories, in order.</summary>
    public static IReadOnlyList<EmojiCategory> Default { get; } =
    [
        new(Smileys, Split("😀 😃 😄 😁 😆 😅 😂 🤣 😊 😇 🙂 😉 😍 🥰 😘 😋 😜 🤪 🤔 🤨 😐 😏 😴 😎 🤓 🥳 😮 😢 😭 😡")),
        new(Gestures, Split("👍 👎 👌 ✌️ 🤞 🤝 👏 🙌 🙏 👋 💪 👀 🤷 🙋 🤦 🙈")),
        new(Animals, Split("🐶 🐱 🐭 🐰 🦊 🐻 🐼 🐨 🐯 🦁 🐸 🐵 🐔 🐧 🦋 🌸 🌻 🌲 🌈 ☀️ ⭐ 🔥 ❄️ 🌊")),
        new(Food, Split("🍏 🍎 🍊 🍋 🍌 🍉 🍇 🍓 🍒 🍑 🍍 🥑 🍕 🍔 🍟 🌮 🍣 🍰 🍪 🍫 ☕ 🍵 🍺 🍷")),
        new(Activities, Split("⚽ 🏀 🏈 ⚾ 🎾 🏐 🏓 🎯 🎮 🎲 🎨 🎬 🎤 🎧 🎸 🏆 🥇 🎉 🎁 🎈")),
        new(Travel, Split("🚗 🚕 🚌 🚲 🚀 ✈️ 🚢 🏠 🏢 🏖️ 🏔️ 🗺️ 🌍 🗽 🎡 ⛺")),
        new(Objects, Split("💻 📱 ⌚ 📷 💡 📚 📝 ✏️ 📎 📌 📅 📊 💼 🔒 🔑 🔔 💰 🛒 ✉️ 📦")),
        new(Symbols, Split("❤️ 🧡 💛 💚 💙 💜 🖤 💔 💯 ✅ ❌ ⚠️ ❓ ❗ ➕ ➖ ✔️ 🔴 🟢 🔵")),
    ];

    private static string[] Split(string emojis) => emojis.Split(' ', StringSplitOptions.RemoveEmptyEntries);
}
