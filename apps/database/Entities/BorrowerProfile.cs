namespace HelpingHand.Db.Entities;

public class BorrowerProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = null!;
    public string CivilStatus { get; set; } = null!;
    public string Nationality { get; set; } = null!;
    public string NationalIdType { get; set; } = null!;
    public string NationalIdNumber { get; set; } = null!;
    public string EmploymentStatus { get; set; } = null!;
    public string? EmployerName { get; set; }
    public decimal MonthlyIncome { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public ICollection<ReferenceContact> ReferenceContacts { get; set; } = [];
}
