using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;
using PhoneSysteam.Application.DTOs.SignInDtos;
using PhoneSysteam.Application.Interfaces;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application.Services.RegisterServices;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IAppDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, IAppDbContext context, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto> GoogleLoginAsync(GoogleAuthDto dto)
    {
        var payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken, new GoogleJsonWebSignature.ValidationSettings());

        var user = await _context.Users.FirstOrDefaultAsync(u => u.GoogleId == payload.Subject);

        if (user == null)
        {
            await GoogleRegisterAsync(dto);
            user = await _context.Users.FirstOrDefaultAsync(u => u.GoogleId == payload.Subject);
        }

        var userTokenDto = new UserTokenDto
        {
            UserId = user.UserId,
            UserName = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role
        };

        var token = _tokenService.GenerateToken(userTokenDto);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.UserId,
            Token = refreshToken,
            ExpiryDate = DateTime.UtcNow.AddDays(7)
        };
        await _context.RefreshTokens.AddAsync(refreshTokenEntity);
        await _context.SaveChangesAsync(CancellationToken.None);

        var loginResponseDto = new LoginResponseDto
        {
            AccessToken = token,
            RefreshToken = refreshToken,
            TokenType = "Bearer",
            Expires = 60
        };

        return loginResponseDto;
    }

    public async Task<long> GoogleRegisterAsync(GoogleAuthDto dto)
    {
        var payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken, new GoogleJsonWebSignature.ValidationSettings());

        var user = await _context.Users.FirstOrDefaultAsync(u => u.GoogleId == payload.Subject);

        if (user != null)
        {
            return user.UserId;
        }

        user = new User
        {
            UserName = payload.Email.Split('@')[0],
            FirstName = payload.GivenName,
            LastName = payload.FamilyName,
            Email = payload.Email,
            GoogleId = payload.Subject,
            GoogleProfilePicture = payload.Picture,
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync(CancellationToken.None);
        return user.UserId;
    }

    public async Task<LoginResponseDto> LoginUserAsync(LoginDto userLoginDto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == userLoginDto.EmailOrUserName
                || u.UserName == userLoginDto.EmailOrUserName);

        if (user == null)
        {
            throw new Exception("UserName or password incorrect");
        }

        var checkUserPassword = PasswordHasher.Verify(userLoginDto.Password, user.PasswordHash, user.Salt);

        if (checkUserPassword == false)
        {
            throw new Exception("UserName or password incorrect");
        }

        var userTokenDto = new UserTokenDto
        {
            UserId = user.UserId,
            UserName = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role
        };

        var token = _tokenService.GenerateToken(userTokenDto);

        var refreshToken = _tokenService.GenerateRefreshToken();
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.UserId,
            Token = refreshToken,
            ExpiryDate = DateTime.UtcNow.AddDays(7)
        };
        await _context.RefreshTokens.AddAsync(refreshTokenEntity);
        await _context.SaveChangesAsync(CancellationToken.None);


        var loginResponseDto = new LoginResponseDto()
        {
            AccessToken = token,
            RefreshToken = refreshToken,
            TokenType = "Bearer",
            Expires = 60
        };

        return loginResponseDto;
    }

    public async Task<long> SignUpUserAsync(RegisterDto dto)
    {
        var tupleFromHasher = PasswordHasher.Hasher(dto.Password);

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            UserName = dto.UserName,
            Email = dto.Email,
            PasswordHash = tupleFromHasher.Hash,
            Salt = tupleFromHasher.Salt,
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow,
            GoogleId = string.Empty,
            GoogleProfilePicture = string.Empty
        };

        await _userRepository.AddAsync(user);

        return user.UserId;
    }
}