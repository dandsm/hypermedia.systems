namespace hypermedia.systems.Models;

public class Contact
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public required string Email { get; set; }

    public string ETag { get; set; } = Guid.NewGuid().ToString();
}