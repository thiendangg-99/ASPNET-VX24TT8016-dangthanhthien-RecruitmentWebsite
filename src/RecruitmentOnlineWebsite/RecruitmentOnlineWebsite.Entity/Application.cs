namespace RecruitmentOnlineWebsite.Entity;

public class Application : BaseEntity
{
    public string CoverLetter { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Reviewing, Accepted, Rejected

    // Foreign keys
    public int JobPostingId { get; set; }
    public JobPosting JobPosting { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int CVId { get; set; }
    public CV CV { get; set; } = null!;
}
