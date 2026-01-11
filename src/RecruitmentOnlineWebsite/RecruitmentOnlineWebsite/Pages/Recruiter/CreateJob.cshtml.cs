using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Recruiter;

[Authorize(Roles = "Recruiter")]
public class CreateJobModel : PageModel
{
    private readonly IJobPostingService _jobPostingService;

    public string? ErrorMessage { get; set; }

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
    public DateTime Deadline { get; set; } = DateTime.Now.AddDays(30);

    public CreateJobModel(IJobPostingService jobPostingService)
    {
        _jobPostingService = jobPostingService;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var companyIdClaim = User.FindFirstValue("CompanyId");
            if (string.IsNullOrEmpty(companyIdClaim))
            {
                ErrorMessage = "Bạn chưa được gán vào công ty nào.";
                return Page();
            }
            
            var companyId = int.Parse(companyIdClaim);

            var jobPostingDto = new JobPostingDto
            {
                CompanyId = companyId,
                Title = Title,
                Description = Description,
                Requirements = Requirements,
                Salary = Salary,
                Location = Location,
                Level = Level,
                Deadline = DateTime.SpecifyKind(Deadline, DateTimeKind.Utc),
                IsActive = true
            };

            await _jobPostingService.CreateJobPostingAsync(jobPostingDto);

            TempData["SuccessMessage"] = "Đăng tin tuyển dụng thành công!";
            return RedirectToPage("/Recruiter/Jobs");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi: {ex.Message}";
            return Page();
        }
    }
}
