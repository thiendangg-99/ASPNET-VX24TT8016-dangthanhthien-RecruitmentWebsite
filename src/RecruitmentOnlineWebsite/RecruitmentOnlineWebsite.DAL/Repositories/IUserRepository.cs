using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetUsersByRoleAsync(string role);
}
