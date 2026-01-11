using RecruitmentOnlineWebsite.BLL.DTOs;

namespace RecruitmentOnlineWebsite.BLL.Services;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync(int year, int month);
    Task<Dictionary<string, int>> GetJobPostingsByMonthAsync(int year, int month);
}
