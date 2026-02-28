namespace HelpingHand.Db.Entities;

public class Role
{
    public short Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];
}
