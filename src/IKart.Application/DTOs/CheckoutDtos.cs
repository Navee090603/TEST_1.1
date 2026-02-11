namespace IKart.Application.DTOs;

public sealed record CheckoutItemDto(Guid ProductId, int Quantity);
public sealed record CreateOrderRequest(Guid UserId, string CouponCode, IReadOnlyList<CheckoutItemDto> Items);
public sealed record RazorpayCreateOrderResponse(string ProviderOrderId, decimal Amount, string Currency, string Key);
public sealed record CreditRepaymentRequest(Guid StatementId, decimal Amount, string IdempotencyKey);
