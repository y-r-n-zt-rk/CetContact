namespace CetContact.Models;
using SQLite;

[Table("Contact")]
public class PhoneContact
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    [MaxLength(100)]
    public string? Name { get; set; }
    [MaxLength(100)]
    public string? PhoneNumber { get; set; }
    [MaxLength(200)]
    public string? Email { get; set; }
    public string PhoneNumbersJson { get; set; } = "[]";
    [Ignore]
    public List<string> PhoneNumbers { get; set; } = new();
    [Ignore]
    public string PhoneNumbersDisplay => string.Join(", ", PhoneNumbers);
    
    public void LoadPhoneNumbers()
    {
        try
        {
            PhoneNumbers = string.IsNullOrWhiteSpace(PhoneNumbersJson)
                ? new List<string>()
                : System.Text.Json.JsonSerializer.Deserialize<List<string>>(PhoneNumbersJson) ?? new List<string>();
        }
        catch
        {
            PhoneNumbers = new List<string>();
        }
        
        if (PhoneNumbers.Count == 0 && !string.IsNullOrWhiteSpace(PhoneNumber))
            PhoneNumbers.Add(PhoneNumber);
    }
        
    public void PrepareForStorage()
    {
        PhoneNumbersJson = System.Text.Json.JsonSerializer.Serialize(PhoneNumbers);
        PhoneNumber = PhoneNumbers.FirstOrDefault();
    }
}