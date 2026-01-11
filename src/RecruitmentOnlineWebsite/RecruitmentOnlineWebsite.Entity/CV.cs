namespace RecruitmentOnlineWebsite.Entity;

public class CV : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty; // Path to PDF file
    public string FileName { get; set; } = string.Empty;

    // Foreign key
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Navigation properties
    public ICollection<Application>? Applications { get; set; }
}
