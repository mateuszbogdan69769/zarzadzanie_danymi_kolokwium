namespace KolokwiumApi.Services;

public interface IAuthService
{
    string HashPassword(string password);
}
