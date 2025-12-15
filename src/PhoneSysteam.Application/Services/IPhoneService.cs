using PhoneSysteam.Application.DTOs.PhoneDtos;

namespace PhoneSysteam.Application.Services;

public interface IPhoneService
{
    Task<List<PhoneResponseDto>> GetAllAsync();
    Task<PhoneResponseDto?> GetByIdAsync(long id); 
    Task<PhoneCreateDto> CreateAsync(PhoneCreateDto dto);
    Task<PhoneResponseDto> UpdateAsync(long phoneId, PhoneUpdateDto dto);
    Task<bool> DeleteAsync(long id);
    Task<List<PhoneResponseDto>> GetUserPhonesAsync(long userId);
}