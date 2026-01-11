using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.DAL.UnitOfWork;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.BLL.Services;

public class ApplicationService : IApplicationService
{
    private readonly IUnitOfWork _unitOfWork;

    public ApplicationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApplicationDto?> GetApplicationByIdAsync(int id)
    {
        var application = await _unitOfWork.Applications.GetApplicationWithDetailsAsync(id);
        if (application == null)
            return null;

        return MapToDto(application);
    }

    public async Task<IEnumerable<ApplicationDto>> GetApplicationsByUserIdAsync(int userId)
    {
        var applications = await _unitOfWork.Applications.GetApplicationsByUserIdAsync(userId);
        return applications.Select(MapToDto);
    }

    public async Task<IEnumerable<ApplicationDto>> GetApplicationsByJobPostingIdAsync(int jobPostingId)
    {
        var applications = await _unitOfWork.Applications.GetApplicationsByJobPostingIdAsync(jobPostingId);
        return applications.Select(MapToDto);
    }

    public async Task<IEnumerable<ApplicationDto>> GetApplicationsByCompanyIdAsync(int companyId, int? jobId = null, string? status = null)
    {
        var applications = await _unitOfWork.Applications.GetApplicationsByCompanyIdAsync(companyId);
        
        // Apply filters
        if (jobId.HasValue)
        {
            applications = applications.Where(a => a.JobPostingId == jobId.Value);
        }
        
        if (!string.IsNullOrEmpty(status))
        {
            applications = applications.Where(a => a.Status == status);
        }
        
        return applications.Select(MapToDto);
    }

    public async Task<ApplicationDto> CreateApplicationAsync(CreateApplicationDto createDto)
    {
        // Check if user already applied
        var hasApplied = await _unitOfWork.Applications.HasUserAppliedToJobAsync(
            createDto.UserId, 
            createDto.JobPostingId);

        if (hasApplied)
            throw new InvalidOperationException("You have already applied to this job");

        var application = new Application
        {
            CoverLetter = createDto.CoverLetter,
            JobPostingId = createDto.JobPostingId,
            UserId = createDto.UserId,
            CVId = createDto.CVId,
            Status = "Pending"
        };

        await _unitOfWork.Applications.AddAsync(application);
        await _unitOfWork.SaveChangesAsync();

        return await GetApplicationByIdAsync(application.Id) 
            ?? throw new InvalidOperationException("Failed to create application");
    }

    public async Task<ApplicationDto> UpdateApplicationStatusAsync(int id, string status)
    {
        var application = await _unitOfWork.Applications.GetByIdAsync(id);
        if (application == null || application.IsDeleted)
            throw new InvalidOperationException("Application not found");

        application.Status = status;
        application.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Applications.Update(application);
        await _unitOfWork.SaveChangesAsync();

        return await GetApplicationByIdAsync(id) 
            ?? throw new InvalidOperationException("Failed to update application");
    }

    public async Task<bool> DeleteApplicationAsync(int id)
    {
        var application = await _unitOfWork.Applications.GetByIdAsync(id);
        if (application == null || application.IsDeleted)
            return false;

        application.IsDeleted = true;
        application.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Applications.Update(application);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> HasUserAppliedToJobAsync(int userId, int jobPostingId)
    {
        return await _unitOfWork.Applications.HasUserAppliedToJobAsync(userId, jobPostingId);
    }

    private ApplicationDto MapToDto(Application application)
    {
        return new ApplicationDto
        {
            Id = application.Id,
            CoverLetter = application.CoverLetter,
            Status = application.Status,
            CreatedAt = application.CreatedAt,
            JobPostingId = application.JobPostingId,
            JobTitle = application.JobPosting?.Title ?? "",
            CompanyName = application.JobPosting?.Company?.Name ?? "",
            UserId = application.UserId,
            UserFullName = application.User?.FullName ?? "",
            UserEmail = application.User?.Email ?? "",
            UserPhoneNumber = application.User?.PhoneNumber ?? "",
            CVId = application.CVId,
            CVName = application.CV?.Name ?? "",
            CVFilePath = application.CV?.FilePath ?? ""
        };
    }
}
