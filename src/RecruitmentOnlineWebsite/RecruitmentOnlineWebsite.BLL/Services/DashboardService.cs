using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.DAL.UnitOfWork;

namespace RecruitmentOnlineWebsite.BLL.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync(int year, int month)
    {
        var totalUsers = await _unitOfWork.Users.CountAsync(u => !u.IsDeleted);
        var totalCompanies = await _unitOfWork.Companies.CountAsync(c => !c.IsDeleted);
        var totalJobPostings = await _unitOfWork.JobPostings.CountAsync(jp => !jp.IsDeleted);
        var totalApplications = await _unitOfWork.Applications.CountAsync(a => !a.IsDeleted);

        var applicationsByMonth = await _unitOfWork.Applications.GetApplicationStatsByMonthAsync(year, month);
        var jobPostingsByMonth = await GetJobPostingsByMonthAsync(year, month);

        return new DashboardStatsDto
        {
            TotalUsers = totalUsers,
            TotalCompanies = totalCompanies,
            TotalJobPostings = totalJobPostings,
            TotalApplications = totalApplications,
            ApplicationsByMonth = applicationsByMonth,
            JobPostingsByMonth = jobPostingsByMonth
        };
    }

    public async Task<Dictionary<string, int>> GetJobPostingsByMonthAsync(int year, int month)
    {
    var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
    var endDate = startDate.AddMonths(1);

        var jobPostings = await _unitOfWork.JobPostings.FindAsync(
            jp => jp.CreatedAt >= startDate && jp.CreatedAt < endDate && !jp.IsDeleted);

        var stats = new Dictionary<string, int>
        {
            { "Total", jobPostings.Count() },
            { "Active", jobPostings.Count(jp => jp.IsActive) },
            { "Inactive", jobPostings.Count(jp => !jp.IsActive) }
        };

        return stats;
    }
}
