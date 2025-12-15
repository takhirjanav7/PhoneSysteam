using PhoneSysteam.Application.DTOs.PhoneDtos;

namespace PhoneSysteam.Application.DTOs.UserDtos;

public class UserDto
{
    public long UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
}