using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken ct)
    {
        var result = await _authService.AuthenticateAsync(request, ct);
        if (result == null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Неверный логин или пароль",
                Detail = "Проверьте правильность введенных учетных данных."
            });
        }

        return Ok(result);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!int.TryParse(sub, out var userId))
            return Unauthorized();

        var user = await _authService.GetUserByIdAsync(userId, ct);
        if (user == null)
            return Unauthorized();

        return Ok(user);
    }

    [HttpGet("engineers")]
    [Authorize]
    public async Task<IActionResult> GetEngineers(CancellationToken ct)
    {
        var engineers = await _authService.GetEngineersAsync(ct);
        return Ok(engineers);
    }
}
