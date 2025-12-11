using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class LicenseController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public LicenseController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Get()
    {
        var tenantId = Request.Headers["X-Tenant-ID"].ToString();
        if (string.IsNullOrEmpty(tenantId)) return BadRequest("Missing X-Tenant-ID header");

        var licenses = await _db.Licenses.Where(l => l.TenantId == tenantId).ToListAsync();
        return Ok(licenses);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] License license)
    {
        var tenantId = Request.Headers["X-Tenant-ID"].ToString();
        if (string.IsNullOrEmpty(tenantId)) return BadRequest("Missing X-Tenant-ID header");

        license.Id = Guid.NewGuid();
        license.TenantId = tenantId;
        license.IssueDate = DateTime.UtcNow;
        _db.Licenses.Add(license);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = license.Id }, license);
    }

    // CQRS endpoints
    [HttpPost("cqrs")]
    [Authorize]
    public async Task<IActionResult> CreateViaCqrs([FromServices] MediatR.IMediator mediator, [FromBody] CQRS.Commands.CreateLicenseCommand cmd)
    {
        var id = await mediator.Send(cmd);
        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpGet("cqrs")]
    [Authorize]
    public async Task<IActionResult> GetViaCqrs([FromServices] MediatR.IMediator mediator)
    {
        var tenantId = Request.Headers["X-Tenant-ID"].ToString();
        var list = await mediator.Send(new CQRS.Queries.GetLicensesQuery(tenantId));
        return Ok(list);
    }
}
