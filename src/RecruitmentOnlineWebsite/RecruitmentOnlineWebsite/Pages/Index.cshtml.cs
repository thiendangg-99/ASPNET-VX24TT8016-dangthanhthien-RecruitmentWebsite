using Microsoft.AspNetCore.Mvc.RazorPages;
using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.BLL.Services;

namespace RecruitmentOnlineWebsite.Pages;

public class IndexModel : PageModel
{
    private readonly IJobPostingService _jobPostingService;
    private readonly ICompanyService _companyService;

    public IEnumerable<JobPostingDto> JobPostings { get; set; } = new List<JobPostingDto>();
    public IEnumerable<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
    public JobFilterDto Filter { get; set; } = new();

    public IndexModel(IJobPostingService jobPostingService, ICompanyService companyService)
    {
        _jobPostingService = jobPostingService;
        _companyService = companyService;
    }

    public async Task OnGetAsync(int? companyId, string? level, string? location, DateTime? fromDate)
    {
        Companies = await _companyService.GetAllCompaniesAsync();

        Filter = new JobFilterDto
        {
            CompanyId = companyId,
            Level = level,
            Location = location,
            FromDate = fromDate
        };

        if (companyId.HasValue || !string.IsNullOrEmpty(level) || !string.IsNullOrEmpty(location) || fromDate.HasValue)
        {
            JobPostings = await _jobPostingService.FilterJobPostingsAsync(Filter);
        }
        else
        {
            JobPostings = await _jobPostingService.GetActiveJobPostingsAsync();
        }
    }
}
