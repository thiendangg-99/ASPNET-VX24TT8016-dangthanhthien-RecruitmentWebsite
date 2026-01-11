using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;

namespace RecruitmentOnlineWebsite.Pages.Admin;

[Authorize(Roles = "Admin")]
public class UsersModel : PageModel
{
    private readonly IUserService _userService;

    public IEnumerable<UserDto> Users { get; set; } = new List<UserDto>();
    public string? SelectedRole { get; set; }

    public UsersModel(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> OnGetAsync(string? role)
    {
        SelectedRole = role;

        if (string.IsNullOrEmpty(role))
        {
            Users = await _userService.GetAllUsersAsync();
        }
        else
        {
            Users = await _userService.GetUsersByRoleAsync(role);
        }

        return Page();
    }

    public async Task<IActionResult> OnGetToggleStatusAsync(int id)
    {
        await _userService.ToggleUserStatusAsync(id);
        TempData["SuccessMessage"] = "Đã cập nhật trạng thái người dùng!";
        return RedirectToPage();
    }
}
