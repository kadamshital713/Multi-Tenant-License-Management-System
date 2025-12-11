using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private static readonly List<DocumentItem> _store = new();

    [HttpGet]
    [Authorize]
    public IActionResult Get([FromHeader(Name = "X-Tenant-ID")] string tenantId)
    {
        if (string.IsNullOrEmpty(tenantId)) return BadRequest("Missing X-Tenant-ID header");
        return Ok(_store.Where(d => d.TenantId == tenantId));
    }

    [HttpPost]
    [Authorize]
    public IActionResult Upload([FromHeader(Name = "X-Tenant-ID")] string tenantId, [FromBody] DocumentItem dto)
    {
        dto.Id = Guid.NewGuid();
        dto.TenantId = tenantId;
        dto.UploadedAt = DateTime.UtcNow;
        _store.Add(dto);
        return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
    }
}
