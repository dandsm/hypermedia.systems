using System.Text.Json;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace hypermedia.systems.RazorPages;

[HtmlTargetElement(Attributes = HeaderPrefix + "*")]
[HtmlTargetElement(Attributes = AntiforgeryAttribute)]
public class HxHeadersTagHelper(IAntiforgery antiforgery) : TagHelper
{
    private const string HeaderPrefix = "asp-hx-header-";
    private const string AntiforgeryAttribute = "asp-hx-antiforgery";
    private const string HxHeadersAttribute = "hx-headers";

    [HtmlAttributeName(DictionaryAttributePrefix = HeaderPrefix)]
    public IDictionary<string, string> Headers { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    [HtmlAttributeName(AntiforgeryAttribute)]
    public bool IncludeAntiforgery { get; set; }

    [HtmlAttributeNotBound]
    [ViewContext]
    public ViewContext ViewContext { get; set; } = default!;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (IncludeAntiforgery)
        {
            var tokens = antiforgery.GetAndStoreTokens(ViewContext.HttpContext);
            if (tokens.HeaderName is null || tokens.RequestToken is null)
            {
                throw new InvalidOperationException("An antiforgery request token and header name are required.");
            }

            Headers[tokens.HeaderName] = tokens.RequestToken;
        }

        if (Headers.Count != 0)
        {
            if (output.Attributes.ContainsName(HxHeadersAttribute))
            {
                throw new InvalidOperationException("Use either hx-headers or the asp-hx-header attributes on an element, not both.");
            }

            output.Attributes.SetAttribute(HxHeadersAttribute, JsonSerializer.Serialize(Headers));
        }
    }
}
