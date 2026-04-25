using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public string Unit { get; private set; } = string.Empty;

    public int WeddingServiceId { get; private set; }
    public WeddingService WeddingService { get; private set; } = null!;

    private Product()
    {
    }

    public Product(string name, decimal unitPrice, int quantity, string unit, WeddingService weddingService)
    {
        Name = Require(name, nameof(name));
        UnitPrice = unitPrice >= 0 ? unitPrice : throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");
        Quantity = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        Unit = Require(unit, nameof(unit));
        WeddingService = weddingService ?? throw new ArgumentNullException(nameof(weddingService));
    }

    private static string Require(string value, string paramName)
    {
        return string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Value is required.", paramName) : value.Trim();
    }
}
