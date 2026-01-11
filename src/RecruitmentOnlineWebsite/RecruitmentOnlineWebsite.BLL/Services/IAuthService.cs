using RecruitmentOnlineWebsite.BLL.DTOs;

namespace RecruitmentOnlineWebsite.BLL.Services;

public interface IAuthService
{
    Task<UserDto?> LoginAsync(LoginDto loginDto);
    Task<UserDto> RegisterAsync(CreateUserDto createUserDto);
    Task<bool> EmailExistsAsync(string email);
}
