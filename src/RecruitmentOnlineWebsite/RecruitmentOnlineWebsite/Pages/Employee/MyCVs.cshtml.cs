using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Employee;

[Authorize(Roles = "Employee")]
public class MyCVsModel : PageModel
{
    private readonly ICVService _cvService;

    public IEnumerable<CVDto> CVs { get; set; } = new List<CVDto>();

    public MyCVsModel(ICVService cvService)
    {
        _cvService = cvService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        CVs = await _cvService.GetCVsByUserIdAsync(userId);
        return Page();
    }

    public async Task<IActionResult> OnGetDeleteAsync(int id)
    {
        var cv = await _cvService.GetCVByIdAsync(id);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (cv == null || cv.UserId != userId)
        {
            return NotFound();
        }

        await _cvService.DeleteCVAsync(id);
        TempData["SuccessMessage"] = "Đã xóa CV thành công!";
        return RedirectToPage();
    }
}
