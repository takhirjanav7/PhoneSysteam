namespace PhoneSysteam.Application.DTOs.PhoneDtos;

public class PhoneUpdateDto
{
    public long PhoneId { get; set; }
    public string Name { get; set; }
    public string Model { get; set; }
    public string Color { get; set; }
    public string CountryMadeIn { get; set; }
}