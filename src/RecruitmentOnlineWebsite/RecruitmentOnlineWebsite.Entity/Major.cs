namespace RecruitmentOnlineWebsite.Entity;

public class Major : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Many-to-many with Company
    public ICollection<CompanyMajor>? CompanyMajors { get; set; }
}
