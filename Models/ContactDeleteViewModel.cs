using System.ComponentModel.DataAnnotations;

namespace hypermedia.systems.Models;

public class ContactDeleteViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "ETag Required")]
    public string? ETag { get; set; }
}
