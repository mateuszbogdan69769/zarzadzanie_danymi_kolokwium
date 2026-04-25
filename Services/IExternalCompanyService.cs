using KolokwiumApi.DTOs;

namespace KolokwiumApi.Services;

public interface IExternalCompanyService
{
    Task<IReadOnlyList<ExternalCompanyDto>> GetCompaniesAsync(CancellationToken cancellationToken = default);
}
