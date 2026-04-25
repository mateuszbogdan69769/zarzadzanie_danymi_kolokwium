using Microsoft.AspNetCore.Mvc;
using KolokwiumApi.DTOs;
using KolokwiumApi.Services;

namespace KolokwiumApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("hash-password")]
    public ActionResult<HashPasswordResponse> HashPassword([FromBody] HashPasswordRequest request)
    {
        try
        {
            var passwordHash = _authService.HashPassword(request.Password);
            return Ok(new HashPasswordResponse { PasswordHash = passwordHash });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }
}
