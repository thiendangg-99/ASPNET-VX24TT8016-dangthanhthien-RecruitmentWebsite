using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public interface IApplicationRepository : IGenericRepository<Application>
{
    Task<Application?> GetApplicationWithDetailsAsync(int id);
    Task<IEnumerable<Application>> GetApplicationsByUserIdAsync(int userId);
    Task<IEnumerable<Application>> GetApplicationsByJobPostingIdAsync(int jobPostingId);
    Task<IEnumerable<Application>> GetApplicationsByCompanyIdAsync(int companyId);
    Task<Dictionary<string, int>> GetApplicationStatsByMonthAsync(int year, int month);
    Task<bool> HasUserAppliedToJobAsync(int userId, int jobPostingId);
}
