using Core.Entities;
using Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Persistence;

// Asosiy database context - barcha jadvallar bilan ishlaydi
public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions options) : base(options)
    {
    }

    // Database jadvallari (DbSet lar)
    public DbSet<Sale_Item> Sale_Items { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Audit_Log> Audit_Logs { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<Purchase_Item> Purchase_Items { get; set; }


    // Database model yaratilayotganda qo'shimcha konfiguratsiyalar
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Entity Configuration larni avtomatik yuklash
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);

        // Boshlang'ich admin user yaratish (Password: Admin@123)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "Admin",
                Email = "admin@store.com",
                Password_Hash = BCrypt.Net.BCrypt.HashPassword("Admin@123", workFactor: 12),
                Role = Role.Admin,
                Created_At = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Updated_At = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Admin uchun customer yaratish
        modelBuilder.Entity<Customer>().HasData(
            new Customer
            {
                Id = 1,
                UserId = 1,
                Total_Debt = 0
            }
        );

        // Standart yetkazib beruvchi yaratish
        modelBuilder.Entity<Supplier>().HasData(
            new Supplier
            {
                Id = 1,
                Name = "Default Supplier",
                Contact = "+998901234567"
            }
        );

        // Asosiy kategoriyalarni yaratish
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Elektronika" },
            new Category { Id = 2, Name = "Kiyim-kechak" },
            new Category { Id = 3, Name = "Oziq-ovqat" },
            new Category { Id = 4, Name = "Maishiy texnika" },
            new Category { Id = 5, Name = "Sport va faoliyat" }
        );
    }
}
