using CetContact.Models;
using ContactPhone = CetContact.Models.ContactPhone;
using SQLite;

namespace CetContact.Data;

public class CetContactDatabase
{
    private SQLiteConnection db;

    private void CreateDatabase()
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

    public List<ContactPhone> GetPhones(int contactId)
    {
        return db.Table<ContactPhone>()
            .Where(p => p.ContactId == contactId)
            .ToList();
    }

    public void AddPhone(ContactPhone phone)
    {
        db.Insert(phone);
    }

    public void DeletePhone(int phoneId)
    {
        db.Delete<ContactPhone>(phoneId);
    }

    public void DeletePhonesForContact(int contactId)
    {
        db.Table<ContactPhone>()
            .Delete(p => p.ContactId == contactId);
    }
    public CetContactDatabase()
    {
        CreateDatabase();
    }

    public List<PhoneContact> GetAll()
    {
        return db.Table<PhoneContact>().OrderBy(p => p.Name).ToList();
    }


    public void AddContact(PhoneContact contact)
    {
        db.Insert(contact);


    }

    public void Update(PhoneContact contact)
    {
        db.Update(contact);

    }

    public void Delete(int id)
    {
        DeletePhonesForContact(id);
        db.Delete<PhoneContact>(id);
    }


}