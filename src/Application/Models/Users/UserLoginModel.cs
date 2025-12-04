using System.ComponentModel.DataAnnotations;

namespace Application.Models.Users;

/// <summary>
/// Login qilish uchun model
/// </summary>
public class UserLoginModel
{
    [Required(ErrorMessage = "Email majburiy")]
    [EmailAddress(ErrorMessage = "Email formati noto'g'ri")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Parol majburiy")]
    public string Password { get; set; }
}
