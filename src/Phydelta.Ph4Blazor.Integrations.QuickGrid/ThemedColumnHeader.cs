using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor.Integrations.QuickGrid;

/// <summary>
/// Header of the <c>Themed*</c> columns: the same markup as QuickGrid's (<c>col-options-button</c>, <c>col-title</c>,
/// <c>col-title-text</c>, <c>sort-indicator</c>, which the theme styles), with the localized options button, phrasing
/// content inside the buttons (<c>&lt;span&gt;</c> instead of <c>&lt;div&gt;</c>), and, in Static SSR, without controls that
/// would do nothing. As in QuickGrid 11, a sortable column with a title is a link that puts the order in the URL
/// (<c>QueryParameterNameOptions</c>), so it also sorts in Static SSR; with QuickGrid's switch
/// <c>EnableUrlBasedQuickGridNavigationAndSorting</c> turned off it is a button (interactive only).
/// </summary>
internal static class ThemedColumnHeader
{
    public static void Render<TGridItem>(
        RenderTreeBuilder builder,
        ColumnBase<TGridItem> column,
        bool sortable,
        bool interactive,
        IServiceProvider services,
        CultureInfo? culture)
    {
        if (column.HeaderTemplate is not null)
        {
            builder.AddContent(0, column.HeaderTemplate(column));
            return;
        }

        var alFinal = column.Align is Align.End or Align.Right;
        var opciones = interactive && column.ColumnOptions is not null;

        if (opciones && !alFinal)
        {
            BotonDeOpciones(builder, 1, column, services, culture);
        }

        if (sortable && column.Title is not null && QuickGridUrls.Enabled
            && services.GetService<NavigationManager>() is { } navegacion)
        {
            // QuickGrid 11: the order goes in the URL (sort/direction), so the header is a link that also works
            // in Static SSR, as QuickGrid's does.
            builder.OpenElement(40, "a");
            builder.AddAttribute(41, "class", "col-title");
            builder.AddAttribute(42, "href", QuickGridUrls.SortUrl(navegacion, column));
            Titulo(builder, 43, column, indicador: true);
            builder.CloseElement();
        }
        else if (sortable && interactive)
        {
            builder.OpenElement(50, "button");
            builder.AddAttribute(51, "type", "button");
            builder.AddAttribute(52, "class", "col-title");
            builder.AddAttribute(53, "onclick", EventCallback.Factory.Create<MouseEventArgs>(column, () => column.Grid.SortByColumnAsync(column)));
            Titulo(builder, 54, column, indicador: true);
            builder.CloseElement();
        }
        else
        {
            builder.OpenElement(60, "div");
            builder.AddAttribute(61, "class", "col-title");
            Titulo(builder, 62, column, indicador: sortable);
            builder.CloseElement();
        }

        if (opciones && alFinal)
        {
            BotonDeOpciones(builder, 70, column, services, culture);
        }
    }

    private static void Titulo<TGridItem>(RenderTreeBuilder builder, int seq, ColumnBase<TGridItem> column, bool indicador)
    {
        builder.OpenElement(seq, "span");
        builder.AddAttribute(seq + 1, "class", "col-title-text");
        builder.AddContent(seq + 2, column.Title);
        builder.CloseElement();
        if (indicador)
        {
            builder.OpenElement(seq + 3, "span");
            builder.AddAttribute(seq + 4, "class", "sort-indicator");
            builder.AddAttribute(seq + 5, "aria-hidden", "true");
            builder.CloseElement();
        }
    }

    private static void BotonDeOpciones<TGridItem>(
        RenderTreeBuilder builder, int seq, ColumnBase<TGridItem> column, IServiceProvider services, CultureInfo? culture)
    {
        var textos = services.GetService<IPh4Texts>() ?? Ph4Texts.Default;
        var cultura = culture ?? CultureInfo.CurrentUICulture;
        var etiqueta = string.IsNullOrEmpty(column.Title)
            ? textos.Get(Ph4TextKeys.QuickGridColumnOptions, cultura)
            : string.Format(culture ?? CultureInfo.CurrentCulture, textos.Get(Ph4TextKeys.QuickGridColumnOptionsFor, cultura), column.Title);

        builder.OpenElement(seq, "button");
        builder.AddAttribute(seq + 1, "type", "button");
        builder.AddAttribute(seq + 2, "class", "col-options-button");
        builder.AddAttribute(seq + 3, "title", etiqueta);
        builder.AddAttribute(seq + 4, "aria-label", etiqueta);
        builder.AddAttribute(seq + 5, "onclick", EventCallback.Factory.Create<MouseEventArgs>(column, () => column.Grid.ShowColumnOptionsAsync(column)));
        builder.CloseElement();
    }
}
