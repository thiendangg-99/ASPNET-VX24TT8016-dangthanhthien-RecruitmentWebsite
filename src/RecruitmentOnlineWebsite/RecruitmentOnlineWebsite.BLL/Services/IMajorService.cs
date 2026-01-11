using RecruitmentOnlineWebsite.BLL.DTOs;

namespace RecruitmentOnlineWebsite.BLL.Services;

public interface IMajorService
{
    Task<MajorDto?> GetMajorByIdAsync(int id);
    Task<IEnumerable<MajorDto>> GetAllMajorsAsync();
    Task<MajorDto> CreateMajorAsync(MajorDto createDto);
    Task<MajorDto> UpdateMajorAsync(MajorDto updateDto);
    Task<bool> DeleteMajorAsync(int id);
}
