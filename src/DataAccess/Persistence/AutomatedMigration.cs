using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

// Dastur ishga tushganda avtomatik migration qilish uchun helper
public static class AutomatedMigration
{
    // Database migration larni avtomatik bajarish
    public static async Task MigrateAsync(IServiceProvider services)
    {
        // DI dan DatabaseContext ni olish
        var context = services.GetRequiredService<DatabaseContext>();

        // Agar PostgreSQL database bo'lsa, migration larni bajarish
        if (context.Database.IsNpgsql())
            await context.Database.MigrateAsync();
    }
}
