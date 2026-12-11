using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/instrument-requests")]
[Authorize]
public class InstrumentRequestsController : ControllerBase
{
    private readonly IInstrumentRequestService _service;

    public InstrumentRequestsController(IInstrumentRequestService service)
    {
        _service = service;
    }

    private (int UserId, string Role) GetCurrentUserInfo()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? "0";
        int.TryParse(sub, out var userId);
        var role = User.FindFirstValue(ClaimTypes.Role) ?? User.FindFirstValue("role") ?? string.Empty;
        return (userId, role);
    }

    [HttpGet]
    public async Task<ActionResult<List<InstrumentRequestDto>>> GetList(
        [FromQuery] string? status,
        [FromQuery] int? workshopId,
        CancellationToken ct)
    {
        var (userId, role) = GetCurrentUserInfo();
        var list = await _service.GetRequestsAsync(userId, role, status, workshopId, ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InstrumentRequestDto>> GetById(int id, CancellationToken ct)
    {
        var req = await _service.GetRequestByIdAsync(id, ct);
        if (req == null)
            return NotFound(new ProblemDetails { Status = 404, Title = $"Заявка #{id} не найдена." });

        return Ok(req);
    }

    [HttpPost]
    [Authorize(Roles = "Dispatcher,Admin")]
    public async Task<ActionResult<InstrumentRequestDto>> Create([FromBody] CreateRequestDto dto, CancellationToken ct)
    {
        var (userId, _) = GetCurrentUserInfo();
        try
        {
            var created = await _service.CreateRequestAsync(dto, userId, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails { Status = 400, Title = "Ошибка валидации", Detail = ex.Message });
        }
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Dispatcher,Admin")]
    public async Task<ActionResult<InstrumentRequestDto>> Assign(int id, [FromBody] AssignRequestDto dto, CancellationToken ct)
    {
        var (userId, role) = GetCurrentUserInfo();
        try
        {
            var updated = await _service.AssignRequestAsync(id, dto, userId, role, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails { Status = 404, Title = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails { Status = 400, Title = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails { Status = 409, Title = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<InstrumentRequestDto>> UpdateStatus(int id, [FromBody] UpdateStatusDto dto, CancellationToken ct)
    {
        var (userId, role) = GetCurrentUserInfo();
        try
        {
            var updated = await _service.UpdateStatusAsync(id, dto, userId, role, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails { Status = 404, Title = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails { Status = 400, Title = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails { Status = 409, Title = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
