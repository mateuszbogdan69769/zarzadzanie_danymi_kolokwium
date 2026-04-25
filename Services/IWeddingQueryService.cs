using KolokwiumApi.DTOs;

namespace KolokwiumApi.Services;

public interface IWeddingQueryService
{
    Task<IReadOnlyList<WeddingOverviewResponse>> GetWeddingsAsync(CancellationToken cancellationToken = default);
}
