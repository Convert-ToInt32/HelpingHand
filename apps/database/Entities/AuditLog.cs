namespace HelpingHand.Db.Entities;

public class AuditLog
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Action { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public Guid? EntityId { get; set; }
    public string? OldValues { get; set; } // jsonb
    public string? NewValues { get; set; } // jsonb
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
