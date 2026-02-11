using IKart.Application.Interfaces;
using IKart.Domain.Entities;

namespace IKart.Infrastructure.Services;

public sealed class FraudService : IFraudService
{
    private readonly IRepository<FraudLog> _fraudLogs;
    private readonly IRepository<CreditTransaction> _transactions;

    public FraudService(IRepository<FraudLog> fraudLogs, IRepository<CreditTransaction> transactions)
    {
        _fraudLogs = fraudLogs;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<string>> DetectFraudSignalsAsync(Guid userId, Guid? cardId, decimal amount, string ipAddress, string geo, CancellationToken ct)
    {
        var flags = new List<string>();
        var lastMinuteCount = _transactions.Query().Count(t => t.CreatedOnUtc > DateTime.UtcNow.AddMinutes(-1) && t.CreditCardId == cardId);
        if (lastMinuteCount >= 3) flags.Add("Multiple rapid transactions detected");
        if (amount > 100000) flags.Add("Credit limit anomaly");
        if (geo != "IN") flags.Add("Geo-location mismatch");
        if (ipAddress.StartsWith("10.")) flags.Add("Suspicious private network IP change");

        foreach (var rule in flags)
            await _fraudLogs.AddAsync(new FraudLog { UserId = userId, CreditCardId = cardId, RuleName = rule, Message = rule }, ct);

        return flags;
    }
}
