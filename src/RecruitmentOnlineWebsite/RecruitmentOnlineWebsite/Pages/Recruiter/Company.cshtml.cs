using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.Security.Claims;

namespace RecruitmentOnlineWebsite.Pages.Recruiter;

[Authorize(Roles = "Recruiter")]
public class CompanyModel : PageModel
{
    private readonly ICompanyService _companyService;
    private readonly IMajorService _majorService;
    private readonly IWebHostEnvironment _environment;
    private const long MaxFileSize = 2 * 1024 * 1024; // 2MB

    public CompanyDto? Company { get; set; }
    public IEnumerable<MajorDto> AllMajors { get; set; } = new List<MajorDto>();
    public string? ErrorMessage { get; set; }

    [BindProperty]
    public int CompanyId { get; set; }

    [BindProperty]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public string Description { get; set; } = string.Empty;

    [BindProperty]
    public string Address { get; set; } = string.Empty;

    [BindProperty]
    public string? Website { get; set; }

    [BindProperty]
    public string? EmployeeCount { get; set; }

    [BindProperty]
    public IFormFile? LogoFile { get; set; }

    [BindProperty]
    public List<int> SelectedMajors { get; set; } = new List<int>();

    public CompanyModel(
        ICompanyService companyService,
        IMajorService majorService,
        IWebHostEnvironment environment)
    {
        _companyService = companyService;
        _majorService = majorService;
        _environment = environment;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var companyIdClaim = User.FindFirstValue("CompanyId");
        if (string.IsNullOrEmpty(companyIdClaim))
        {
            ErrorMessage = "Bạn chưa được gán vào công ty nào.";
            AllMajors = await _majorService.GetAllMajorsAsync();
            return Page();
        }
        
        var companyId = int.Parse(companyIdClaim);
        
        Company = await _companyService.GetCompanyByIdAsync(companyId);
        AllMajors = await _majorService.GetAllMajorsAsync();

        if (Company == null)
        {
            return RedirectToPage("/Error");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var companyIdClaim = User.FindFirstValue("CompanyId");
        if (string.IsNullOrEmpty(companyIdClaim))
        {
            ErrorMessage = "Bạn chưa được gán vào công ty nào.";
            AllMajors = await _majorService.GetAllMajorsAsync();
            return Page();
        }
        
        var companyId = int.Parse(companyIdClaim);

        if (!ModelState.IsValid)
        {
            Company = await _companyService.GetCompanyByIdAsync(companyId);
            AllMajors = await _majorService.GetAllMajorsAsync();
            return Page();
        }

        try
        {
            var company = await _companyService.GetCompanyByIdAsync(companyId);
            if (company == null)
            {
                ErrorMessage = "Không tìm thấy công ty!";
                return Page();
            }

            string? logoPath = company.Logo;

            // Handle logo upload
            if (LogoFile != null)
            {
                // Validate file type
                var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png" };
                if (!allowedTypes.Contains(LogoFile.ContentType.ToLower()))
                {
                    ErrorMessage = "Chỉ chấp nhận file ảnh JPG hoặc PNG!";
                    Company = company;
                    AllMajors = await _majorService.GetAllMajorsAsync();
                    return Page();
                }

                // Validate file size
                if (LogoFile.Length > MaxFileSize)
                {
                    ErrorMessage = "File quá lớn! Kích thước tối đa là 2MB.";
                    Company = company;
                    AllMajors = await _majorService.GetAllMajorsAsync();
                    return Page();
                }

                // Create uploads directory
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "logos");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                // Generate unique filename
                var fileExtension = Path.GetExtension(LogoFile.FileName);
                var uniqueFileName = $"Logo_{companyId}_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
                var filePath = Path.Combine(uploadsPath, uniqueFileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await LogoFile.CopyToAsync(stream);
                }

                // Delete old logo if exists
                if (!string.IsNullOrEmpty(company.Logo))
                {
                    var oldLogoPath = Path.Combine(_environment.WebRootPath, company.Logo.TrimStart('/'));
                    if (System.IO.File.Exists(oldLogoPath))
                    {
                        System.IO.File.Delete(oldLogoPath);
                    }
                }

                logoPath = $"/uploads/logos/{uniqueFileName}";
            }

            // Update company
            var updateDto = new UpdateCompanyDto
            {
                Name = Name,
                Description = Description,
                Address = Address,
                Website = Website,
                EmployeeCount = EmployeeCount,
                Logo = logoPath,
                MajorIds = SelectedMajors
            };

            await _companyService.UpdateCompanyAsync(companyId, updateDto);

            TempData["SuccessMessage"] = "Cập nhật thông tin công ty thành công!";
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi: {ex.Message}";
            Company = await _companyService.GetCompanyByIdAsync(companyId);
            AllMajors = await _majorService.GetAllMajorsAsync();
            return Page();
        }
    }
}
