using RecruitmentOnlineWebsite.BLL.DTOs;
using RecruitmentOnlineWebsite.DAL.UnitOfWork;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.BLL.Services;

public class CVService : ICVService
{
    private readonly IUnitOfWork _unitOfWork;

    public CVService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CVDto?> GetCVByIdAsync(int id)
    {
        var cv = await _unitOfWork.CVs.GetCVWithDetailsAsync(id);
        if (cv == null)
            return null;

        return new CVDto
        {
            Id = cv.Id,
            Name = cv.Name,
            FilePath = cv.FilePath,
            FileName = cv.FileName,
            CreatedAt = cv.CreatedAt,
            UserId = cv.UserId,
            UserFullName = cv.User.FullName
        };
    }

    public async Task<IEnumerable<CVDto>> GetCVsByUserIdAsync(int userId)
    {
        var cvs = await _unitOfWork.CVs.GetCVsByUserIdAsync(userId);
        return cvs.Select(cv => new CVDto
        {
            Id = cv.Id,
            Name = cv.Name,
            FilePath = cv.FilePath,
            FileName = cv.FileName,
            CreatedAt = cv.CreatedAt,
            UserId = cv.UserId,
            UserFullName = cv.User?.FullName ?? ""
        });
    }

    public async Task<CVDto> CreateCVAsync(CreateCVDto createDto)
    {
        var cv = new CV
        {
            Name = createDto.Name,
            FilePath = createDto.FilePath,
            FileName = createDto.FileName,
            UserId = createDto.UserId
        };

        await _unitOfWork.CVs.AddAsync(cv);
        await _unitOfWork.SaveChangesAsync();

        return await GetCVByIdAsync(cv.Id) 
            ?? throw new InvalidOperationException("Failed to create CV");
    }

    public async Task<CVDto> UpdateCVAsync(int id, UpdateCVDto updateDto)
    {
        var cv = await _unitOfWork.CVs.GetByIdAsync(id);
        if (cv == null || cv.IsDeleted)
            throw new InvalidOperationException("CV not found");

        cv.Name = updateDto.Name;
        cv.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.CVs.Update(cv);
        await _unitOfWork.SaveChangesAsync();

        return await GetCVByIdAsync(id) 
            ?? throw new InvalidOperationException("Failed to update CV");
    }

    public async Task<bool> DeleteCVAsync(int id)
    {
        var cv = await _unitOfWork.CVs.GetByIdAsync(id);
        if (cv == null || cv.IsDeleted)
            return false;

        cv.IsDeleted = true;
        cv.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.CVs.Update(cv);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
