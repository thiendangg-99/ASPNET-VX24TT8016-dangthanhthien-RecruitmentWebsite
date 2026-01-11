using RecruitmentOnlineWebsite.BLL.DTOs;

namespace RecruitmentOnlineWebsite.BLL.Services;

public interface ICompanyService
{
    Task<CompanyDto?> GetCompanyByIdAsync(int id);
    Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
    Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createCompanyDto);
    Task<CompanyDto> UpdateCompanyAsync(int id, UpdateCompanyDto updateCompanyDto);
    Task<bool> DeleteCompanyAsync(int id);
}
