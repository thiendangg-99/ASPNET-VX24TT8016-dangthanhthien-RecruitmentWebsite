using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;

namespace RecruitmentOnlineWebsite.Pages.Admin;

[Authorize(Roles = "Admin")]
public class DashboardModel : PageModel
{
    private readonly IDashboardService _dashboardService;

    public DashboardStatsDto Stats { get; set; } = new();
    public int SelectedMonth { get; set; }
    public int SelectedYear { get; set; }

    public DashboardModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> OnGetAsync(int? month, int? year)
    {
    SelectedMonth = month ?? DateTime.UtcNow.Month;
    SelectedYear = year ?? DateTime.UtcNow.Year;

        Stats = await _dashboardService.GetDashboardStatsAsync(SelectedYear, SelectedMonth);

        return Page();
    }
}
