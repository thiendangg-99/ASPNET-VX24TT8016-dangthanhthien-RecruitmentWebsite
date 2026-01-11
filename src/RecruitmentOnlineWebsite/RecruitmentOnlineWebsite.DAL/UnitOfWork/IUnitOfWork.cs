using RecruitmentOnlineWebsite.DAL.Repositories;

namespace RecruitmentOnlineWebsite.DAL.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    ICompanyRepository Companies { get; }
    IMajorRepository Majors { get; }
    IJobPostingRepository JobPostings { get; }
    ICVRepository CVs { get; }
    IApplicationRepository Applications { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
