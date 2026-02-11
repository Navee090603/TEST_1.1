using IKart.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IKart.Presentation.Controllers;

[ApiController]
[Route("api/payments")]
public sealed class PaymentsController : ControllerBase
{
    [HttpPost("razorpay/order")]
    [Authorize(Policy = "UserOnly")]
    public async Task<IActionResult> CreateRazorpayOrder([FromBody] decimal amount, [FromServices] IRazorpayService service, CancellationToken ct)
    {
        var receipt = $"ikart_{Guid.NewGuid():N}";
        var (orderId, key) = await service.CreateOrderAsync(amount, receipt, ct);
        return Ok(new { orderId, key, amount, currency = "INR" });
    }

    [HttpPost("razorpay/webhook")]
    [AllowAnonymous]
    public IActionResult HandleWebhook([FromHeader(Name = "X-Razorpay-Signature")] string signature)
    {
        // Validate against webhook secret and reject replay using event id.
        return Ok(new { received = true, signature });
    }
}
