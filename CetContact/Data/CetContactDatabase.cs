using CetContact.Models;
namespace CetContact.Data;
using SQLite;

public class CetContactDatabase
{
    private  SQLiteConnection db;

    private void CreateDatabase()
    {

        try
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
            db = new SQLiteConnection(path);
            db.CreateTable<PhoneContact>();
            var columns = db.GetTableInfo("Contact");
            if (!columns.Any(c => c.Name == nameof(PhoneContact.PhoneNumbersJson)))
                db.Execute("ALTER TABLE Contact ADD COLUMN PhoneNumbersJson TEXT NOT NULL DEFAULT '[]'");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The contacts database could not be initialized.", ex);
        }
    }
    
    public CetContactDatabase()
    {
        CreateDatabase();
    }
    
    public List<PhoneContact> GetAll()
    {
        try
        {
            var contacts = db.Table<PhoneContact>().OrderBy(c => c.Name).ToList();
            foreach (var contact in contacts)
                contact.LoadPhoneNumbers();
            return contacts;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not load contacts.", ex);
        }
    }
    
    public void AddContact(PhoneContact contact)
    {
        try
        {
            contact.PrepareForStorage();
            db.Insert(contact);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not add the contact.", ex);
        }
    }
    
    public void Update(PhoneContact contact)
    {
        try
        {
            contact.PrepareForStorage();
            db.Update(contact);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not update the contact.", ex);
        }
    }
    
    public void Delete(int id)
    {
        try
        {
            db.Delete<PhoneContact>(id);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not delete the contact.", ex);
        }
    }
}