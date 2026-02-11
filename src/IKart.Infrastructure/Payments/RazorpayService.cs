using System.Security.Cryptography;
using System.Text;
using IKart.Application.Interfaces;

namespace IKart.Infrastructure.Payments;

public sealed class RazorpayService : IRazorpayService
{
    private readonly string _key;
    private readonly string _secret;

    public RazorpayService(string key, string secret)
    {
        _key = key;
        _secret = secret;
    }

    public Task<(string orderId, string key)> CreateOrderAsync(decimal amount, string receipt, CancellationToken ct)
    {
        var orderId = $"order_{Guid.NewGuid():N}";
        return Task.FromResult((orderId, _key));
    }

    public bool VerifySignature(string orderId, string paymentId, string signature)
    {
        var payload = $"{orderId}|{paymentId}";
        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(_secret), Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).Equals(signature, StringComparison.OrdinalIgnoreCase);
    }
}
