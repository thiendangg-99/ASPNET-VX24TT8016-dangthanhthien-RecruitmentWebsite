using Microsoft.EntityFrameworkCore.Storage;
using RecruitmentOnlineWebsite.DAL.Repositories;

namespace RecruitmentOnlineWebsite.DAL.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public IUserRepository Users { get; }
    public ICompanyRepository Companies { get; }
    public IMajorRepository Majors { get; }
    public IJobPostingRepository JobPostings { get; }
    public ICVRepository CVs { get; }
    public IApplicationRepository Applications { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Users = new UserRepository(_context);
        Companies = new CompanyRepository(_context);
        Majors = new MajorRepository(_context);
        JobPostings = new JobPostingRepository(_context);
        CVs = new CVRepository(_context);
        Applications = new ApplicationRepository(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
