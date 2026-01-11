using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages;

public class JobDetailModel : PageModel
{
    private readonly IJobPostingService _jobPostingService;
    private readonly IApplicationService _applicationService;

    public JobPostingDto? Job { get; set; }
    public bool HasApplied { get; set; }

    public JobDetailModel(IJobPostingService jobPostingService, IApplicationService applicationService)
    {
        _jobPostingService = jobPostingService;
        _applicationService = applicationService;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Job = await _jobPostingService.GetJobPostingByIdAsync(id);

        if (Job == null)
        {
            return Page();
        }

        // Check if user already applied
        if (User.Identity?.IsAuthenticated == true && User.IsInRole("Employee"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            HasApplied = await _applicationService.HasUserAppliedToJobAsync(userId, id);
        }

        return Page();
    }
}
