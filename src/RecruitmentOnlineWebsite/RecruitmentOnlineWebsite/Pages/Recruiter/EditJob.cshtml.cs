using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Recruiter;

[Authorize(Roles = "Recruiter")]
public class EditJobModel : PageModel
{
    private readonly IJobPostingService _jobPostingService;

    public JobPostingDto? Job { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty]
    public int JobId { get; set; }

    [BindProperty]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    public string Description { get; set; } = string.Empty;

    [BindProperty]
    public string Requirements { get; set; } = string.Empty;

    [BindProperty]
    public string Salary { get; set; } = string.Empty;

    [BindProperty]
    public string Location { get; set; } = string.Empty;

    [BindProperty]
    public string Level { get; set; } = string.Empty;

    [BindProperty]
    public DateTime Deadline { get; set; }

    public EditJobModel(IJobPostingService jobPostingService)
    {
        _jobPostingService = jobPostingService;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var companyIdClaim = User.FindFirstValue("CompanyId");
        if (string.IsNullOrEmpty(companyIdClaim))
        {
            ErrorMessage = "Bạn chưa được gán vào công ty nào.";
            return Page();
        }
        
        var companyId = int.Parse(companyIdClaim);
        
        Job = await _jobPostingService.GetJobPostingByIdAsync(id);
        
        if (Job == null || Job.CompanyId != companyId)
        {
            return Page();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Job = await _jobPostingService.GetJobPostingByIdAsync(JobId);
            return Page();
        }

        try
        {
            var companyIdClaim = User.FindFirstValue("CompanyId");
            if (string.IsNullOrEmpty(companyIdClaim))
            {
                ErrorMessage = "Bạn chưa được gán vào công ty nào.";
                Job = await _jobPostingService.GetJobPostingByIdAsync(JobId);
                return Page();
            }
            
            var companyId = int.Parse(companyIdClaim);
            
            // Verify ownership
            var existingJob = await _jobPostingService.GetJobPostingByIdAsync(JobId);
            if (existingJob == null || existingJob.CompanyId != companyId)
            {
                ErrorMessage = "Không có quyền chỉnh sửa tin tuyển dụng này!";
                return Page();
            }

            var jobPostingDto = new JobPostingDto
            {
                Id = JobId,
                CompanyId = companyId,
                Title = Title,
                Description = Description,
                Requirements = Requirements,
                Salary = Salary,
                Location = Location,
                Level = Level,
                Deadline = DateTime.SpecifyKind(Deadline, DateTimeKind.Utc),
                IsActive = existingJob.IsActive
            };

            await _jobPostingService.UpdateJobPostingAsync(jobPostingDto);

            TempData["SuccessMessage"] = "Cập nhật tin tuyển dụng thành công!";
            return RedirectToPage("/Recruiter/Jobs");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi: {ex.Message}";
            Job = await _jobPostingService.GetJobPostingByIdAsync(JobId);
            return Page();
        }
    }
}
