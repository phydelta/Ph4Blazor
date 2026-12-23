using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Options;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Header of a page: optional breadcrumbs, the title (an <c>&lt;h2&gt;</c> by default),
/// a subtitle and an actions column. It also sets the document title with <see cref="PageTitle"/>.
/// </summary>
/// <remarks>
/// <para>Markup only: works the same in all render modes, including Static SSR (the document title is updated by
/// <c>&lt;HeadOutlet /&gt;</c>, which must be in the <c>&lt;head&gt;</c> of <c>App.razor</c>).</para>
/// <para>Document title: <see cref="DocumentTitle"/> or, if not given, <see cref="Title"/>, formatted with
/// <see cref="Ph4BlazorOptions.DocumentTitleFormat"/> (for example <c>"{0} · My app"</c>). Set it to
/// <see langword="false"/> with <see cref="UpdateDocumentTitle"/> if the page already uses its own
/// <see cref="PageTitle"/>.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;header&gt;</c> (inside <c>&lt;main&gt;</c> it is not the <c>banner</c> landmark).</para>
/// </remarks>
public partial class PageHeader
{
    [Inject] private IOptions<Ph4BlazorOptions> Options { get; set; } = default!;

    /// <summary>Page title.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Title with markup (icons, badges…); takes precedence over <see cref="Title"/> in the header.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>Heading level of the title: 1, 2 (default) or 3.</summary>
    [Parameter] public int HeadingLevel { get; set; } = 2;

    /// <summary>Subtitle, below the title.</summary>
    [Parameter] public string? Subtitle { get; set; }

    /// <summary>Subtitle with markup; takes precedence over <see cref="Subtitle"/>.</summary>
    [Parameter] public RenderFragment? SubtitleContent { get; set; }

    /// <summary>Page actions (buttons…), aligned to the end of the title row.</summary>
    [Parameter] public RenderFragment? Actions { get; set; }

    /// <summary>Breadcrumb model: a <see cref="Phydelta.Ph4Blazor.Breadcrumb"/> is rendered above the title.</summary>
    [Parameter] public IEnumerable<BreadcrumbItemModel>? BreadcrumbItems { get; set; }

    /// <summary>Breadcrumbs or other content above the title.</summary>
    [Parameter] public RenderFragment? Breadcrumb { get; set; }

    /// <summary>Content below the title row (filters, tabs…).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Document title; without it, <see cref="Title"/>.</summary>
    [Parameter] public string? DocumentTitle { get; set; }

    /// <summary>Whether to set the document title with <see cref="PageTitle"/> (default: true).</summary>
    [Parameter] public bool UpdateDocumentTitle { get; set; } = true;

    private bool HasSubtitle => SubtitleContent is not null || !string.IsNullOrEmpty(Subtitle);

    private string TitleClasses => StyleProvider.PageHeaderTitle(HasSubtitle);

    private string? DocumentTitleText
    {
        get
        {
            var text = DocumentTitle ?? Title;
            if (string.IsNullOrEmpty(text))
            {
                return null;
            }

            var format = Options.Value.DocumentTitleFormat;
            return string.IsNullOrEmpty(format)
                ? text
                : string.Format(Culture, format, text);
        }
    }
}
