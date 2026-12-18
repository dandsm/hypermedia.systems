using hypermedia.systems.Models;

namespace hypermedia.systems.Data;

public static class SeedData
{
    public static IReadOnlyList<Contact> CreateContacts() =>
    [
        new()
        {
            FirstName = "Alice",
            LastName = "Morgan",
            Phone = "202-555-0101",
            Email = "alice.morgan@example.com"
        },
        new()
        {
            FirstName = "Bob",
            LastName = "Rivera",
            Phone = "202-555-0102",
            Email = "bob.rivera@example.com"
        },
        new()
        {
            FirstName = "Carol",
            LastName = "Chen",
            Phone = "202-555-0103",
            Email = "carol.chen@example.com"
        }
    ];
}