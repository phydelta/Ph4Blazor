using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Tests.Components;

namespace Phydelta.Ph4Blazor.Tests.Localization;

/// <summary>
/// Internal texts of SortableList and SortableHandle (#33) in Spanish and English: instructions, role description,
/// handle name and keyboard notices, also inside a <see cref="Ph4Culture"/>.
/// </summary>
public class SortableTextsTests : Ph4BlazorTestContext
{
    private void ConfigurarJs()
    {
        var modulo = JSInterop.SetupModule(SortableList<string>.ModulePath);
        var handle = modulo.SetupModule(SortableList<string>.CreateFunction, _ => true);
        handle.SetupVoid(SortableList<string>.FocusFunction, _ => true).SetVoidResult();
        handle.SetupVoid(SortableList<string>.DisposeFunction).SetVoidResult();
    }

    [Theory]
    [InlineData("es-ES", "elemento ordenable", "Arrastrar para reordenar", "Pulsa Espacio para mover el elemento.")]
    [InlineData("en-US", "sortable item", "Drag to reorder", "Press Space to pick up the item.")]
    public void Prerender_WithoutTexts_UsesCultureTexts(string cultura, string rol, string asa, string instrucciones)
    {
        using var _ = new CulturaDePrueba(cultura);
        UsarPrerender();

        var cut = Render<SortableDePrueba>(p => p
            .SetAssignedRenderMode(RenderMode.InteractiveServer)
            .Add(c => c.ConB, false));
        var conAsa = Render<SortableDePrueba>(p => p
            .SetAssignedRenderMode(RenderMode.InteractiveServer)
            .Add(c => c.ConB, false)
            .Add(c => c.Handle, true)
            .Add(c => c.ConAsa, true));

        cut.Find("[role=listitem]").ShouldHaveAria("roledescription", rol);
        Assert.StartsWith(instrucciones, cut.Find("[data-prueba=a] + div").TextContent, StringComparison.Ordinal);
        conAsa.Find("button").ShouldHaveAria("label", asa);
    }

    [Theory]
    [InlineData("es-ES", "Elemento seleccionado para mover. Posición 1 de 3.", "Elemento: posición 2 de 3.", "Elemento soltado en la posición 2 de 3.")]
    [InlineData("en-US", "Item picked up. Position 1 of 3.", "Item: position 2 of 3.", "Item dropped at position 2 of 3.")]
    public async Task Keyboard_Announcements_InCultureLanguage(string cultura, string cogido, string movido, string soltado)
    {
        using var _ = new CulturaDePrueba(cultura);
        ConfigurarJs();
        var cut = Render<SortableDePrueba>(p => p.Add(c => c.ConB, false));
        var lista = cut.Instance.ListaA;
        string Aviso() => cut.Find("[aria-live]").TextContent;

        await lista.OnItemKeyDown(0, " ", rtl: false);
        Assert.Equal(cogido, Aviso());
        await lista.OnItemKeyDown(0, "ArrowDown", rtl: false);
        Assert.Equal(movido, Aviso());
        await lista.OnItemKeyDown(1, " ", rtl: false);
        Assert.Equal(soltado, Aviso());
    }

    [Theory]
    [InlineData("es-ES", "Movimiento cancelado: Elemento vuelve a la posición 1 de 3.")]
    [InlineData("en-US", "Move cancelled: Item returns to position 1 of 3.")]
    public async Task Keyboard_Cancel_AnnouncesInCultureLanguage(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);
        ConfigurarJs();
        var cut = Render<SortableDePrueba>(p => p.Add(c => c.ConB, false));

        await cut.Instance.ListaA.OnItemKeyDown(0, " ", rtl: false);
        await cut.Instance.ListaA.OnItemKeyDown(0, "Escape", rtl: false);

        Assert.Equal(esperado, cut.Find("[aria-live]").TextContent);
    }

    [Fact]
    public async Task Keyboard_OtherListWithoutLabel_UsesLocalizedName()
    {
        using var _ = new CulturaDePrueba("en-US");
        ConfigurarJs();
        var cut = Render<SortableDePrueba>(p => p.Add(c => c.LabelA, null));
        var b = cut.Instance.ListaB!;

        await b.OnItemKeyDown(0, " ", rtl: false);
        await b.OnItemKeyDown(0, "ArrowLeft", rtl: false);

        Assert.Equal("Item: list 1, position 1 of 4.", cut.Find("[data-prueba=a] ~ [aria-live]").TextContent);
    }

    [Fact]
    public void Ph4Culture_English_ChangesInnerTexts()
    {
        ConfigurarJs();

        var cut = Render(builder =>
        {
            builder.OpenComponent<Ph4Culture>(0);
            builder.AddComponentParameter(1, nameof(Ph4Culture.Culture), "en");
            builder.AddComponentParameter(2, nameof(Ph4Culture.ChildContent), (RenderFragment)(b =>
            {
                b.OpenComponent<SortableList<string>>(0);
                b.AddComponentParameter(1, nameof(SortableList<string>.Items), new[] { "uno" });
                b.AddComponentParameter(2, nameof(SortableList<string>.Handle), true);
                b.AddComponentParameter(3, nameof(SortableList<string>.ItemTemplate), (RenderFragment<string>)(s => h =>
                {
                    h.OpenComponent<SortableHandle>(0);
                    h.CloseComponent();
                    h.AddContent(1, s);
                }));
                b.CloseComponent();
            }));
            builder.CloseComponent();
        });

        cut.Find("button").ShouldHaveAria("label", "Drag to reorder");
        cut.Find("button").ShouldHaveAria("roledescription", "sortable item");
    }
}
