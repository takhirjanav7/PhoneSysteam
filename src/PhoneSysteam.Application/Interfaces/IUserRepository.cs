using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(long id);
    //Task<User?> GetByEmailAsync(string email);
    //Task<User?> GetByUserNameAsync(string username);
    //Task<User?> GetByEmailOrUserNameAsync(string emailOrUsername);
    Task<User> AddAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(long id);
}
