using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.DAL.UnitOfWork;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.BLL.Services;

public class MajorService : IMajorService
{
    private readonly IUnitOfWork _unitOfWork;

    public MajorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MajorDto?> GetMajorByIdAsync(int id)
    {
        var major = await _unitOfWork.Majors.GetByIdAsync(id);
        if (major == null || major.IsDeleted)
            return null;

        return new MajorDto
        {
            Id = major.Id,
            Name = major.Name
        };
    }

    public async Task<IEnumerable<MajorDto>> GetAllMajorsAsync()
    {
        var majors = await _unitOfWork.Majors.GetAllAsync();
        return majors.Select(m => new MajorDto
        {
            Id = m.Id,
            Name = m.Name
        });
    }

    public async Task<MajorDto> CreateMajorAsync(MajorDto createDto)
    {
        var major = new Major
        {
            Name = createDto.Name
        };

        await _unitOfWork.Majors.AddAsync(major);
        await _unitOfWork.SaveChangesAsync();

        return await GetMajorByIdAsync(major.Id) 
            ?? throw new InvalidOperationException("Failed to create major");
    }

    public async Task<MajorDto> UpdateMajorAsync(MajorDto updateDto)
    {
        var major = await _unitOfWork.Majors.GetByIdAsync(updateDto.Id);
        if (major == null || major.IsDeleted)
            throw new InvalidOperationException("Major not found");

        major.Name = updateDto.Name;
        major.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Majors.Update(major);
        await _unitOfWork.SaveChangesAsync();

        return await GetMajorByIdAsync(updateDto.Id) 
            ?? throw new InvalidOperationException("Failed to update major");
    }

    public async Task<bool> DeleteMajorAsync(int id)
    {
        var major = await _unitOfWork.Majors.GetByIdAsync(id);
        if (major == null || major.IsDeleted)
            return false;

        major.IsDeleted = true;
        major.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Majors.Update(major);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
