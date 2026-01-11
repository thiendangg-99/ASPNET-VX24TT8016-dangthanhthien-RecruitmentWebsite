namespace RecruitmentOnlineWebsite.Entity;

public class Company : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? EmployeeCount { get; set; }

    // Many-to-many with Major
    public ICollection<CompanyMajor>? CompanyMajors { get; set; }

    // Navigation properties
    public ICollection<User>? Recruiters { get; set; }
    public ICollection<JobPosting>? JobPostings { get; set; }
}
