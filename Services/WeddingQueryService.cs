using Microsoft.EntityFrameworkCore;
using KolokwiumApi.Data;
using KolokwiumApi.DTOs;

namespace KolokwiumApi.Services;

public class WeddingQueryService : IWeddingQueryService
{
    private readonly AppDbContext _db;

    public WeddingQueryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<WeddingOverviewResponse>> GetWeddingsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Weddings
            .AsNoTracking()
            .Include(x => x.Client)
            .Include(x => x.Halls)
                .ThenInclude(x => x.Guests)
            .Include(x => x.Services)
                .ThenInclude(x => x.Products)
            .Select(x => new WeddingOverviewResponse
            {
                Id = x.Id,
                Title = x.Title,
                WeddingDate = x.WeddingDate,
                Budget = x.Budget,
                ClientFullName = x.Client.FirstName + " " + x.Client.LastName,
                Halls = x.Halls
                    .Select(h => new HallResponse
                    {
                        Id = h.Id,
                        Name = h.Name,
                        Capacity = h.Capacity,
                        GuestCount = h.Guests.Count
                    })
                    .ToList(),
                Services = x.Services
                    .Select(s => new WeddingServiceResponse
                    {
                        Id = s.Id,
                        Name = s.Name,
                        ProviderName = s.ProviderName,
                        ProductCount = s.Products.Count
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }
}
