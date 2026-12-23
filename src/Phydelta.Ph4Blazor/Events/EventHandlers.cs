using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor.Events;

/// <summary>
/// Browser events that Blazor does not declare and that the components use. With this attribute the Razor compiler
/// accepts <c>@ontransitionend</c>. They are native events, so there is no need to register them in JavaScript (the
/// Blazor event delegation listens for any name); the arguments arrive empty.
/// </summary>
/// <remarks>
/// <para>The name <c>EventHandlers</c> is required: the Razor compiler (.NET 10) only recognizes the attributes
/// <see cref="EventHandlerAttribute"/> of classes with that name (such as
/// <see cref="Microsoft.AspNetCore.Components.Web.EventHandlers"/>), and only if their namespace is imported
/// with <c>@using</c>. With another name it compiles without error or warning, but emits <c>@ontransitionend</c> as a
/// plain HTML attribute and the event never arrives (verified with the generated code; covered by the tests of
/// <see cref="Collapse"/>).</para>
/// <para>To avoid clashing with <see cref="Microsoft.AspNetCore.Components.Web.EventHandlers"/> in applications (which
/// import <c>Microsoft.AspNetCore.Components.Web</c> and <c>Ph4Blazor</c>), it lives in its own namespace,
/// <c>Phydelta.Ph4Blazor.Events</c>, which only the library's <c>_Imports.razor</c> imports. Anyone who wants to use
/// <c>@ontransitionend</c> in their components adds <c>@using Phydelta.Ph4Blazor.Events</c>.</para>
/// <para>It must be public: with <c>internal</c> the Razor compiler ignores it even inside the library (#131).</para>
/// </remarks>
[EventHandler("ontransitionend", typeof(EventArgs), enableStopPropagation: true, enablePreventDefault: true)]
public static class EventHandlers
{
}
