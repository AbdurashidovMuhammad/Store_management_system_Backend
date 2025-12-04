using System.ComponentModel.DataAnnotations;

namespace Application.Models.Users;

/// <summary>
/// User yaratish uchun umumiy model
/// </summary>
public class UserCreateModel
{
    [Required(ErrorMessage = "Ism majburiy")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ism 2 dan 100 gacha belgi bo'lishi kerak")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Email majburiy")]
    [EmailAddress(ErrorMessage = "Email formati noto'g'ri")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Parol majburiy")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Parol kamida 6 ta belgidan iborat bo'lishi kerak")]
    public string Password { get; set; }
}
