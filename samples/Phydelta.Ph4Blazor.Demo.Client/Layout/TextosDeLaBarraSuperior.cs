namespace Phydelta.Ph4Blazor.Demo.Client.Layout;

/// <summary>
/// Shared resources of the sample data of the top bar (<see cref="DemoBarraSuperior"/>):
/// <c>TextosDeLaBarraSuperior.resx</c> (English) and <c>.es.resx</c>. It is used as <c>IStringLocalizer&lt;TextosDeLaBarraSuperior&gt;</c>
/// (ADR-018): <see cref="DemoBarraSuperior"/> is static and cannot be a type argument.
/// </summary>
public sealed class TextosDeLaBarraSuperior
{
    private TextosDeLaBarraSuperior()
    {
    }
}
