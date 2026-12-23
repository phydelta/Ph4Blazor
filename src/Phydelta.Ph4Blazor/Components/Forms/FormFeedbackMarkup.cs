using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Common markup for validation messages: a single element (can be linked with <c>aria-describedby</c>).</summary>
internal static class FormFeedbackMarkup
{
        /// <summary>
        /// <c>&lt;div id class&gt;</c> with the messages separated by <c>&lt;br&gt;</c>, or nothing if there are no messages.
        /// </summary>
    public static RenderFragment Messages(string? id, string? cssClass, IReadOnlyList<string> messages,
        IReadOnlyDictionary<string, object>? attributes = null, string? style = null) => builder =>
    {
        if (messages.Count == 0)
        {
            return;
        }

        builder.OpenElement(0, "div");
        builder.AddMultipleAttributes(1, attributes);
        builder.AddAttribute(2, "id", id);
        builder.AddAttribute(3, "class", cssClass);
        builder.AddAttribute(4, "style", style);
        for (var i = 0; i < messages.Count; i++)
        {
            if (i > 0)
            {
                builder.AddMarkupContent(5, "<br />");
            }

            builder.AddContent(6, messages[i]);
        }

        builder.CloseElement();
    };
}
