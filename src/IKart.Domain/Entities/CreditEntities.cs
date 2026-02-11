using IKart.Domain.Common;
using IKart.Domain.Enums;

namespace IKart.Domain.Entities;

public sealed class CreditCardApplication : BaseEntity
{
    public Guid UserId { get; set; }
    public required string Pan { get; set; }
    public required string Aadhaar { get; set; }
    public decimal AnnualIncome { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public int RiskScore { get; set; }
    public CreditApplicationStatus Status { get; set; } = CreditApplicationStatus.Pending;
    public string? AdminRemarks { get; set; }
}

public sealed class CreditCard : BaseEntity
{
    public Guid UserId { get; set; }
    public CardType CardType { get; set; }
    public required string EncryptedCardNumber { get; set; }
    public required string Last4 { get; set; }
    public required string EncryptedCvv { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal AvailableLimit { get; set; }
    public CreditCardStatus Status { get; set; } = CreditCardStatus.Active;
    public int FailedPinAttempts { get; set; }
}

public sealed class CreditTransaction : BaseEntity
{
    public Guid CreditCardId { get; set; }
    public Guid? OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}

public sealed class CreditStatement : BaseEntity
{
    public Guid CreditCardId { get; set; }
    public DateOnly StatementMonth { get; set; }
    public decimal PreviousBalance { get; set; }
    public decimal Purchases { get; set; }
    public decimal Interest { get; set; }
    public decimal LateFee { get; set; }
    public decimal MinimumDue { get; set; }
    public decimal TotalDue { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsPaid { get; set; }
}

public sealed class FraudLog : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid? CreditCardId { get; set; }
    public string RuleName { get; set; } = string.Empty;
    public string Severity { get; set; } = "High";
    public string Message { get; set; } = string.Empty;
}
