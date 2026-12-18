using hypermedia.systems.Data;
using hypermedia.systems.Models;
using hypermedia.systems.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace hypermedia.systems.Pages.Contacts;

public class DetailsModel : PageModel
{
    public Contact? Contact { get; private set; }

    public string? ErrorMessage { get; private set; }

    public IActionResult OnGet(Guid? id)
    {
        if (id is null)
        {
            ErrorMessage = "Contact not found.";
            Response.StatusCode = StatusCodes.Status404NotFound;
            return Page();
        }

        var result = DataContext.GetContact(id.Value);

        if (result.IsSuccess)
        {
            Contact = result.Result;
        }
        else
        {
            switch (result.ErrorCode)
            {
                case ErrorCode.NotFound:
                    ErrorMessage = "Contact not found.";
                    Response.StatusCode = StatusCodes.Status404NotFound;
                    break;
                default:
                    ErrorMessage = "An unexpected error occurred.";
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }
        }

        return Page();
    }
}