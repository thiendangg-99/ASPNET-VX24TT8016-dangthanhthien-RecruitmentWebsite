using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;

namespace RecruitmentOnlineWebsite.Pages;

public class LoginModel : PageModel
{
    private readonly IAuthService _authService;

    [BindProperty]
    public LoginDto LoginDto { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public LoginModel(IAuthService authService)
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

        var user = await _authService.LoginAsync(LoginDto);

        if (user == null)
        {
            ErrorMessage = "Email hoặc mật khẩu không chính xác";
            return Page();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("FullName", user.FullName)
        };

        if (user.CompanyId.HasValue)
        {
            claims.Add(new Claim("CompanyId", user.CompanyId.Value.ToString()));
        }

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        // Redirect based on role
        return user.Role switch
        {
            "Admin" => RedirectToPage("/Admin/Dashboard"),
            "Recruiter" => RedirectToPage("/Recruiter/Jobs"),
            "Employee" => RedirectToPage("/Index"),
            _ => RedirectToPage("/Index")
        };
    }
}
