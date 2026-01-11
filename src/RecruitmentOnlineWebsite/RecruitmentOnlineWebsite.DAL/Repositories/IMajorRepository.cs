using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public interface IMajorRepository : IGenericRepository<Major>
{
    Task<IEnumerable<Major>> GetMajorsWithCompaniesAsync();
}
