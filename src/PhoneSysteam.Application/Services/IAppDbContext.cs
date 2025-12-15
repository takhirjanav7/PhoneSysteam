using Microsoft.EntityFrameworkCore;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application.Services;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Phone> Phones { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}