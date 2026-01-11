using Microsoft.EntityFrameworkCore;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public class MajorRepository : GenericRepository<Major>, IMajorRepository
{
    public MajorRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Major>> GetMajorsWithCompaniesAsync()
    {
        return await _dbSet
            .Include(m => m.CompanyMajors!)
            .ThenInclude(cm => cm.Company)
            .Where(m => !m.IsDeleted)
            .ToListAsync();
    }
}
