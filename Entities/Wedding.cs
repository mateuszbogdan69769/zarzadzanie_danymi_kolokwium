using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Wedding : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public DateTime WeddingDate { get; private set; }
    public decimal Budget { get; private set; }
    public string Description { get; private set; } = string.Empty;

    public int ClientId { get; private set; }
    public Client Client { get; private set; } = null!;

    public List<Hall> Halls { get; } = [];
    public List<WeddingService> Services { get; } = [];

    private Wedding()
    {
    }

    public Wedding(string title, DateTime weddingDate, decimal budget, string description, Client client)
    {
        Title = Require(title, nameof(title));
        WeddingDate = weddingDate;
        Budget = budget > 0 ? budget : throw new ArgumentOutOfRangeException(nameof(budget), "Budget must be greater than zero.");
        Description = Require(description, nameof(description));
        Client = client ?? throw new ArgumentNullException(nameof(client));
    }

    private static string Require(string value, string paramName)
    {
        return string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Value is required.", paramName) : value.Trim();
    }
}
