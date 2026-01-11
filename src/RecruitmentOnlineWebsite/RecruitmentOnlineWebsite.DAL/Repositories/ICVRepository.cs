using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public interface ICVRepository : IGenericRepository<CV>
{
    Task<IEnumerable<CV>> GetCVsByUserIdAsync(int userId);
    Task<CV?> GetCVWithDetailsAsync(int id);
}
