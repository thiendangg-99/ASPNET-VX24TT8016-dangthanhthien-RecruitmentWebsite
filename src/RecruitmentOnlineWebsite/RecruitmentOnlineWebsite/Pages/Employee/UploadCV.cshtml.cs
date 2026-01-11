using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Employee;

[Authorize(Roles = "Employee")]
public class UploadCVModel : PageModel
{
    private readonly ICVService _cvService;
    private readonly IWebHostEnvironment _environment;
    private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

    public string? ErrorMessage { get; set; }

    [BindProperty]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public IFormFile? CVFile { get; set; }

    public UploadCVModel(ICVService cvService, IWebHostEnvironment environment)
    {
        _cvService = cvService;
        _environment = environment;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (CVFile == null)
        {
            ErrorMessage = "Vui lòng chọn file CV!";
            return Page();
        }

        // Validate file type
        if (!CVFile.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase))
        {
            ErrorMessage = "Chỉ chấp nhận file PDF!";
            return Page();
        }

        // Validate file size
        if (CVFile.Length > MaxFileSize)
        {
            ErrorMessage = "File quá lớn! Kích thước tối đa là 5MB.";
            return Page();
        }

        try
        {
            // Create uploads directory if not exists
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "cvs");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            // Generate unique filename
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var fileExtension = Path.GetExtension(CVFile.FileName);
            var uniqueFileName = $"CV_{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
            var filePath = Path.Combine(uploadsPath, uniqueFileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await CVFile.CopyToAsync(stream);
            }

            // Save to database
            var cvDto = new CreateCVDto
            {
                UserId = userId,
                Name = Name,
                FileName = CVFile.FileName,
                FilePath = $"/uploads/cvs/{uniqueFileName}"
            };

            await _cvService.CreateCVAsync(cvDto);

            TempData["SuccessMessage"] = "Upload CV thành công!";
            return RedirectToPage("/Employee/MyCVs");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi khi upload CV: {ex.Message}";
            return Page();
        }
    }
}
