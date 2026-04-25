using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class WeddingService : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string ProviderName { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public int WeddingId { get; private set; }
    public Wedding Wedding { get; private set; } = null!;

    public List<Product> Products { get; } = [];

    private WeddingService()
    {
    }

    public WeddingService(string name, decimal price, string providerName, string description, Wedding wedding)
    {
        Name = Require(name, nameof(name));
        Price = price >= 0 ? price : throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        ProviderName = Require(providerName, nameof(providerName));
        Description = Require(description, nameof(description));
        Wedding = wedding ?? throw new ArgumentNullException(nameof(wedding));
    }

    private static string Require(string value, string paramName)
    {
        return string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Value is required.", paramName) : value.Trim();
    }
}
