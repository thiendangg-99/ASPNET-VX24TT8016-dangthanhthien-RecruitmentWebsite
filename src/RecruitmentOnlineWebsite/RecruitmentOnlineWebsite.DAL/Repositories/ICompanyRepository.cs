using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public interface ICompanyRepository : IGenericRepository<Company>
{
    Task<Company?> GetCompanyWithMajorsAsync(int id);
    Task<IEnumerable<Company>> GetAllWithMajorsAsync();
}
