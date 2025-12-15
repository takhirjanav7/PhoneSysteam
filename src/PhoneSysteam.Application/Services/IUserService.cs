using PhoneSysteam.Application.DTOs.SignInDtos;
using PhoneSysteam.Application.DTOs.UserDtos;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application.Services;

public interface IUserService
{
    Task<CreateUserDto> CreateUserAsync(CreateUserDto createUserDto);
    Task<bool> UserExistsAsync(long userId);
    Task<string> GetEmailAsync(long userId);
    Task SetRoleAsync(long userId, UserRole role);
    Task<List<UserTokenDto>> GetAllUsersAsync();
    Task<UserTokenDto?> GetByIdAsync(long id);
    Task<UpdateUserDto> UpdateUserAsync(UpdateUserDto updateUserDto);
    Task<bool> DeleteUserAsync(long userId);
}
