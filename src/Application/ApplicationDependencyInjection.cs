using Application.Helpers.GenerateJwt;
using Application.Helpers.PasswordHashers;
using Application.Services;
using Application.Services.Impl;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        // JWT sozlamalarini DI ga qo'shish
        services.Configure<JwtOption>(configuration.GetSection("JwtOption"));

        services.AddServices();
        services.AddHelpers();

        return services;
    }

    /// <summary>
    /// Barcha servislarni DI ga qo'shish
    /// </summary>
    private static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<IDebtService, DebtService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IEnumService, EnumService>();
    }

    /// <summary>
    /// Helper classlarni DI ga qo'shish
    /// </summary>
    private static void AddHelpers(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenHandler, JwtTokenHandler>();
    }
}
