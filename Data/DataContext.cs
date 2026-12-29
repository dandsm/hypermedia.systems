using System.Collections.Concurrent;
using hypermedia.systems.Models;
using hypermedia.systems.Results;

namespace hypermedia.systems.Data;

public static class DataContext
{
    private const int DefaultPageSize = 20;
    private static readonly ConcurrentDictionary<Guid, Contact> Contacts;

    static DataContext()
    {
        Contacts = new ConcurrentDictionary<Guid, Contact>(SeedData.CreateContacts().ToDictionary(contact => contact.Id));
    }

    public static OperationResult<IReadOnlyList<Contact>> GetContacts()
    {
        return new OperationResult<IReadOnlyList<Contact>>([.. Contacts.Values]);
    }

    // The continuation token is the offset for the next page.
    public static OperationResult<DataPage<Contact>> GetPageContacts(
        int? continuationToken = null, int pageSize = DefaultPageSize) =>
        GetContactPage(Contacts.Values, continuationToken, pageSize);

    public static OperationResult<IReadOnlyList<Contact>> SearchContacts(string searchString) =>
        new(FindContacts(searchString).ToArray());

    public static OperationResult<DataPage<Contact>> SearchPageContacts(
        string searchString, int? continuationToken = null, int pageSize = DefaultPageSize) =>
        GetContactPage(FindContacts(searchString).ToArray(), continuationToken, pageSize);

    private static IEnumerable<Contact> FindContacts(string searchString) =>
        Contacts.Values.Where(contact =>
            (contact.FirstName?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false)
            || (contact.LastName?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false)
            || contact.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase)
            || (contact.Phone?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false));

    private static OperationResult<DataPage<Contact>> GetContactPage(
        ICollection<Contact> contacts, int? continuationToken, int pageSize)
    {
        var offset = continuationToken ?? 0;
        if (offset < 0 || pageSize <= 0)
        {
            return new(ErrorCode.ValidationFailed);
        }

        var page = contacts.OrderBy(contact => contact.Id).Skip(offset).Take(pageSize).ToArray();
        var nextOffset = offset + page.Length;
        int? nextToken = nextOffset < contacts.Count ? nextOffset : null;

        return new(new DataPage<Contact> { Items = page, ContinuationToken = nextToken });
    }

    public static OperationResult<Contact> GetContact(Guid id)
    {
        if (Contacts.TryGetValue(id, out var contact))
        {
            return new OperationResult<Contact>(contact);
        }

        return new OperationResult<Contact>(ErrorCode.NotFound);
    }

    public static OperationResult<Contact> CreateContact(Contact contact)
    {
        if (!Contacts.Values.Any(c => c.Email == contact.Email) && Contacts.TryAdd(contact.Id, contact))
        {
            return new OperationResult<Contact>(contact);
        }

        return new OperationResult<Contact>(ErrorCode.Conflict);
    }

    public static OperationResult<Contact> UpdateContact(Contact contact)
    {
        if (Contacts.TryGetValue(contact.Id, out var currentContact))
        {
            if (currentContact.ETag != contact.ETag)
            {
                return new OperationResult<Contact>(ErrorCode.PreconditionFailed);
            }
            contact.ETag = Guid.NewGuid().ToString();
            if (!Contacts.TryUpdate(contact.Id, contact, currentContact))
            {
                return new OperationResult<Contact>(ErrorCode.PreconditionFailed);
            }

            return new OperationResult<Contact>(contact);
        }

        return new OperationResult<Contact>(ErrorCode.NotFound);
    }

    public static OperationResult<Contact> DeleteContact(Guid id, string eTag)
    {
        if (Contacts.TryGetValue(id, out var currentContact))
        {
            if (currentContact.ETag != eTag)
            {
                return new OperationResult<Contact>(ErrorCode.PreconditionFailed);
            }

            if (!Contacts.TryRemove(new KeyValuePair<Guid, Contact>(id, currentContact)))
            {
                return new OperationResult<Contact>(ErrorCode.PreconditionFailed);
            }

            return new OperationResult<Contact>(currentContact);
        }

        return new OperationResult<Contact>(ErrorCode.NotFound);
    }
}
