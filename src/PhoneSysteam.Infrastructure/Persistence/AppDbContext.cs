using Microsoft.EntityFrameworkCore;
using PhoneSysteam.Application.Services;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }


    public DbSet<User> Users => Set<User>();
    public DbSet<Phone> Phones => Set<Phone>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
