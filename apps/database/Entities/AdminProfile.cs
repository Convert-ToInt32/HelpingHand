namespace HelpingHand.Db.Entities;

public class AdminProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Department { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
