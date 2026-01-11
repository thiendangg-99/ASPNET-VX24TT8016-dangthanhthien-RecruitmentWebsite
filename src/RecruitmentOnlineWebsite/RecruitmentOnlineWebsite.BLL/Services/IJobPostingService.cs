using RecruitmentOnlineWebsite.BLL.DTOs;

namespace RecruitmentOnlineWebsite.BLL.Services;

public interface IJobPostingService
{
    Task<JobPostingDto?> GetJobPostingByIdAsync(int id);
    Task<IEnumerable<JobPostingDto>> GetAllJobPostingsAsync();
    Task<IEnumerable<JobPostingDto>> GetActiveJobPostingsAsync();
    Task<IEnumerable<JobPostingDto>> GetJobPostingsByCompanyIdAsync(int companyId);
    Task<IEnumerable<JobPostingDto>> FilterJobPostingsAsync(JobFilterDto filter);
    Task<JobPostingDto> CreateJobPostingAsync(JobPostingDto createDto);
    Task<JobPostingDto> UpdateJobPostingAsync(JobPostingDto updateDto);
    Task<bool> DeleteJobPostingAsync(int id);
    Task<bool> ToggleJobPostingStatusAsync(int id);
}
