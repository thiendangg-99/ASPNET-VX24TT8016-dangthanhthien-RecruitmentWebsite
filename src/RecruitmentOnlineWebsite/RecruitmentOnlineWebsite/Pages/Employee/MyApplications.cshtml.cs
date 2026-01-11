using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Employee;

[Authorize(Roles = "Employee")]
public class MyApplicationsModel : PageModel
{
    private readonly IApplicationService _applicationService;

    public IEnumerable<ApplicationDto> Applications { get; set; } = new List<ApplicationDto>();

    public MyApplicationsModel(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Applications = await _applicationService.GetApplicationsByUserIdAsync(userId);
        return Page();
    }
}
