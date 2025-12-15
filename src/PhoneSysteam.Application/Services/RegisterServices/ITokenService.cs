using PhoneSysteam.Application.DTOs.SignInDtos;

namespace PhoneSysteam.Application.Services.RegisterServices;

public interface ITokenService
{
    public string GenerateToken(UserTokenDto tokenDto);
    public string GenerateRefreshToken();
} 