namespace Application.Helpers.GenerateJwt;

// Login jarayonida qaytariladigan tokenlar
public class TokenResponseModel
{
    // Qisqa muddatli token (har bir requestda ishlatiladi)
    public string AccessToken { get; set; }

    // Uzoq muddatli token (yangi access token olish uchun)
    public string RefreshToken { get; set; }
}
