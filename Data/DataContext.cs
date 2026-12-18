using System.Collections.Concurrent;
using hypermedia.systems.Models;
using hypermedia.systems.Results;

namespace hypermedia.systems.Data;

public static class DataContext
{
    private static readonly ConcurrentDictionary<Guid, Contact> Contacts;

    static DataContext()
    {
        Contacts = new ConcurrentDictionary<Guid, Contact>(SeedData.CreateContacts().ToDictionary(contact => contact.Id));
    }

    public static OperationResult<IReadOnlyList<Contact>> GetContacts()
    {
        return new OperationResult<IReadOnlyList<Contact>>([.. Contacts.Values]);
    }

    public static OperationResult<IReadOnlyList<Contact>> SearchContacts(string searchString)
    {
        var contacts = Contacts.Values.Where(contact =>
            (contact.FirstName?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false)
            || (contact.LastName?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false)
            || contact.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase)
            || (contact.Phone?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false)
        );
        return new OperationResult<IReadOnlyList<Contact>>([.. contacts]);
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
