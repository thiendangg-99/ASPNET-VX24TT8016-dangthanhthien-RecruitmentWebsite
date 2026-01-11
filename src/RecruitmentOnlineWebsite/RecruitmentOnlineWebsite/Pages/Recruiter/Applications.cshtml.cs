using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Recruiter;

[Authorize(Roles = "Recruiter")]
public class ApplicationsModel : PageModel
{
    private readonly IApplicationService _applicationService;
    private readonly IJobPostingService _jobPostingService;

    public IEnumerable<ApplicationDto> Applications { get; set; } = new List<ApplicationDto>();
    public IEnumerable<JobPostingDto> CompanyJobs { get; set; } = new List<JobPostingDto>();
    
    [BindProperty(SupportsGet = true)]
    public int? FilterJobId { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public string? FilterStatus { get; set; }

    public ApplicationsModel(
        IApplicationService applicationService,
        IJobPostingService jobPostingService)
    {
        _applicationService = applicationService;
        _jobPostingService = jobPostingService;
    }

    public async Task OnGetAsync()
    {
        var companyIdClaim = User.FindFirstValue("CompanyId");
        if (string.IsNullOrEmpty(companyIdClaim))
        {
            // Recruiter không có công ty
            CompanyJobs = new List<JobPostingDto>();
            Applications = new List<ApplicationDto>();
            return;
        }
        
        var companyId = int.Parse(companyIdClaim);

        // Get all company jobs for filter dropdown
        CompanyJobs = await _jobPostingService.GetJobPostingsByCompanyIdAsync(companyId);

        // Get applications based on filters
        Applications = await _applicationService.GetApplicationsByCompanyIdAsync(
            companyId, 
            FilterJobId, 
            FilterStatus);
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(int id, string status)
    {
        var companyIdClaim = User.FindFirstValue("CompanyId");
        if (string.IsNullOrEmpty(companyIdClaim))
        {
            return RedirectToPage();
        }
        
        var companyId = int.Parse(companyIdClaim);

        // Verify the application belongs to company's job posting
        var application = await _applicationService.GetApplicationByIdAsync(id);
        if (application == null)
        {
            return RedirectToPage();
        }

        var job = await _jobPostingService.GetJobPostingByIdAsync(application.JobPostingId);
        if (job == null || job.CompanyId != companyId)
        {
            return RedirectToPage();
        }

        await _applicationService.UpdateApplicationStatusAsync(id, status);

        TempData["SuccessMessage"] = $"Đã cập nhật trạng thái hồ sơ thành: {GetStatusText(status)}";
        return RedirectToPage(new { jobId = FilterJobId, status = FilterStatus });
    }

    private string GetStatusText(string status)
    {
        return status switch
        {
            "Pending" => "Chờ xử lý",
            "Reviewing" => "Đang xem xét",
            "Accepted" => "Đã chấp nhận",
            "Rejected" => "Đã từ chối",
            _ => status
        };
    }
}
