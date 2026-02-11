using FluentValidation;
using IKart.Application.DTOs;
using IKart.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IKart.Presentation.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Policy = "UserOnly")]
public sealed class OrdersController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderRequest request,
        [FromServices] IOrderService orderService,
        [FromServices] IValidator<CreateOrderRequest> validator,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var orderId = await orderService.CreatePendingOrderAsync(request, ct);
        return Accepted(new { orderId });
    }

    [HttpPost("{orderId:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid orderId, [FromBody] PaymentConfirmationModel model, [FromServices] IOrderService orderService, CancellationToken ct)
    {
        await orderService.MarkOrderPaidAsync(orderId, model.ProviderOrderId, model.Signature, ct);
        return Ok();
    }
}

public sealed record PaymentConfirmationModel(string ProviderOrderId, string Signature);
