using Application.Helpers.GenerateJwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Application.Extensions;

/// <summary>
/// JWT Authentication sozlamalari uchun extension methodlar
/// </summary>
public static class AuthExtensions
{
    /// <summary>
    /// JWT Authentication ni DI ga qo'shish
    /// </summary>
    public static IServiceCollection AddAuth(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        // appsettings.json dan JWT sozlamalarini olish
        var jwtOptions = configuration.GetSection("JwtOption").Get<JwtOption>();

        // JWT sozlamalari mavjudligini tekshirish
        if (jwtOptions == null)
        {
            throw new InvalidOperationException("JWT sozlamalari topilmadi. appsettings.json faylida 'JwtOption' bo'limini tekshiring.");
        }

        // JWT Authentication ni sozlash
        serviceCollection.AddAuthentication(options =>
        {
            // Default authentication scheme ni JWT Bearer ga o'rnatish
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(o =>
        {
            // Token validatsiya parametrlari
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,              // Issuer tekshirish
                ValidateAudience = true,            // Audience tekshirish
                ValidateLifetime = true,            // Token amal qilish muddatini tekshirish
                ValidateIssuerSigningKey = true,    // Signing key ni tekshirish
                ClockSkew = TimeSpan.Zero,          // Token muddati tugaganda darhol yaroqsiz bo'lsin
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))

                // RoleClaimType va NameClaimType ni o'rnatmasak, default qiymatlar ishlatiladi
                // Default: ClaimTypes.Role va ClaimTypes.Name
            };

            // Debug: Xatoliklarni console ga chiqarish
            o.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    Console.WriteLine($"❌ Authentication Failed: {context.Exception.Message}");
                    return Task.CompletedTask;
                },
                OnTokenValidated = context =>
                {
                    Console.WriteLine("✅ Token validated successfully");
                    return Task.CompletedTask;
                },
                OnChallenge = context =>
                {
                    Console.WriteLine($"⚠️ Challenge: {context.Error}, {context.ErrorDescription}");
                    return Task.CompletedTask;
                }
            };
        });

        return serviceCollection;
    }
}
