using Core.Entities;

namespace Application.Helpers.GenerateJwt;

// JWT token yaratish uchun interface
public interface IJwtTokenHandler
{
    // User ma'lumotlari asosida access token yaratish
    string GenerateAccessToken(User user, string sessionToken);

    // Yangi refresh token yaratish
    string GenerateRefreshToken();
}
