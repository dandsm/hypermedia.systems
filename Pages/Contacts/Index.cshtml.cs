using Microsoft.AspNetCore.Mvc;
using hypermedia.systems.Models;
using hypermedia.systems.Data;
using hypermedia.systems.RazorPages;

namespace hypermedia.systems.Pages.Contacts;

public class IndexModel : HxPageModel
{
    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? ContinuationToken { get; set; }
    public string? ErrorMessage { get; private set; }

    public DataPage<Contact> ContactPage { get; private set; } = new();

    public async Task<IActionResult> OnGet()
    {
        var isSearch = !string.IsNullOrWhiteSpace(SearchString);

        var result = isSearch
            ? DataContext.SearchPageContacts(SearchString!)
            : DataContext.GetPageContacts(ContinuationToken);

        if (!result.IsSuccess)
        {
            ErrorMessage = "Unable to load contacts. Please try again.";
            Response.StatusCode = StatusCodes.Status500InternalServerError;

            return PageOrPartial();
        }

        ContactPage = result.Result!;

        if ((isSearch || ContinuationToken.HasValue) && IsHxPartial)
        {
            await Task.Delay(10000);
            return Partial("_ContactTableRows", ContactPage);
        }

        return PageOrPartial();
    }
}
