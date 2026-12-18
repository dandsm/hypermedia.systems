using hypermedia.systems.Data;
using hypermedia.systems.Models;
using hypermedia.systems.RazorPages;
using hypermedia.systems.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace hypermedia.systems.Pages.Contacts;

public class EditModel : HxPageModel
{
    [BindProperty]
    public ContactUpdateViewModel Contact { get; set; } = default!;

    public string? PageErrorMessage { get; private set; }

    public IActionResult OnGet([FromRoute] Guid id)
    {
        var result = DataContext.GetContact(id);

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

        return PageOrPartial();
    }

    public IActionResult OnPut([FromRoute] Guid id)
    {
        if (Contact.Id is null)
        {
            ModelState.AddModelError(string.Empty, "Contact not found.");
            Response.StatusCode = StatusCodes.Status404NotFound;
            
            return PageOrPartial();
        }

        if (Contact.Id != id)
        {
            ModelState.AddModelError(string.Empty, "Contact ID mismatch.");
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            
            return PageOrPartial();
        }

        if (Contact.ETag is null)
        {
            ModelState.AddModelError(string.Empty, "ETag Verification is required.");
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            
            return PageOrPartial();
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            
            return PageOrPartial();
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
            
            return PageOrPartial();
        }

        TempData["FlashMessages"] = new[] { "Contact updated successfully." };
        
        return SeeOther("/Contacts/Index");
    }

    public IActionResult OnDelete([FromRoute] Guid id)
    {
        if (!Request.Headers.TryGetValue(HeaderNames.IfMatch, out var ifMatch))
        {
            PageErrorMessage = "An If-Match header is required to delete a contact.";
            Response.StatusCode = StatusCodes.Status428PreconditionRequired;
            return PageOrPartial();
        }

        if (!EntityTagHeaderValue.TryParse(ifMatch.ToString(), out var eTag) || eTag == EntityTagHeaderValue.Any)
        {
            PageErrorMessage = "If-Match must contain a single quoted ETag for this contact.";
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PageOrPartial();
        }

        if (eTag.IsWeak)
        {
            PageErrorMessage = "A weak ETag cannot match the current contact version.";
            Response.StatusCode = StatusCodes.Status412PreconditionFailed;
            return PageOrPartial();
        }

        var result = DataContext.DeleteContact(id, HeaderUtilities.RemoveQuotes(eTag.Tag).ToString());

        if (!result.IsSuccess)
        {
            switch (result.ErrorCode)
            {
                case ErrorCode.NotFound:
                    PageErrorMessage = "Contact not found.";
                    Response.StatusCode = StatusCodes.Status404NotFound;
                    break;
                case ErrorCode.PreconditionFailed:
                    PageErrorMessage = "The contact has been modified by another user.";
                    Response.StatusCode = StatusCodes.Status412PreconditionFailed;
                    break;
                default:
                    PageErrorMessage = "Failed to delete contact.";
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }
            
            return PageOrPartial();
        }

        TempData["FlashMessages"] = new[] { "Contact deleted successfully." };

        return SeeOther("/Contacts/Index");
    }
}
