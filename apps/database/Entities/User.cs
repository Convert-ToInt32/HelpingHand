namespace HelpingHand.Db.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime? EmailVerifiedAt { get; set; }
    public DateTime? PhoneVerifiedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public ICollection<UserRole> UserRoles { get; set; } = [];
    public BorrowerProfile? BorrowerProfile { get; set; }
    public AdminProfile? AdminProfile { get; set; }
    public ICollection<Address> Addresses { get; set; } = [];
    public ICollection<Document> Documents { get; set; } = [];
}
