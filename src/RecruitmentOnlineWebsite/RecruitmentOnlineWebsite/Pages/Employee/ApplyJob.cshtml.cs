using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Employee;

[Authorize(Roles = "Employee")]
public class ApplyJobModel : PageModel
{
    private readonly IJobPostingService _jobPostingService;
    private readonly ICVService _cvService;
    private readonly IApplicationService _applicationService;

    public JobPostingDto? Job { get; set; }
    public IEnumerable<CVDto> UserCVs { get; set; } = new List<CVDto>();
    public bool HasApplied { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty]
    public int JobPostingId { get; set; }

    [BindProperty]
    public int CVId { get; set; }

    [BindProperty]
    public string CoverLetter { get; set; } = string.Empty;

    public ApplyJobModel(
        IJobPostingService jobPostingService,
        ICVService cvService,
        IApplicationService applicationService)
    {
        _jobPostingService = jobPostingService;
        _cvService = cvService;
        _applicationService = applicationService;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        Job = await _jobPostingService.GetJobPostingByIdAsync(id);
        if (Job == null)
        {
            return Page();
        }

        // Check if already applied
        HasApplied = await _applicationService.HasUserAppliedToJobAsync(userId, id);
        if (HasApplied)
        {
            return Page();
        }

        // Get user's CVs
        UserCVs = await _cvService.GetCVsByUserIdAsync(userId);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (!ModelState.IsValid)
        {
            Job = await _jobPostingService.GetJobPostingByIdAsync(JobPostingId);
            UserCVs = await _cvService.GetCVsByUserIdAsync(userId);
            return Page();
        }

        try
        {
            var createApplicationDto = new CreateApplicationDto
            {
                JobPostingId = JobPostingId,
                UserId = userId,
                CVId = CVId,
                CoverLetter = CoverLetter
            };

            await _applicationService.CreateApplicationAsync(createApplicationDto);

            TempData["SuccessMessage"] = "Ứng tuyển thành công! Nhà tuyển dụng sẽ xem xét hồ sơ của bạn.";
            return RedirectToPage("/Employee/MyApplications");
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
            Job = await _jobPostingService.GetJobPostingByIdAsync(JobPostingId);
            UserCVs = await _cvService.GetCVsByUserIdAsync(userId);
            return Page();
        }
    }
}
