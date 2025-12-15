using Microsoft.EntityFrameworkCore;
using PhoneSysteam.Application.DTOs.PhoneDtos;
using PhoneSysteam.Application.DTOs.SignInDtos;
using PhoneSysteam.Application.DTOs.UserDtos;
using PhoneSysteam.Application.Interfaces;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application.Services;

public class UserService : IUserService
{
    private readonly IAppDbContext _context;
    private readonly IUserRepository _userRepository;

    public UserService(IAppDbContext context, IUserRepository userRepository)
    {
        _userRepository = userRepository;
        _context = context;
    }

    public async Task<CreateUserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        var user = new User
        {
            FirstName = createUserDto.FirstName,
            LastName = createUserDto.LastName,
            UserName = createUserDto.UserName,
            Email = createUserDto.Email,
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(CancellationToken.None);

        return createUserDto;
    }

    public async Task<bool> DeleteUserAsync(long userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return false;
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync(CancellationToken.None);
        return true;
    }

    public async Task<List<UserTokenDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return users.Select(u => new UserTokenDto
        {
            UserId = u.UserId,
            UserName = u.UserName,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            Role = u.Role,
            Phones = u.Phones.Select(p => new PhoneResponseDto
            {
                PhoneId = p.PhoneId,
                Name = p.Name,
                Model = p.Model,
                Color = p.Color,
                CountryMadeIn = p.CountryMadeIn,
            }).ToList()
        }).ToList();
    }

    public async Task<UserTokenDto?> GetByIdAsync(long id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        return new UserTokenDto
        {
            UserId = user.UserId,
            UserName = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phones = user.Phones.Select(p => new PhoneResponseDto
            {
                PhoneId = p.PhoneId,
                Model = p.Model,
                Name = p.Name,
                Color = p.Color,
                CountryMadeIn = p.CountryMadeIn,
                UserId = user.UserId
            }).ToList()
        };
    }

    public async Task<string> GetEmailAsync(long userId)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            throw new Exception("User not found");
        }

        return user.Email;
    }

    public async Task SetRoleAsync(long userId, UserRole role)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            throw new Exception("User not found");
        }

        user.Role = role;
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task<UpdateUserDto> UpdateUserAsync(UpdateUserDto updateUserDto)
    {
        var user = await _context.Users.FindAsync(updateUserDto.UserId);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        user.FirstName = updateUserDto.FirstName;
        user.LastName = updateUserDto.LastName;
        user.UserName = updateUserDto.UserName;
        user.Email = updateUserDto.Email;

        await _context.SaveChangesAsync(CancellationToken.None);
        return updateUserDto;
    }

    public async Task<bool> UserExistsAsync(long userId)
    {
        return await _context.Users.AnyAsync(u => u.UserId == userId);
    }
}