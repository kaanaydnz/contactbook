
using CetContact.Models;
using ContactPhone = CetContact.Models.ContactPhone;
using SQLite;

namespace CetContact.Data;

public class CetContactDatabase
{
    private SQLiteConnection db;

    private void CreateDatabase()
    {
        try
        {
            var path = Path.Combine(
                FileSystem.AppDataDirectory,
                "contacts.db3"
            );

            db = new SQLiteConnection(path);

            db.CreateTable<PhoneContact>();
            db.CreateTable<ContactPhone>();

            // Migrate existing phone numbers
            var contacts = db.Table<PhoneContact>().ToList();

            foreach (var contact in contacts)
            {
                var existingPhones = db.Table<ContactPhone>()
                    .Where(p => p.ContactId == contact.Id)
                    .ToList();

                if (existingPhones.Count == 0 &&
                    !string.IsNullOrWhiteSpace(contact.PhoneNumber))
                {
                    db.Insert(new ContactPhone
                    {
                        ContactId = contact.Id,
                        PhoneNumber = contact.PhoneNumber
                    });
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Database initialization failed.", ex);
        }
    }

    public CetContactDatabase()
    {
        CreateDatabase();
    }

    public List<ContactPhone> GetPhones(int contactId)
    {
        try
        {
            return db.Table<ContactPhone>()
                .Where(p => p.ContactId == contactId)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to retrieve phone numbers.", ex);
        }
    }

    public void AddPhone(ContactPhone phone)
    {
        try
        {
            db.Insert(phone);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to add phone number.", ex);
        }
    }

    public void DeletePhone(int phoneId)
    {
        try
        {
            db.Delete<ContactPhone>(phoneId);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to delete phone number.", ex);
        }
    }

    public void DeletePhonesForContact(int contactId)
    {
        try
        {
            db.Table<ContactPhone>()
                .Delete(p => p.ContactId == contactId);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to delete contact phone numbers.", ex);
        }
    }

    public List<PhoneContact> GetAll()
    {
        try
        {
            return db.Table<PhoneContact>()
                .OrderBy(p => p.Name)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to retrieve contacts.", ex);
        }
    }

    public void AddContact(PhoneContact contact)
    {
        try
        {
            db.Insert(contact);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to add contact.", ex);
        }
    }

    public void Update(PhoneContact contact)
    {
        try
        {
            db.Update(contact);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to update contact.", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            DeletePhonesForContact(id);
            db.Delete<PhoneContact>(id);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to delete contact.", ex);
        }
    }
}
