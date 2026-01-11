namespace RecruitmentOnlineWebsite.BLL.DTOs;

public class JobPostingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string Salary { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLogo { get; set; }
    public int ApplicationCount { get; set; }
}

public class CreateJobPostingDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string Salary { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public int CompanyId { get; set; }
}

public class UpdateJobPostingDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string Salary { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public bool IsActive { get; set; }
}

public class JobFilterDto
{
    public int? CompanyId { get; set; }
    public string? Level { get; set; }
    public string? Location { get; set; }
    public DateTime? FromDate { get; set; }
}
