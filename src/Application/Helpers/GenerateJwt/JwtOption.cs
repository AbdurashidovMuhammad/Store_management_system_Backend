namespace Application.Helpers.GenerateJwt;

// appsettings.json dan o'qiladigan JWT sozlamalari
public class JwtOption
{
    // Token yaratuvchi tomon nomi
    public string Issuer { get; set; }

    // Token qabul qiluvchi tomon nomi
    public string Audience { get; set; }

    // Token imzolash uchun maxfiy kalit
    public string SecretKey { get; set; }

    // Token amal qilish muddati (soniyalarda)
    public int ExpirationInSeconds { get; set; }
}
