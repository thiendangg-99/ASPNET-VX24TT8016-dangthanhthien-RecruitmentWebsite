using Microsoft.EntityFrameworkCore;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public class CompanyRepository : GenericRepository<Company>, ICompanyRepository
{
    public CompanyRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Company?> GetCompanyWithMajorsAsync(int id)
    {
        return await _dbSet
            .Include(c => c.CompanyMajors!)
            .ThenInclude(cm => cm.Major)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
    }

    public async Task<IEnumerable<Company>> GetAllWithMajorsAsync()
    {
        return await _dbSet
            .Include(c => c.CompanyMajors!)
            .ThenInclude(cm => cm.Major)
            .Where(c => !c.IsDeleted)
            .ToListAsync();
    }
}
