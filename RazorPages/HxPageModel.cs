using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Net.Http.Headers;

namespace hypermedia.systems.RazorPages;

public abstract class HxPageModel : PageModel
{
    private const string HxRequestHeader = "HX-Request";
    private const string HxRequestValue = "true";
    private const string HxRequestTypeHeader = "HX-Request-Type";
    private const string HxPartialRequestType = "partial";
    private const string HxVaryHeaderValue = $"{HxRequestHeader}, {HxRequestTypeHeader}";

    public bool IsHxPartial => Request.Headers.TryGetValue(HxRequestHeader, out var hxRequest) && hxRequest == HxRequestValue
            && Request.Headers.TryGetValue(HxRequestTypeHeader, out var hxRequestType) && hxRequestType == HxPartialRequestType;

    protected IActionResult PageOrPartial()
    {
        Response.Headers.Append(HeaderNames.Vary, HxVaryHeaderValue);

        if (IsHxPartial)
        {
            var pageName = Path.GetFileName(PageContext.ActionDescriptor.ViewEnginePath);
            return Partial($"_{pageName}", this);
        }

        return Page();
    }

    protected IActionResult SeeOther(string? pageName, object? routeValues = null)
    {
        var location = Url.Page(pageName, routeValues)
            ?? throw new InvalidOperationException($"Unable to generate a URL for Razor Page '{pageName ?? "(current page)"}'.");

        Response.Headers.Location = location;
        return StatusCode(StatusCodes.Status303SeeOther);
    }
}