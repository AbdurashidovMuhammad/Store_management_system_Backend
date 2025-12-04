namespace Application.Helpers.PasswordHashers;

public interface IPasswordHasher
{
    /// <summary>
    /// Hashes the provided password using BCrypt algorithm
    /// </summary>
    /// <param name="password">Plain text password to hash</param>
    /// <returns>Hashed password</returns>
    string HashPassword(string password);

    /// <summary>
    /// Verifies if the provided password matches the hashed password
    /// </summary>
    /// <param name="password">Plain text password to verify</param>
    /// <param name="hashedPassword">Hashed password to compare against</param>
    /// <returns>True if password matches, false otherwise</returns>
    bool VerifyPassword(string password, string hashedPassword);
}
