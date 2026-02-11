using IKart.Application.DTOs;
using IKart.Application.Interfaces;
using IKart.Domain.Entities;

namespace IKart.Application.Services;

public sealed class CreditBillingService : ICreditBillingService
{
    private readonly IRepository<CreditCard> _cards;
    private readonly IRepository<CreditTransaction> _transactions;
    private readonly IRepository<CreditStatement> _statements;
    private readonly IUnitOfWork _uow;

    public CreditBillingService(IRepository<CreditCard> cards, IRepository<CreditTransaction> transactions, IRepository<CreditStatement> statements, IUnitOfWork uow)
    {
        _cards = cards;
        _transactions = transactions;
        _statements = statements;
        _uow = uow;
    }

    public async Task GenerateMonthlyStatementsAsync(CancellationToken ct)
    {
        var month = new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var cards = _cards.Query().Where(c => !c.IsDeleted).ToList();
        foreach (var card in cards)
        {
            var purchases = _transactions.Query().Where(t => t.CreditCardId == card.Id && t.CreatedOnUtc.Month == month.Month).Sum(t => t.Amount);
            var statement = new CreditStatement
            {
                CreditCardId = card.Id,
                StatementMonth = month,
                Purchases = purchases,
                PreviousBalance = 0,
                Interest = purchases > 0 ? purchases * 0.03m : 0,
                LateFee = 0,
                MinimumDue = Math.Round(purchases * 0.05m, 2),
                TotalDue = purchases + (purchases > 0 ? purchases * 0.03m : 0),
                DueDate = month.AddMonths(1).AddDays(18)
            };
            await _statements.AddAsync(statement, ct);
        }

        await _uow.SaveChangesAsync(ct);
    }

    public async Task ApplyRepaymentAsync(CreditRepaymentRequest request, CancellationToken ct)
    {
        var statement = await _statements.GetByIdAsync(request.StatementId, ct) ?? throw new KeyNotFoundException("Statement not found");
        if (statement.IsPaid) throw new InvalidOperationException("Double repayment prevented");
        if (request.Amount <= 0) throw new InvalidOperationException("Invalid repayment amount");

        statement.TotalDue -= request.Amount;
        statement.IsPaid = statement.TotalDue <= 0;
        _statements.Update(statement);

        var card = await _cards.GetByIdAsync(statement.CreditCardId, ct) ?? throw new KeyNotFoundException("Card not found");
        card.AvailableLimit += request.Amount;
        _cards.Update(card);

        await _uow.SaveChangesAsync(ct);
    }
}
