namespace RecruitmentOnlineWebsite.Entity;

public class JobPosting : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string Salary { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty; // Junior, Mid, Senior, Lead, etc.
    public DateTime Deadline { get; set; }
    public bool IsActive { get; set; } = true;

    // Foreign key
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    // Navigation properties
    public ICollection<Application>? Applications { get; set; }
}
