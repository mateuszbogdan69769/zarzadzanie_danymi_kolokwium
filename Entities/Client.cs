using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Client : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public List<Wedding> Weddings { get; } = [];

    private Client()
    {
    }

    public Client(string firstName, string lastName, string email, string phoneNumber)
    {
        FirstName = Require(firstName, nameof(firstName));
        LastName = Require(lastName, nameof(lastName));
        Email = Require(email, nameof(email));
        PhoneNumber = Require(phoneNumber, nameof(phoneNumber));
    }

    private static string Require(string value, string paramName)
    {
        return string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Value is required.", paramName) : value.Trim();
    }
}
