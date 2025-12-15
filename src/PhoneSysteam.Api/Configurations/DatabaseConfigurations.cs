using Microsoft.EntityFrameworkCore;
using PhoneSysteam.Application.Services.Settings;
using PhoneSysteam.Infrastructure.Persistence;

namespace PhoneSysteam.Api.Configurations;

public static class DatabaseConfigurations
{
    public static void ConfigureDB(this WebApplicationBuilder builder)
    {
        // ❌ Avval null qaytmaydigan connection string
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
            throw new Exception("Connection string 'DefaultConnection' not found in appsettings.json");

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
        if (jwtSettings == null)
            throw new Exception("Jwt section not found in appsettings.json");

        builder.Services.AddSingleton(jwtSettings);
    }
}