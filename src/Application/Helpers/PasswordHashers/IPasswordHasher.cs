namespace Application.Helpers.PasswordHashers;

// Parolni hash qilish va tekshirish uchun interface
public interface IPasswordHasher
{
    // Parolni hash qilish
    string HashPassword(string password);

    // Parol to'g'riligini tekshirish
    bool VerifyPassword(string password, string hashedPassword);
}
