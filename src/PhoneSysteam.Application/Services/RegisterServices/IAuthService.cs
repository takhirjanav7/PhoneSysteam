using PhoneSysteam.Application.DTOs.SignInDtos;

namespace PhoneSysteam.Application.Services.RegisterServices;

public interface IAuthService
{
    Task<LoginResponseDto> GoogleLoginAsync(GoogleAuthDto dto);
    Task<long> GoogleRegisterAsync(GoogleAuthDto dto);
    Task<long> SignUpUserAsync(RegisterDto userCreateDto);
    Task<LoginResponseDto> LoginUserAsync(LoginDto userLoginDto);
}