using Core.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Application.Helpers.GenerateJwt;

/// <summary>
/// JWT token yaratish va boshqarish uchun handler
/// </summary>
public class JwtTokenHandler : IJwtTokenHandler
{
    private readonly JwtOption _jwtOption;

    public JwtTokenHandler(IOptions<JwtOption> jwtOption)
    {
        _jwtOption = jwtOption.Value ?? throw new ArgumentNullException(nameof(jwtOption), "JWT sozlamalari null bo'lishi mumkin emas");

        // JWT sozlamalarini validatsiya qilish
        if (string.IsNullOrWhiteSpace(_jwtOption.SecretKey))
            throw new ArgumentException("JWT SecretKey bo'sh bo'lishi mumkin emas", nameof(jwtOption));

        if (string.IsNullOrWhiteSpace(_jwtOption.Issuer))
            throw new ArgumentException("JWT Issuer bo'sh bo'lishi mumkin emas", nameof(jwtOption));

        if (string.IsNullOrWhiteSpace(_jwtOption.Audience))
            throw new ArgumentException("JWT Audience bo'sh bo'lishi mumkin emas", nameof(jwtOption));
    }

    /// <summary>
    /// Access token yaratish (User ma'lumotlari bilan)
    /// </summary>
    public string GenerateAccessToken(User user, string refreshToken)
    {
        // Token ichiga qo'shiladigan claimlar
        var claims = new List<Claim>()
        {
            new Claim(CustomClaimNames.Id, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),           // ASP.NET Core standart email claim
            new Claim(ClaimTypes.Role, user.Role.ToString()),  // ASP.NET Core standart role claim
            new Claim(CustomClaimNames.RefreshToken, refreshToken)
        };

        // Signing key yaratish
        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOption.SecretKey));

        // JWT token yaratish
        var jwtToken = new JwtSecurityToken(
            issuer: _jwtOption.Issuer,
            audience: _jwtOption.Audience,
            expires: DateTime.UtcNow.AddSeconds(_jwtOption.ExpirationInSeconds),
            claims: claims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(jwtToken);
    }

    /// <summary>
    /// Refresh token yaratish (tasodifiy 64 byte string)
    /// </summary>
    public string GenerateRefreshToken()
    {
        byte[] bytes = new byte[64];

        using var randomGenerator = RandomNumberGenerator.Create();
        randomGenerator.GetBytes(bytes);

        return Convert.ToBase64String(bytes);
    }
}
