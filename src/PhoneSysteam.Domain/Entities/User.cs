
namespace PhoneSysteam.Domain.Entities;

public class User 
{
    public long UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public ICollection<Phone> Phones { get; set; } = new List<Phone>();
    public string? GoogleId { get; set; }
    public string? GoogleProfilePicture { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Salt { get; set; } = string.Empty;
}

public enum UserRole
{
    User,
    Admin,
    SuperAdmin
}