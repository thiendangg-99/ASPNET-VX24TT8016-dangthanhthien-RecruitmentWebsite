using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.DAL.UnitOfWork;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.BLL.Services;

public class JobPostingService : IJobPostingService
{
    private readonly IUnitOfWork _unitOfWork;

    public JobPostingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<JobPostingDto?> GetJobPostingByIdAsync(int id)
    {
        var job = await _unitOfWork.JobPostings.GetJobPostingWithDetailsAsync(id);
        if (job == null)
            return null;

        return new JobPostingDto
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Requirements = job.Requirements,
            Salary = job.Salary,
            Location = job.Location,
            Level = job.Level,
            Deadline = job.Deadline,
            IsActive = job.IsActive,
            CreatedAt = job.CreatedAt,
            CompanyId = job.CompanyId,
            CompanyName = job.Company.Name,
            CompanyLogo = job.Company.Logo,
            ApplicationCount = job.Applications?.Count ?? 0
        };
    }

    public async Task<IEnumerable<JobPostingDto>> GetAllJobPostingsAsync()
    {
        var jobs = await _unitOfWork.JobPostings.GetAllAsync();
        return jobs.Where(j => !j.IsDeleted).Select(MapToDto);
    }

    public async Task<IEnumerable<JobPostingDto>> GetActiveJobPostingsAsync()
    {
        var jobs = await _unitOfWork.JobPostings.GetActiveJobPostingsAsync();
        return jobs.Select(MapToDto);
    }

    public async Task<IEnumerable<JobPostingDto>> GetJobPostingsByCompanyIdAsync(int companyId)
    {
        var jobs = await _unitOfWork.JobPostings.GetJobPostingsByCompanyAsync(companyId);
        return jobs.Select(MapToDto);
    }

    public async Task<IEnumerable<JobPostingDto>> FilterJobPostingsAsync(JobFilterDto filter)
    {
        var jobs = await _unitOfWork.JobPostings.FilterJobPostingsAsync(
            filter.CompanyId,
            filter.Level,
            filter.Location,
            filter.FromDate
        );
        return jobs.Select(MapToDto);
    }

    public async Task<JobPostingDto> CreateJobPostingAsync(JobPostingDto createDto)
    {
        var job = new JobPosting
        {
            Title = createDto.Title,
            Description = createDto.Description,
            Requirements = createDto.Requirements,
            Salary = createDto.Salary,
            Location = createDto.Location,
            Level = createDto.Level,
            Deadline = createDto.Deadline,
            CompanyId = createDto.CompanyId,
            IsActive = true
        };

        await _unitOfWork.JobPostings.AddAsync(job);
        await _unitOfWork.SaveChangesAsync();

        return await GetJobPostingByIdAsync(job.Id) 
            ?? throw new InvalidOperationException("Failed to create job posting");
    }

    public async Task<JobPostingDto> UpdateJobPostingAsync(JobPostingDto updateDto)
    {
        var job = await _unitOfWork.JobPostings.GetByIdAsync(updateDto.Id);
        if (job == null || job.IsDeleted)
            throw new InvalidOperationException("Job posting not found");

        job.Title = updateDto.Title;
        job.Description = updateDto.Description;
        job.Requirements = updateDto.Requirements;
        job.Salary = updateDto.Salary;
        job.Location = updateDto.Location;
        job.Level = updateDto.Level;
        job.Deadline = updateDto.Deadline;
        job.IsActive = updateDto.IsActive;
        job.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.JobPostings.Update(job);
        await _unitOfWork.SaveChangesAsync();

        return await GetJobPostingByIdAsync(updateDto.Id) 
            ?? throw new InvalidOperationException("Failed to update job posting");
    }

    public async Task<bool> DeleteJobPostingAsync(int id)
    {
        var job = await _unitOfWork.JobPostings.GetByIdAsync(id);
        if (job == null || job.IsDeleted)
            return false;

        job.IsDeleted = true;
        job.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.JobPostings.Update(job);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ToggleJobPostingStatusAsync(int id)
    {
        var job = await _unitOfWork.JobPostings.GetByIdAsync(id);
        if (job == null || job.IsDeleted)
            return false;

        job.IsActive = !job.IsActive;
        job.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.JobPostings.Update(job);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private JobPostingDto MapToDto(JobPosting job)
    {
        return new JobPostingDto
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Requirements = job.Requirements,
            Salary = job.Salary,
            Location = job.Location,
            Level = job.Level,
            Deadline = job.Deadline,
            IsActive = job.IsActive,
            CreatedAt = job.CreatedAt,
            CompanyId = job.CompanyId,
            CompanyName = job.Company?.Name ?? "",
            CompanyLogo = job.Company?.Logo,
            ApplicationCount = job.Applications?.Count ?? 0
        };
    }
}
