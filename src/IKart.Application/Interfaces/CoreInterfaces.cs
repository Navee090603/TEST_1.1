using IKart.Domain.Entities;

namespace IKart.Application.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    IQueryable<T> Query();
    void Update(T entity);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IDisposable> BeginTransactionAsync(CancellationToken ct = default);
}

public interface IRazorpayService
{
    Task<(string orderId, string key)> CreateOrderAsync(decimal amount, string receipt, CancellationToken ct);
    bool VerifySignature(string orderId, string paymentId, string signature);
}

public interface IEncryptionService
{
    string Encrypt(string value);
    string Decrypt(string value);
}

public interface IFraudService
{
    Task<IReadOnlyList<string>> DetectFraudSignalsAsync(Guid userId, Guid? cardId, decimal amount, string ipAddress, string geo, CancellationToken ct);
}

public interface ICreditBillingService
{
    Task GenerateMonthlyStatementsAsync(CancellationToken ct);
    Task ApplyRepaymentAsync(CreditRepaymentRequest request, CancellationToken ct);
}

public interface IOrderService
{
    Task<Guid> CreatePendingOrderAsync(CreateOrderRequest request, CancellationToken ct);
    Task MarkOrderPaidAsync(Guid orderId, string providerOrderId, string signature, CancellationToken ct);
}
