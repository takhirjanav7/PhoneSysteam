using PhoneSysteam.Application.DTOs.PhoneDtos;

namespace PhoneSysteam.Application.DTOs.UserDtos;

public class UpdateUserDto
{
    public long UserId { get; set; }
    public string UserName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
}