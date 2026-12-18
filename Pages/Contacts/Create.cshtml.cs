using hypermedia.systems.Data;
using hypermedia.systems.Models;
using hypermedia.systems.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace hypermedia.systems.Pages.Contacts;

public class CreateModel : PageModel
{
    [BindProperty]
    public ContactCreateViewModel Contact { get; set; } = default!;

    public IActionResult OnGet()
    {
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return Page();
        }

        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            FirstName = Contact.FirstName,
            LastName = Contact.LastName,
            Phone = Contact.Phone,
            Email = Contact.Email!
        };

        var result = DataContext.CreateContact(contact);

        if (!result.IsSuccess)
        {
            switch (result.ErrorCode)
            {
                case ErrorCode.Conflict:
                    ModelState.AddModelError("Contact.Email", "A contact with the same email already exists.");
                    Response.StatusCode = StatusCodes.Status409Conflict;
                    break;
                default:
                    ModelState.AddModelError(string.Empty, "Failed to create contact.");
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }
            return Page();
        }

        TempData["FlashMessages"] = new[] { "Contact created successfully." };

        return RedirectToPage("/Contacts/Index");
    }
}