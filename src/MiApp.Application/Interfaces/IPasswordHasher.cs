namespace MiApp.Application.Interfaces;

/// <summary>
/// Hashing is an infrastructure detail (BCrypt today, maybe Argon2 tomorrow).
/// Application only knows this contract.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
