namespace HelpingHand.Db.Entities;

public class Address
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Type { get; set; } = null!; // Home, Work, Permanent
    public string Street { get; set; } = null!;
    public string Barangay { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Province { get; set; } = null!;
    public string ZipCode { get; set; } = null!;
    public bool IsPrimary { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
