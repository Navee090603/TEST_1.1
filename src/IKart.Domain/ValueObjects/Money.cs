namespace IKart.Domain.ValueObjects;

public record Money(decimal Amount, string Currency = "INR")
{
    public static Money Zero(string currency = "INR") => new(0, currency);
    public Money Add(Money other) => other.Currency == Currency
        ? this with { Amount = Amount + other.Amount }
        : throw new InvalidOperationException("Currency mismatch");
}
