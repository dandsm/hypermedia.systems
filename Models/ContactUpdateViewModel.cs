using System.ComponentModel.DataAnnotations;

namespace hypermedia.systems.Models;

public class ContactUpdateViewModel
{
    public Guid? Id { get; set; }

    [Display(Name = "First name")]
    public string? FirstName { get; set; }

    [Display(Name = "Last name")]
    public string? LastName { get; set; }

    [Phone(ErrorMessage = "Enter a valid phone number.")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Email Required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "ETag Required")]
    public string? ETag { get; set; }
}
