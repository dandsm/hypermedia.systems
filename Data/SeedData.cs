using hypermedia.systems.Models;

namespace hypermedia.systems.Data;

public static class SeedData
{
    private const int ContactCount = 200;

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
        },
        .. Enumerable.Range(4, ContactCount - 3).Select(number => new Contact
        {
            FirstName = "Sample",
            LastName = $"Contact {number:D3}",
            Phone = $"{(number <= 100 ? 212 : 213)}-555-{100 + number % 100:D4}",
            Email = $"sample.contact{number:D3}@example.com"
        })
    ];
}