namespace Application.Models.Users;

/// <summary>
/// Login muvaffaqiyatli bo'lganda qaytariladigan javob
/// </summary>
public class UserLoginResponseModel
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}
