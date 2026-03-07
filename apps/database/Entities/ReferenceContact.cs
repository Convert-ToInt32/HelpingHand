namespace HelpingHand.Db.Entities;

public class ReferenceContact
{
    public Guid Id { get; set; }
    public Guid BorrowerProfileId { get; set; }
    public string FullName { get; set; } = null!;
    public string Relationship { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; }

    public BorrowerProfile BorrowerProfile { get; set; } = null!;
}
