using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Guest : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public bool IsConfirmed { get; private set; }
    public string MealPreference { get; private set; } = string.Empty;

    public int HallId { get; private set; }
    public Hall Hall { get; private set; } = null!;

    private Guest()
    {
    }

    public Guest(string firstName, string lastName, bool isConfirmed, string mealPreference, Hall hall)
    {
        FirstName = Require(firstName, nameof(firstName));
        LastName = Require(lastName, nameof(lastName));
        IsConfirmed = isConfirmed;
        MealPreference = Require(mealPreference, nameof(mealPreference));
        Hall = hall ?? throw new ArgumentNullException(nameof(hall));
    }

    private static string Require(string value, string paramName)
    {
        return string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Value is required.", paramName) : value.Trim();
    }
}
