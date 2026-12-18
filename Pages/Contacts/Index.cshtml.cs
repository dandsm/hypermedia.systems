using Microsoft.AspNetCore.Mvc;
using hypermedia.systems.Models;
using hypermedia.systems.Data;
using hypermedia.systems.RazorPages;

namespace hypermedia.systems.Pages.Contacts;

public class IndexModel : HxPageModel
{
    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }
    public string? ErrorMessage { get; private set; }

    public IReadOnlyList<Contact> Contacts { get; set; } = [];

    public IActionResult OnGet()
    {
        var result = string.IsNullOrWhiteSpace(SearchString)
            ? DataContext.GetContacts()
            : DataContext.SearchContacts(SearchString);

        if (!result.IsSuccess)
        {
            ErrorMessage = "Unable to load contacts. Please try again.";
            Response.StatusCode = StatusCodes.Status500InternalServerError;

            return PageOrPartial();
        }

        Contacts = result.Result!;

        return PageOrPartial();
    }
}
