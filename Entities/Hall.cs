using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Hall : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public int Capacity { get; private set; }
    public decimal RentalPrice { get; private set; }

    public int WeddingId { get; private set; }
    public Wedding Wedding { get; private set; } = null!;

    public List<Guest> Guests { get; } = [];

    private Hall()
    {
    }

    public Hall(string name, string address, int capacity, decimal rentalPrice, Wedding wedding)
    {
        Name = Require(name, nameof(name));
        Address = Require(address, nameof(address));
        Capacity = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
        RentalPrice = rentalPrice >= 0 ? rentalPrice : throw new ArgumentOutOfRangeException(nameof(rentalPrice), "Rental price cannot be negative.");
        Wedding = wedding ?? throw new ArgumentNullException(nameof(wedding));
    }

    private static string Require(string value, string paramName)
    {
        return string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Value is required.", paramName) : value.Trim();
    }
}
