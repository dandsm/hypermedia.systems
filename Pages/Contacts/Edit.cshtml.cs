using hypermedia.systems.Data;
using hypermedia.systems.Models;
using hypermedia.systems.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace hypermedia.systems.Pages.Contacts;

public class EditModel : PageModel
{
    [BindProperty]
    public ContactUpdateViewModel Contact { get; set; } = default!;

    public string? PageErrorMessage { get; private set; }

    public IActionResult OnGet(Guid? id)
    {
        if (id is null)
        {
            PageErrorMessage = "Contact not found.";
            Response.StatusCode = StatusCodes.Status404NotFound;
            return Page();
        }

        var result = DataContext.GetContact(id.Value);

        if (result.IsSuccess)
        {
            var contact = result.Result!;
            Contact = new()
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Phone = contact.Phone,
                Email = contact.Email,
                ETag = contact.ETag
            };
        }
        else
        {
            switch (result.ErrorCode)
            {
                case ErrorCode.NotFound:
                    PageErrorMessage = "Contact not found.";
                    Response.StatusCode = StatusCodes.Status404NotFound;
                    break;
                default:
                    PageErrorMessage = "An unexpected error occurred.";
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }
        }

        return Page();
    }

    public IActionResult OnPost(Guid? id)
    {
        if (id is null || Contact.Id is null)
        {
            ModelState.AddModelError(string.Empty, "Contact not found.");
            Response.StatusCode = StatusCodes.Status404NotFound;
            return Page();
        }

        if (Contact.Id != id)
        {
            ModelState.AddModelError(string.Empty, "Contact ID mismatch.");
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return Page();
        }

        if (Contact.ETag is null)
        {
            ModelState.AddModelError(string.Empty, "ETag Verification is required.");
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return Page();
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return Page();
        }

        var contact = new Contact
        {
            Id = Contact.Id.Value,
            FirstName = Contact.FirstName,
            LastName = Contact.LastName,
            Phone = Contact.Phone,
            Email = Contact.Email!,
            ETag = Contact.ETag,
        };

        var result = DataContext.UpdateContact(contact);

        if (!result.IsSuccess)
        {
            switch (result.ErrorCode)
            {
                case ErrorCode.NotFound:
                    ModelState.AddModelError(string.Empty, "Contact not found.");
                    Response.StatusCode = StatusCodes.Status404NotFound;
                    break;
                case ErrorCode.PreconditionFailed:
                    ModelState.AddModelError(string.Empty, "The contact has been modified by another user.");
                    Response.StatusCode = StatusCodes.Status412PreconditionFailed;
                    break;
                default:
                    ModelState.AddModelError(string.Empty, "Failed to update contact.");
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }
            return Page();
        }

        TempData["FlashMessages"] = new[] { "Contact updated successfully." };

        return RedirectToPage("/Contacts/Index");
    }
}
