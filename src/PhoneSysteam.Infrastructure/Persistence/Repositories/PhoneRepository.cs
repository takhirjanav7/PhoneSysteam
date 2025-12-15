using Microsoft.EntityFrameworkCore;
using PhoneSysteam.Application.Interfaces;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Infrastructure.Persistence.Repositories;

public class PhoneRepository : IPhoneRepository
{
    private readonly AppDbContext _context;

    public PhoneRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Phone?> GetByIdAsync(long id) => 
        await _context.Phones.Include(p => p.User).FirstOrDefaultAsync(p => p.PhoneId == id);

    public async Task<List<Phone>> GetByUserIdAsync(long userId)
    {
        return await _context.Phones
            .Where(p => p.UserId == userId)
            .ToListAsync();
    }

    public async Task<Phone> AddAsync(Phone phone)
    {
        _context.Phones.Add(phone);
        await _context.SaveChangesAsync();
        return phone;
    }

    public async Task<Phone> UpdateAsync(Phone phone)
    {
        _context.Phones.Update(phone);
        await _context.SaveChangesAsync();
        return phone;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var phone = await _context.Phones.FirstOrDefaultAsync(x => x.PhoneId == id);
        if (phone is null)
            return false;

        _context.Phones.Remove(phone);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Phone>> GetAllAsync() =>
       await _context.Phones.Include(x => x.User).ToListAsync();

}