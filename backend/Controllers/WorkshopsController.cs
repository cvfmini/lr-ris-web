using backend.Data;
using backend.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkshopsController : ControllerBase
{
    private readonly AppDbContext _db;

    public WorkshopsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<WorkshopDto>>> GetWorkshops(CancellationToken ct)
    {
        var workshops = await _db.Workshops
            .AsNoTracking()
            .OrderBy(w => w.Id)
            .Select(w => new WorkshopDto(w.Id, w.Code, w.Name, w.Building))
            .ToListAsync(ct);

        return Ok(workshops);
    }
}
