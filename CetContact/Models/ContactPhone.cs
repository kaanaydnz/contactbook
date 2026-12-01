using SQLite;

namespace CetContact.Models;

[Table("ContactPhone")]
public class ContactPhone
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int ContactId { get; set; }

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }
}