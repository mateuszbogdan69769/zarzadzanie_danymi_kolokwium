using Microsoft.AspNetCore.Mvc;
using KolokwiumApi.DTOs;
using KolokwiumApi.Services;

namespace KolokwiumApi.Controllers;

[ApiController]
[Route("api/weddings")]
public class WeddingsController : ControllerBase
{
    private readonly IWeddingQueryService _weddingQueryService;

    public WeddingsController(IWeddingQueryService weddingQueryService)
    {
        _weddingQueryService = weddingQueryService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WeddingOverviewResponse>>> GetWeddings(CancellationToken cancellationToken)
    {
        var weddings = await _weddingQueryService.GetWeddingsAsync(cancellationToken);
        return Ok(weddings);
    }
}
