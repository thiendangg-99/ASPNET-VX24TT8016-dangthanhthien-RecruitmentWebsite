using Microsoft.EntityFrameworkCore;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public class JobPostingRepository : GenericRepository<JobPosting>, IJobPostingRepository
{
    public JobPostingRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<JobPosting?> GetJobPostingWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(jp => jp.Company)
            .ThenInclude(c => c.CompanyMajors!)
            .ThenInclude(cm => cm.Major)
            .Include(jp => jp.Applications!)
            .ThenInclude(a => a.User)
            .FirstOrDefaultAsync(jp => jp.Id == id && !jp.IsDeleted);
    }

    public async Task<IEnumerable<JobPosting>> GetActiveJobPostingsAsync()
    {
        return await _dbSet
            .Include(jp => jp.Company)
            .Where(jp => jp.IsActive && !jp.IsDeleted && jp.Deadline > DateTime.UtcNow)
            .OrderByDescending(jp => jp.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<JobPosting>> GetJobPostingsByCompanyAsync(int companyId)
    {
        return await _dbSet
            .Include(jp => jp.Company)
            .Include(jp => jp.Applications!)
            .ThenInclude(a => a.User)
            .Where(jp => jp.CompanyId == companyId && !jp.IsDeleted)
            .OrderByDescending(jp => jp.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<JobPosting>> FilterJobPostingsAsync(
        int? companyId, 
        string? level, 
        string? location, 
        DateTime? fromDate)
    {
        var query = _dbSet
            .Include(jp => jp.Company)
            .Where(jp => jp.IsActive && !jp.IsDeleted && jp.Deadline > DateTime.UtcNow);

        if (companyId.HasValue)
            query = query.Where(jp => jp.CompanyId == companyId.Value);

        if (!string.IsNullOrEmpty(level))
            query = query.Where(jp => jp.Level == level);

        if (!string.IsNullOrEmpty(location))
            query = query.Where(jp => jp.Location.Contains(location));

        if (fromDate.HasValue)
            query = query.Where(jp => jp.CreatedAt >= fromDate.Value);

        return await query
            .OrderByDescending(jp => jp.CreatedAt)
            .ToListAsync();
    }
}
