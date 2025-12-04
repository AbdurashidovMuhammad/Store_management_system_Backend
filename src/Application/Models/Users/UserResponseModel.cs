using Core.Enums;

namespace Application.Models.Users;

/// <summary>
/// User ma'lumotlarini qaytarish uchun model
/// </summary>
public class UserResponseModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public Role Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
