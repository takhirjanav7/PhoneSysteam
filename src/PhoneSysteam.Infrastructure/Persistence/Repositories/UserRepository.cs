using Microsoft.EntityFrameworkCore;
using PhoneSysteam.Application.Interfaces;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.Phones)  // User bilan telefonlar
            .ToListAsync();
    }
    public async Task<User?> GetByIdAsync(long id)
    {
        return await _context.Users
            .Include(u => u.Phones)  // User bilan uning telefonlarini olish
            .FirstOrDefaultAsync(u => u.UserId == id);
    }

    //public async Task<User?> GetByEmailAsync(string email)
    //{
    //    return await _context.Users
    //        .FirstOrDefaultAsync(u => u.Email == email);
    //}

    //public async Task<User?> GetByUserNameAsync(string username)
    //{
    //    return await _context.Users
    //        .FirstOrDefaultAsync(u => u.UserName == username);
    //}

    //public async Task<User?> GetByEmailOrUserNameAsync(string emailOrUsername)
    //{
    //    return await _context.Users
    //        .FirstOrDefaultAsync(u => u.Email == emailOrUsername || u.UserName == emailOrUsername);
    //}


    public async Task<User> AddAsync(User user)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateAsync(User user)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));

        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}