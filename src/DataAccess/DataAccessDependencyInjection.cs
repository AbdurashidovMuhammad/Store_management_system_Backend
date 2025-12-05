using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess
{
    // DataAccess layer uchun DI konfiguratsiyasi
    public static class DataAccessDependencyInjection
    {
        // DataAccess servislarini DI ga qo'shish
        public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDatabase(configuration);

            return services;
        }

        // Database Context ni sozlash va DI ga qo'shish
        private static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            // appsettings.json dan connection string ni olish
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // PostgreSQL database bilan ishlash uchun DbContext ni sozlash
            services.AddDbContext<DatabaseContext>(options =>
                options.UseNpgsql(connectionString,
                    opt => opt.MigrationsAssembly(typeof(DatabaseContext).Assembly.FullName)));
        }
    }
}
