using RecruitmentOnlineWebsite.BLL.DTOs;

namespace RecruitmentOnlineWebsite.BLL.Services;

public interface ICVService
{
    Task<CVDto?> GetCVByIdAsync(int id);
    Task<IEnumerable<CVDto>> GetCVsByUserIdAsync(int userId);
    Task<CVDto> CreateCVAsync(CreateCVDto createDto);
    Task<CVDto> UpdateCVAsync(int id, UpdateCVDto updateDto);
    Task<bool> DeleteCVAsync(int id);
}
