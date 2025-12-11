using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private static readonly List<Notification> _log = new();

    [HttpPost]
    [Authorize]
    public IActionResult Send([FromBody] Notification n)
    {
        _log.Add(n);
        // In real impl send via SMTP/SNS/SES
        return Accepted();
    }

    [HttpGet]
    [Authorize]
    public IActionResult Get([FromHeader(Name = "X-Tenant-ID")] string tenantId)
    {
        return Ok(_log.Where(x => x.TenantId == tenantId));
    }
}
