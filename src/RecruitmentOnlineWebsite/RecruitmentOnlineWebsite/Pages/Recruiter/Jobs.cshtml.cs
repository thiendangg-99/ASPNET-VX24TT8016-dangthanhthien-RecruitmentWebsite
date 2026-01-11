using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Recruiter;

[Authorize(Roles = "Recruiter")]
public class JobsModel : PageModel
{
    private readonly IJobPostingService _jobPostingService;

    public IEnumerable<JobPostingDto> JobPostings { get; set; } = new List<JobPostingDto>();

    public JobsModel(IJobPostingService jobPostingService)
    {
        _jobPostingService = jobPostingService;
    }

    public async Task OnGetAsync()
    {
        var companyIdClaim = User.FindFirstValue("CompanyId");
        if (string.IsNullOrEmpty(companyIdClaim))
        {
            // Recruiter không có công ty
            JobPostings = new List<JobPostingDto>();
            return;
        }
        
        var companyId = int.Parse(companyIdClaim);
        JobPostings = await _jobPostingService.GetJobPostingsByCompanyIdAsync(companyId);
    }

    public async Task<IActionResult> OnPostToggleStatusAsync(int id)
    {
        var companyIdClaim = User.FindFirstValue("CompanyId");
        if (string.IsNullOrEmpty(companyIdClaim))
        {
            return RedirectToPage();
        }
        
        var companyId = int.Parse(companyIdClaim);
        
        var job = await _jobPostingService.GetJobPostingByIdAsync(id);
        if (job == null || job.CompanyId != companyId)
        {
            return RedirectToPage();
        }

        await _jobPostingService.ToggleJobPostingStatusAsync(id);
        
        TempData["SuccessMessage"] = job.IsActive ? "Đã đóng tin tuyển dụng!" : "Đã mở lại tin tuyển dụng!";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var companyIdClaim = User.FindFirstValue("CompanyId");
        if (string.IsNullOrEmpty(companyIdClaim))
        {
            return RedirectToPage();
        }
        
        var companyId = int.Parse(companyIdClaim);
        
        var job = await _jobPostingService.GetJobPostingByIdAsync(id);
        if (job == null || job.CompanyId != companyId)
        {
            return RedirectToPage();
        }

        await _jobPostingService.DeleteJobPostingAsync(id);
        
        TempData["SuccessMessage"] = "Đã xóa tin tuyển dụng thành công!";
        return RedirectToPage();
    }
}
