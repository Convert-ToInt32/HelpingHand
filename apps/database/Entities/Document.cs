namespace HelpingHand.Db.Entities;

public class Document
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Type { get; set; } = null!; // GovernmentId, ProofOfIncome, ProofOfBilling, Selfie
    public string FileUrl { get; set; } = null!;
    public string Status { get; set; } = "Pending"; // Pending, Verified, Rejected
    public Guid? VerifiedBy { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public User? VerifiedByUser { get; set; }
}
