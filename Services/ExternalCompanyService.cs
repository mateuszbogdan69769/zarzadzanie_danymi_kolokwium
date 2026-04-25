using System.Net.Http.Json;
using KolokwiumApi.DTOs;

namespace KolokwiumApi.Services;

public class ExternalCompanyService : IExternalCompanyService
{
    private readonly HttpClient _httpClient;

    public ExternalCompanyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<ExternalCompanyDto>> GetCompaniesAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("http://207.154.200.219:3002/api/companies", cancellationToken);
        response.EnsureSuccessStatusCode();

        var companies = await response.Content.ReadFromJsonAsync<List<ExternalCompanyDto>>(cancellationToken: cancellationToken);
        return companies ?? [];
    }
}
