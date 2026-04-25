using Microsoft.AspNetCore.Mvc;
using KolokwiumApi.DTOs;
using KolokwiumApi.Services;

namespace KolokwiumApi.Controllers;

[ApiController]
[Route("api/external-companies")]
public class ExternalCompaniesController : ControllerBase
{
    private readonly IExternalCompanyService _externalCompanyService;

    public ExternalCompaniesController(IExternalCompanyService externalCompanyService)
    {
        _externalCompanyService = externalCompanyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ExternalCompanyDto>>> GetCompanies(CancellationToken cancellationToken)
    {
        try
        {
            var companies = await _externalCompanyService.GetCompaniesAsync(cancellationToken);
            return Ok(companies);
        }
        catch (HttpRequestException exception)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new
            {
                error = "Nie udalo sie pobrac danych z zewnetrznego zrodla.",
                details = exception.Message
            });
        }
    }
}
