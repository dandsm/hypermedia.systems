using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using hypermedia.systems.Models;
using hypermedia.systems.Data;

namespace hypermedia.systems.Pages.Contacts;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }
    public string? ErrorMessage { get; private set; }

    public IReadOnlyList<Contact> Contacts { get; set; } = [];

    public void OnGet()
    {
        var result = string.IsNullOrWhiteSpace(SearchString)
            ? DataContext.GetContacts()
            : DataContext.SearchContacts(SearchString);

        if (!result.IsSuccess)
        {
            ErrorMessage = "Unable to load contacts. Please try again.";
            Response.StatusCode = StatusCodes.Status500InternalServerError;

            return;
        }

        Contacts = result.Result!;
    }
}
