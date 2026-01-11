using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace RecruitmentOnlineWebsite.Pages;

public class LogoutModel : PageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        // Add cache control headers to prevent back button issues
        Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";
        
        // Clear session first
        HttpContext.Session.Clear();
        
        // Clear authentication
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        
        // Set success message
        TempData["SuccessMessage"] = "Đăng xuất thành công!";
        
        // Redirect to home page with parameter to force reload
        return RedirectToPage("/Index");
    }
}
