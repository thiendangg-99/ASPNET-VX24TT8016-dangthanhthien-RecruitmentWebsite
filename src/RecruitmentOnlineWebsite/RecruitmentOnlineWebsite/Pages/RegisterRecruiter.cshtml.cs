using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;
using System.ComponentModel.DataAnnotations;

namespace RecruitmentOnlineWebsite.Pages;

public class RegisterRecruiterModel : PageModel
{
    private readonly IAuthService _authService;
    private readonly ICompanyService _companyService;
    private readonly IMajorService _majorService;
    private readonly IUserService _userService;
    private readonly IWebHostEnvironment _environment;

    [BindProperty]
    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Họ và tên là bắt buộc")]
    public string FullName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string PhoneNumber { get; set; } = string.Empty;

    // Company Information
    [BindProperty]
    [Required(ErrorMessage = "Tên công ty là bắt buộc")]
    public string CompanyName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Mô tả công ty là bắt buộc")]
    public string CompanyDescription { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Địa chỉ công ty là bắt buộc")]
    public string CompanyAddress { get; set; } = string.Empty;

    [BindProperty]
    public string? CompanyWebsite { get; set; }

    [BindProperty]
    public string? EmployeeCount { get; set; }

    [BindProperty]
    public IFormFile? LogoFile { get; set; }

    [BindProperty]
    public List<int> SelectedMajorIds { get; set; } = new();

    public List<MajorDto> AllMajors { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public RegisterRecruiterModel(
        IAuthService authService,
        ICompanyService companyService,
        IMajorService majorService,
        IUserService userService,
        IWebHostEnvironment environment)
    {
        _authService = authService;
        _companyService = companyService;
        _majorService = majorService;
        _userService = userService;
        _environment = environment;
    }

    public async Task OnGetAsync()
    {
        AllMajors = (await _majorService.GetAllMajorsAsync()).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Load majors for re-display in case of error
        AllMajors = (await _majorService.GetAllMajorsAsync()).ToList();

        if (!ModelState.IsValid)
            return Page();

        // Validate at least one major selected
        if (SelectedMajorIds == null || !SelectedMajorIds.Any())
        {
            ErrorMessage = "Vui lòng chọn ít nhất một chuyên môn cho công ty.";
            return Page();
        }

        try
        {
            // 1. Handle logo upload
            string? logoPath = null;
            if (LogoFile != null)
            {
                // Validate file
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(LogoFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(extension))
                {
                    ErrorMessage = "Logo chỉ chấp nhận định dạng JPG, JPEG hoặc PNG.";
                    return Page();
                }

                if (LogoFile.Length > 2 * 1024 * 1024) // 2MB
                {
                    ErrorMessage = "Kích thước logo không được vượt quá 2MB.";
                    return Page();
                }

                // Save file
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "logos");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await LogoFile.CopyToAsync(fileStream);
                }

                logoPath = $"/uploads/logos/{uniqueFileName}";
            }

            // 2. Create company
            var createCompanyDto = new CreateCompanyDto
            {
                Name = CompanyName,
                Description = CompanyDescription,
                Address = CompanyAddress,
                Website = CompanyWebsite,
                EmployeeCount = EmployeeCount,
                Logo = logoPath,
                MajorIds = SelectedMajorIds
            };

            var company = await _companyService.CreateCompanyAsync(createCompanyDto);

            // 3. Register user as Recruiter
            var createUserDto = new CreateUserDto
            {
                Email = Email,
                Password = Password,
                FullName = FullName,
                PhoneNumber = PhoneNumber,
                Role = "Recruiter"
            };

            var user = await _authService.RegisterAsync(createUserDto);

            // 4. Update user with CompanyId
            var updateUserDto = new UpdateUserDto
            {
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                CompanyId = company.Id // Link user to company
            };

            await _userService.UpdateUserAsync(user.Id, updateUserDto);

            // 5. Redirect to login with success message
            TempData["SuccessMessage"] = $"Đăng ký thành công! Công ty '{company.Name}' đã được tạo. Vui lòng đăng nhập.";
            return RedirectToPage("/Login");
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
            return Page();
        }
    }
}
