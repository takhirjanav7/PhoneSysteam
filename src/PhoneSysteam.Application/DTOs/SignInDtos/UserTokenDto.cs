using PhoneSysteam.Application.DTOs.PhoneDtos;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application.DTOs.SignInDtos;

public class UserTokenDto
{
    public long UserId { get; set; }

    public string UserName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public UserRole Role { get; set; }
    public List<PhoneResponseDto> Phones { get; set; }
}