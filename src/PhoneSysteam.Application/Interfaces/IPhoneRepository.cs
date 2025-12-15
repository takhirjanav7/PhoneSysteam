using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application.Interfaces;

public interface IPhoneRepository
{
    Task<List<Phone>> GetAllAsync();
    Task<Phone?> GetByIdAsync(long id);
    Task<List<Phone>> GetByUserIdAsync(long userId);
    Task<Phone> AddAsync(Phone phone);
    Task<Phone> UpdateAsync(Phone phone);
    Task<bool> DeleteAsync(long id);
}
