using hypermedia.systems.Data;
using hypermedia.systems.Models;
using hypermedia.systems.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace hypermedia.systems.Pages.Contacts;

public class DeleteModel : PageModel
{
    public Contact ContactDetails { get; private set; } = default!;

    [BindProperty]
    public ContactDeleteViewModel ContactDelete { get; set; } = default!;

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
            var contact = result.Result!;
            ContactDetails = new()
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Phone = contact.Phone,
                Email = contact.Email,
                ETag = contact.ETag
            };

            ContactDelete = new()
            {
                Id = contact.Id,
                ETag = contact.ETag
            };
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

    public IActionResult OnPost(Guid? id)
    {
        if (id is null || ContactDelete.Id is null)
        {
            ModelState.AddModelError(string.Empty, "Contact not found.");
            Response.StatusCode = StatusCodes.Status404NotFound;
            return Page();
        }

        if (ContactDelete.Id != id)
        {
            ModelState.AddModelError(string.Empty, "Contact ID mismatch.");
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return Page();
        }

        if (ContactDelete.ETag is null)
        {
            ModelState.AddModelError(string.Empty, "ETag Verification is required.");
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return Page();
        }

        var result = DataContext.DeleteContact(ContactDelete.Id.Value, ContactDelete.ETag);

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
                    ModelState.AddModelError(string.Empty, "Failed to delete contact.");
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }
            return Page();
        }

        TempData["FlashMessages"] = new[] { "Contact deleted successfully." };

        return RedirectToPage("/Contacts/Index");
    }
}
