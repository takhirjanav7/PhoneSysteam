namespace PhoneSysteam.Application.DTOs.PhoneDtos;

public class PhoneResponseDto 
{
    public long PhoneId { get; set; }
    public string Model { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string CountryMadeIn { get; set; } = string.Empty;
    public long UserId { get; set; }
}