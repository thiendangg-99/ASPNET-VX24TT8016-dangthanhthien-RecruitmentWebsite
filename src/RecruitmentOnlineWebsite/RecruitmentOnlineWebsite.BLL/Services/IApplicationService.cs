using RecruitmentOnlineWebsite.BLL.DTOs;

namespace RecruitmentOnlineWebsite.BLL.Services;

public interface IApplicationService
{
    Task<ApplicationDto?> GetApplicationByIdAsync(int id);
    Task<IEnumerable<ApplicationDto>> GetApplicationsByUserIdAsync(int userId);
    Task<IEnumerable<ApplicationDto>> GetApplicationsByJobPostingIdAsync(int jobPostingId);
    Task<IEnumerable<ApplicationDto>> GetApplicationsByCompanyIdAsync(int companyId, int? jobId = null, string? status = null);
    Task<ApplicationDto> CreateApplicationAsync(CreateApplicationDto createDto);
    Task<ApplicationDto> UpdateApplicationStatusAsync(int id, string status);
    Task<bool> DeleteApplicationAsync(int id);
    Task<bool> HasUserAppliedToJobAsync(int userId, int jobPostingId);
}
