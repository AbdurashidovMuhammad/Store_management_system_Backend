using BCrypt.Net;

namespace Application.Helpers.PasswordHashers;

public class PasswordHasher : IPasswordHasher
{
    // BCrypt algoritmi yordamida parolni hash qilish
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentNullException(nameof(password), "Password cannot be null or empty");

        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    }

    // Yaratilgan hash bilan parolni tekshirish
    public bool VerifyPassword(string password, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentNullException(nameof(password), "Password cannot be null or empty");

        if (string.IsNullOrWhiteSpace(hashedPassword))
            throw new ArgumentNullException(nameof(hashedPassword), "Hashed password cannot be null or empty");

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
        catch (SaltParseException)
        {
            // Invalid hash format
            return false;
        }
    }
}
