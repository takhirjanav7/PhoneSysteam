using Microsoft.IdentityModel.Tokens;
using PhoneSysteam.Application.DTOs.SignInDtos;
using PhoneSysteam.Application.Services.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PhoneSysteam.Application.Services.RegisterServices;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;

    public TokenService(JwtSettings jwtSettings)
    {
        _jwtSettings = jwtSettings;
    }

    public string GenerateToken(UserTokenDto tokenDto)
    {
        var IdentityClaims = new Claim[]
        {
            new Claim("UserId",tokenDto.UserId.ToString()),
            new Claim("FirstName",tokenDto.FirstName.ToString()),
            new Claim("LastName",tokenDto.LastName.ToString()),
            new Claim("UserName",tokenDto.UserName.ToString()),
            new Claim(ClaimTypes.Role,tokenDto.Role.ToString()),
            new Claim(ClaimTypes.Email,tokenDto.Email.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var keyCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiresHours = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresInMinutes);
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: IdentityClaims,
            expires: expiresHours,
            signingCredentials: keyCredentials
            );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}