using Microsoft.EntityFrameworkCore;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public class ApplicationRepository : GenericRepository<Application>, IApplicationRepository
{
    public ApplicationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Application?> GetApplicationWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(a => a.User)
            .Include(a => a.JobPosting)
            .ThenInclude(jp => jp.Company)
            .Include(a => a.CV)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
    }

    public async Task<IEnumerable<Application>> GetApplicationsByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(a => a.JobPosting)
            .ThenInclude(jp => jp.Company)
            .Include(a => a.CV)
            .Where(a => a.UserId == userId && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Application>> GetApplicationsByJobPostingIdAsync(int jobPostingId)
    {
        return await _dbSet
            .Include(a => a.User)
            .Include(a => a.CV)
            .Where(a => a.JobPostingId == jobPostingId && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Application>> GetApplicationsByCompanyIdAsync(int companyId)
    {
        return await _dbSet
            .Include(a => a.User)
            .Include(a => a.JobPosting)
            .Include(a => a.CV)
            .Where(a => a.JobPosting.CompanyId == companyId && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Dictionary<string, int>> GetApplicationStatsByMonthAsync(int year, int month)
    {
    var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
    var endDate = startDate.AddMonths(1);

        var applications = await _dbSet
            .Where(a => a.CreatedAt >= startDate && a.CreatedAt < endDate && !a.IsDeleted)
            .ToListAsync();

        var stats = new Dictionary<string, int>
        {
            { "Total", applications.Count },
            { "Pending", applications.Count(a => a.Status == "Pending") },
            { "Reviewing", applications.Count(a => a.Status == "Reviewing") },
            { "Accepted", applications.Count(a => a.Status == "Accepted") },
            { "Rejected", applications.Count(a => a.Status == "Rejected") }
        };

        return stats;
    }

    public async Task<bool> HasUserAppliedToJobAsync(int userId, int jobPostingId)
    {
        return await _dbSet.AnyAsync(a => 
            a.UserId == userId && 
            a.JobPostingId == jobPostingId && 
            !a.IsDeleted);
    }
}
