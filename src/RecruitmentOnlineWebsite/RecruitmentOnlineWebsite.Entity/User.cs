namespace RecruitmentOnlineWebsite.Entity;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // "Admin", "Recruiter", "Employee"
    public string? Avatar { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties for Employee
    public ICollection<CV>? CVs { get; set; }
    public ICollection<Application>? Applications { get; set; }

    // Navigation property for Recruiter
    public Company? Company { get; set; }
    public int? CompanyId { get; set; }
}
