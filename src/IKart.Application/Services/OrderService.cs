using IKart.Application.DTOs;
using IKart.Application.Interfaces;
using IKart.Domain.Entities;
using IKart.Domain.Enums;

namespace IKart.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IRepository<Order> _orders;
    private readonly IRepository<Product> _products;
    private readonly IRepository<Payment> _payments;
    private readonly IUnitOfWork _uow;

    public OrderService(IRepository<Order> orders, IRepository<Product> products, IRepository<Payment> payments, IUnitOfWork uow)
    {
        _orders = orders;
        _products = products;
        _payments = payments;
        _uow = uow;
    }

    public async Task<Guid> CreatePendingOrderAsync(CreateOrderRequest request, CancellationToken ct)
    {
        var productMap = _products.Query().Where(p => request.Items.Select(i => i.ProductId).Contains(p.Id)).ToDictionary(p => p.Id);
        var order = new Order { UserId = request.UserId };

        foreach (var item in request.Items)
        {
            if (!productMap.TryGetValue(item.ProductId, out var product) || product.Stock < item.Quantity)
                throw new InvalidOperationException("Cart item out of stock.");

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        order.Subtotal = order.Items.Sum(x => x.Quantity * x.UnitPrice);
        order.Tax = Math.Round(order.Subtotal * 0.18m, 2);
        order.ShippingFee = order.Subtotal > 1000 ? 0 : 60;
        order.Discount = string.IsNullOrWhiteSpace(request.CouponCode) ? 0 : 50;
        order.TotalAmount = order.Subtotal + order.Tax + order.ShippingFee - order.Discount;

        await _orders.AddAsync(order, ct);
        await _uow.SaveChangesAsync(ct);
        return order.Id;
    }

    public async Task MarkOrderPaidAsync(Guid orderId, string providerOrderId, string signature, CancellationToken ct)
    {
        var order = await _orders.GetByIdAsync(orderId, ct) ?? throw new KeyNotFoundException("Order not found");
        if (order.Status != OrderStatus.Pending) return; // idempotent protection

        var payment = _payments.Query().FirstOrDefault(p => p.OrderId == orderId && p.ProviderOrderId == providerOrderId);
        if (payment is null) throw new InvalidOperationException("Payment not found");

        order.Status = OrderStatus.Paid;
        payment.Status = PaymentStatus.Success;
        payment.ProviderSignature = signature;

        foreach (var item in order.Items)
        {
            var product = await _products.GetByIdAsync(item.ProductId, ct) ?? throw new KeyNotFoundException("Product missing");
            product.ReserveStock(item.Quantity);
            _products.Update(product);
        }

        _orders.Update(order);
        _payments.Update(payment);
        await _uow.SaveChangesAsync(ct);
    }
}
