using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;
using BCrypt.Net;

namespace RecruitmentOnlineWebsite.Pages;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly IUserService _userService;
    private readonly ICVService _cvService;
    private readonly IApplicationService _applicationService;
    private readonly IWebHostEnvironment _environment;
    private const long MaxFileSize = 2 * 1024 * 1024; // 2MB

    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string? ErrorMessage { get; set; }
    
    // Statistics for Employee
    public int TotalCVs { get; set; }
    public int TotalApplications { get; set; }
    public int PendingApplications { get; set; }
    public int AcceptedApplications { get; set; }

    [BindProperty]
    public string FullName { get; set; } = string.Empty;

    [BindProperty]
    public string PhoneNumber { get; set; } = string.Empty;

    [BindProperty]
    public IFormFile? AvatarFile { get; set; }

    [BindProperty]
    public string? CurrentPassword { get; set; }

    [BindProperty]
    public string? NewPassword { get; set; }

    [BindProperty]
    public string? ConfirmPassword { get; set; }

    public ProfileModel(
        IUserService userService,
        ICVService cvService,
        IApplicationService applicationService,
        IWebHostEnvironment environment)
    {
        _userService = userService;
        _cvService = cvService;
        _applicationService = applicationService;
        _environment = environment;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _userService.GetUserByIdAsync(userId);

        if (user == null)
        {
            return RedirectToPage("/Login");
        }

        Email = user.Email;
        FullName = user.FullName;
        PhoneNumber = user.PhoneNumber;
        Role = user.Role;
        Avatar = user.Avatar;

        // Get statistics for Employee
        if (User.IsInRole("Employee"))
        {
            var cvs = await _cvService.GetCVsByUserIdAsync(userId);
            TotalCVs = cvs.Count();

            var applications = await _applicationService.GetApplicationsByUserIdAsync(userId);
            TotalApplications = applications.Count();
            PendingApplications = applications.Count(a => a.Status == "Pending");
            AcceptedApplications = applications.Count(a => a.Status == "Accepted");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        if (!ModelState.IsValid)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user != null)
            {
                Email = user.Email;
                Role = user.Role;
                Avatar = user.Avatar;
            }
            return Page();
        }

        try
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return RedirectToPage("/Login");
            }

            string? avatarPath = user.Avatar;

            // Handle avatar upload
            if (AvatarFile != null)
            {
                // Validate file type
                var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png" };
                if (!allowedTypes.Contains(AvatarFile.ContentType.ToLower()))
                {
                    ErrorMessage = "Chỉ chấp nhận file ảnh JPG hoặc PNG!";
                    Email = user.Email;
                    Role = user.Role;
                    Avatar = user.Avatar;
                    return Page();
                }

                // Validate file size
                if (AvatarFile.Length > MaxFileSize)
                {
                    ErrorMessage = "File quá lớn! Kích thước tối đa là 2MB.";
                    Email = user.Email;
                    Role = user.Role;
                    Avatar = user.Avatar;
                    return Page();
                }

                // Create uploads directory
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "avatars");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                // Generate unique filename
                var fileExtension = Path.GetExtension(AvatarFile.FileName);
                var uniqueFileName = $"Avatar_{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
                var filePath = Path.Combine(uploadsPath, uniqueFileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await AvatarFile.CopyToAsync(stream);
                }

                // Delete old avatar if exists
                if (!string.IsNullOrEmpty(user.Avatar))
                {
                    var oldAvatarPath = Path.Combine(_environment.WebRootPath, user.Avatar.TrimStart('/'));
                    if (System.IO.File.Exists(oldAvatarPath))
                    {
                        System.IO.File.Delete(oldAvatarPath);
                    }
                }

                avatarPath = $"/uploads/avatars/{uniqueFileName}";
            }

            // Handle password change
            string? newPasswordHash = null;
            if (!string.IsNullOrEmpty(CurrentPassword) || !string.IsNullOrEmpty(NewPassword))
            {
                if (string.IsNullOrEmpty(CurrentPassword))
                {
                    ErrorMessage = "Vui lòng nhập mật khẩu hiện tại!";
                    Email = user.Email;
                    Role = user.Role;
                    Avatar = user.Avatar;
                    return Page();
                }

                if (string.IsNullOrEmpty(NewPassword))
                {
                    ErrorMessage = "Vui lòng nhập mật khẩu mới!";
                    Email = user.Email;
                    Role = user.Role;
                    Avatar = user.Avatar;
                    return Page();
                }

                if (NewPassword != ConfirmPassword)
                {
                    ErrorMessage = "Mật khẩu xác nhận không khớp!";
                    Email = user.Email;
                    Role = user.Role;
                    Avatar = user.Avatar;
                    return Page();
                }

                // Verify current password
                if (!BCrypt.Net.BCrypt.Verify(CurrentPassword, user.PasswordHash))
                {
                    ErrorMessage = "Mật khẩu hiện tại không đúng!";
                    Email = user.Email;
                    Role = user.Role;
                    Avatar = user.Avatar;
                    return Page();
                }

                // Validate new password
                if (NewPassword.Length < 6)
                {
                    ErrorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự!";
                    Email = user.Email;
                    Role = user.Role;
                    Avatar = user.Avatar;
                    return Page();
                }

                newPasswordHash = BCrypt.Net.BCrypt.HashPassword(NewPassword);
            }

            // Update user
            var currentUser = await _userService.GetUserByIdAsync(userId);
            if (currentUser == null)
            {
                ErrorMessage = "Không tìm thấy người dùng.";
                return Page();
            }
            
            var updateDto = new UpdateUserDto
            {
                Email = currentUser.Email,
                FullName = FullName,
                PhoneNumber = PhoneNumber,
                Role = currentUser.Role,
                Avatar = avatarPath,
                PasswordHash = newPasswordHash,
                CompanyId = currentUser.CompanyId
            };

            await _userService.UpdateUserAsync(userId, updateDto);

            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi: {ex.Message}";
            var user = await _userService.GetUserByIdAsync(userId);
            if (user != null)
            {
                Email = user.Email;
                Role = user.Role;
                Avatar = user.Avatar;
            }
            return Page();
        }
    }
}
