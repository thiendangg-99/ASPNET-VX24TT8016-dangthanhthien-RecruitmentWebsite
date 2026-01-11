using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;

namespace RecruitmentOnlineWebsite.Pages;

public class RegisterModel : PageModel
{
    private readonly IAuthService _authService;

    [BindProperty]
    public CreateUserDto CreateUserDto { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public RegisterModel(IAuthService authService)
    {
        _authService = authService;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        try
        {
            // Force role to Employee for this registration page
            CreateUserDto.Role = "Employee";
            
            var user = await _authService.RegisterAsync(CreateUserDto);
            TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToPage("/Login");
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
