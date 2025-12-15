using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PhoneSysteam.Application;
using PhoneSysteam.Application.Interfaces;
using PhoneSysteam.Application.Services;
using PhoneSysteam.Application.Services.RegisterServices;
using PhoneSysteam.Application.Validators;
using PhoneSysteam.Infrastructure.Persistence;
using PhoneSysteam.Infrastructure.Persistence.Repositories;

namespace PhoneSysteam.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAppDbContext, AppDbContext>();

        services.AddAutoMapper(typeof(MappingProfile));

        services.AddScoped<IPhoneService, PhoneService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IUserService, UserService>();

        // Validators register
        services.AddValidatorsFromAssemblyContaining<PhoneCreateDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<PhoneUpdateDtoValidator>();

        services.AddScoped<IPhoneRepository, PhoneRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}