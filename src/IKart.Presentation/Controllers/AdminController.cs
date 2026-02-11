using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IKart.Presentation.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminController : ControllerBase
{
    [HttpGet("reports")]
    public IActionResult ExportReports() => Ok(new { Message = "CSV export queued" });

    [HttpPost("users/{userId:guid}/block")]
    public IActionResult BlockUser(Guid userId) => Ok(new { userId, status = "Blocked" });

    [HttpPost("users/{userId:guid}/unblock")]
    public IActionResult UnBlockUser(Guid userId) => Ok(new { userId, status = "Active" });
}
