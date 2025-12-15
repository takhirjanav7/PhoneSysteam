using PhoneSysteam.Application.DTOs.SignInDtos;
using PhoneSysteam.Application.Services.RegisterServices;

namespace PhoneSysteam.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // "/api/auth" route prefix
        var authGroup = app.MapGroup("/api/auth").WithTags("Auth");

        // ---------------------------
        // Register
        // ---------------------------
        authGroup.MapPost("/register", async (RegisterDto dto, IAuthService authService) =>
        {
            var userId = await authService.SignUpUserAsync(dto);
            return Results.Ok(new { UserId = userId });
        });

        // ---------------------------
        // Login
        // ---------------------------
        authGroup.MapPost("/login", async (LoginDto dto, IAuthService authService) =>
        {
            var result = await authService.LoginUserAsync(dto);
            return Results.Ok(result);
        });

        // ---------------------------
        // Google Register
        // ---------------------------
        authGroup.MapPost("/google/register", async (GoogleAuthDto dto, IAuthService authService) =>
        {
            var userId = await authService.GoogleRegisterAsync(dto);
            return Results.Ok(new { UserId = userId });
        });

        // ---------------------------
        // Google Login
        // ---------------------------
        authGroup.MapPost("/google/login", async (GoogleAuthDto dto, IAuthService authService) =>
        {
            var result = await authService.GoogleLoginAsync(dto);
            return Results.Ok(result);
        });
    }
}