using PhoneSysteam.Application.DTOs.PhoneDtos;
using PhoneSysteam.Application.Services;

namespace PhoneSysteam.Api.Endpoints;

public static class PhoneEndpoints
{
    public static void MapPhoneEndpoints(this WebApplication app)
    {
        var phoneGroup = app.MapGroup("/api/phones").WithTags("Phones");

        phoneGroup.MapGet("/", async (IPhoneService phoneService) =>
        {
            var phones = await phoneService.GetAllAsync();
            return Results.Ok(phones);
        });

        // ID bo'yicha telefon olish
        phoneGroup.MapGet("/{id:long}", async (long id, IPhoneService phoneService) =>
        {
            var phone = await phoneService.GetByIdAsync(id);
            if (phone == null) return Results.NotFound(new { Message = "Phone not found" });
            return Results.Ok(phone);
        });


        // ---------------------------
        // Telefon qo'shish
        // ---------------------------
        phoneGroup.MapPost("/", async (PhoneCreateDto dto, IPhoneService phoneService) =>
        {
            var created = await phoneService.CreateAsync(dto);
            return Results.Ok(created);
        });

        // ---------------------------
        // Telefon update
        // ---------------------------
        phoneGroup.MapPut("/{id:long}", async (long id, PhoneUpdateDto dto, IPhoneService phoneService) =>
        {
            try
            {
                var result = await phoneService.UpdateAsync(id, dto);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        });

        // ---------------------------
        // Telefon delete
        // ---------------------------
        phoneGroup.MapDelete("/{id:long}", async (long id, IPhoneService phoneService) =>
        {
            var deleted = await phoneService.DeleteAsync(id);
            if (!deleted) return Results.NotFound(new { Message = "Phone not found" });
            return Results.Ok(new { Message = "Phone deleted successfully" });
        });

        // ---------------------------
        // Userga tegishli telefonlarni olish
        // ---------------------------
        phoneGroup.MapGet("/user/{userId:long}", async (long userId, IPhoneService phoneService) =>
        {
            var phones = await phoneService.GetUserPhonesAsync(userId);
            return Results.Ok(phones);
        });
    }
}