namespace RecruitmentOnlineWebsite.BLL.DTOs;

public class ApplicationDto
{
    public int Id { get; set; }
    public string CoverLetter { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    
    public int JobPostingId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string UserPhoneNumber { get; set; } = string.Empty;
    
    public int CVId { get; set; }
    public string CVName { get; set; } = string.Empty;
    public string CVFilePath { get; set; } = string.Empty;
}

public class CreateApplicationDto
{
    public string CoverLetter { get; set; } = string.Empty;
    public int JobPostingId { get; set; }
    public int UserId { get; set; }
    public int CVId { get; set; }
}

public class UpdateApplicationStatusDto
{
    public string Status { get; set; } = string.Empty;
}
