using BCrypt.Net;

namespace Application.Helpers.PasswordHashers;

public class PasswordHasher : IPasswordHasher
{
    /// <summary>
    /// Hashes the provided password using BCrypt algorithm with work factor of 12
    /// </summary>
    /// <param name="password">Plain text password to hash</param>
    /// <returns>Hashed password</returns>
    /// <exception cref="ArgumentNullException">Thrown when password is null or empty</exception>
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentNullException(nameof(password), "Password cannot be null or empty");

        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    }

    /// <summary>
    /// Verifies if the provided password matches the hashed password
    /// </summary>
    /// <param name="password">Plain text password to verify</param>
    /// <param name="hashedPassword">Hashed password to compare against</param>
    /// <returns>True if password matches, false otherwise</returns>
    /// <exception cref="ArgumentNullException">Thrown when password or hashedPassword is null or empty</exception>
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
