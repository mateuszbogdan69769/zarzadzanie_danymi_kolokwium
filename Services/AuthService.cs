using Microsoft.AspNetCore.Identity;

namespace KolokwiumApi.Services;

public class AuthService : IAuthService
{
    private readonly PasswordHasher<object> _passwordHasher = new();

    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Haslo nie moze byc puste.", nameof(password));
        }

        return _passwordHasher.HashPassword(new object(), password.Trim());
    }
}
