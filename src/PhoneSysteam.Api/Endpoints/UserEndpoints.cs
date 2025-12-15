using PhoneSysteam.Application.DTOs.UserDtos;
using PhoneSysteam.Application.Services;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var userGroup = app.MapGroup("/api/users").WithTags("Users");

        // Barcha usersni olish
        userGroup.MapGet("/", async (IUserService userRepository) =>
        {
            var users = await userRepository.GetAllUsersAsync();
            return Results.Ok(users);
        });

        // ID bo‘yicha user olish
        userGroup.MapGet("/{id:long}", async (long id, IUserService userRepository) =>
        {
            var user = await userRepository.GetByIdAsync(id);
            if (user == null) return Results.NotFound();
            return Results.Ok(user);
        });

        // User qo‘shish
        userGroup.MapPost("/", async (CreateUserDto user, IUserService userRepository) =>
        {
            var newUser = await userRepository.CreateUserAsync(user);
            return Results.Ok(newUser);
        });

        // User update qilish
        userGroup.MapPut("/{id:long}", async (long id, UpdateUserDto dto, IUserService userService) =>
        {
            if (id != dto.UserId)
                return Results.BadRequest(new { Message = "ID mismatch" });

            try
            {
                var updated = await userService.UpdateUserAsync(dto);
                return Results.Ok(updated);
            }
            catch (Exception ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        });

        // User delete
        userGroup.MapDelete("/{id:long}", async (long id, IUserService userRepository) =>
        {
            var deleted = await userRepository.DeleteUserAsync(id);
            if (!deleted) return Results.NotFound();
            return Results.Ok(new { Message = "User deleted successfully" });
        });

        // =====================================================
        // 🆕 QO‘SHILGAN ENDPOINTLAR
        // =====================================================

        // ---------------------------
        // User emailini olish
        // ---------------------------
        userGroup.MapGet("/{id:long}/email", async (long id, IUserService userService) =>
        {
            try
            {
                var email = await userService.GetEmailAsync(id);
                return Results.Ok(new { Email = email });
            }
            catch (Exception ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        });

        // ---------------------------
        // User role o‘zgartirish
        // ---------------------------
        userGroup.MapPut("/{id:long}/role", async (
            long id,
            UserRole role,
            IUserService userService) =>
        {
            try
            {
                await userService.SetRoleAsync(id, role);
                return Results.Ok(new { Message = "Role updated successfully" });
            }
            catch (Exception ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        });

        // ---------------------------
        // User mavjudligini tekshirish
        // ---------------------------
        userGroup.MapGet("/{id:long}/exists", async (long id, IUserService userService) =>
        {
            var exists = await userService.UserExistsAsync(id);
            return Results.Ok(new { Exists = exists });
        });
    }
}