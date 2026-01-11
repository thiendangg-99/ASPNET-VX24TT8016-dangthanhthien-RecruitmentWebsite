using Microsoft.EntityFrameworkCore;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public class CVRepository : GenericRepository<CV>, ICVRepository
{
    public CVRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CV>> GetCVsByUserIdAsync(int userId)
    {
        return await _dbSet
            .Where(cv => cv.UserId == userId && !cv.IsDeleted)
            .OrderByDescending(cv => cv.CreatedAt)
            .ToListAsync();
    }

    public async Task<CV?> GetCVWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(cv => cv.User)
            .Include(cv => cv.Applications!)
            .ThenInclude(a => a.JobPosting)
            .FirstOrDefaultAsync(cv => cv.Id == id && !cv.IsDeleted);
    }
}
