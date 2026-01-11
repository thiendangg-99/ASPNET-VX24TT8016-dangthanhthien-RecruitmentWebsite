namespace RecruitmentOnlineWebsite.Entity;

// Junction table for Company and Major many-to-many relationship
public class CompanyMajor
{
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public int MajorId { get; set; }
    public Major Major { get; set; } = null!;
}
