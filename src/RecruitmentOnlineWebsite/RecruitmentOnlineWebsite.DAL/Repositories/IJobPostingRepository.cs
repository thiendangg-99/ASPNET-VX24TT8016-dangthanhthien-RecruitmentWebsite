using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public interface IJobPostingRepository : IGenericRepository<JobPosting>
{
    Task<JobPosting?> GetJobPostingWithDetailsAsync(int id);
    Task<IEnumerable<JobPosting>> GetActiveJobPostingsAsync();
    Task<IEnumerable<JobPosting>> GetJobPostingsByCompanyAsync(int companyId);
    Task<IEnumerable<JobPosting>> FilterJobPostingsAsync(int? companyId, string? level, string? location, DateTime? fromDate);
}
