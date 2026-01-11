namespace RecruitmentOnlineWebsite.BLL.DTOs;

public class DashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int TotalCompanies { get; set; }
    public int TotalJobPostings { get; set; }
    public int TotalApplications { get; set; }
    public Dictionary<string, int> ApplicationsByMonth { get; set; } = new();
    public Dictionary<string, int> JobPostingsByMonth { get; set; } = new();
}
