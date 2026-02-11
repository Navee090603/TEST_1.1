using IKart.Application.Interfaces;
using IKart.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IKart.Infrastructure.Repositories;

public sealed class Repository<T> : IRepository<T> where T : class
{
    private readonly IKartDbContext _db;
    public Repository(IKartDbContext db) => _db = db;

    public Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) => _db.Set<T>().FindAsync([id], ct).AsTask();
    public async Task AddAsync(T entity, CancellationToken ct = default) => await _db.Set<T>().AddAsync(entity, ct);
    public IQueryable<T> Query() => _db.Set<T>().AsQueryable();
    public void Update(T entity) => _db.Set<T>().Update(entity);
}

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IKartDbContext _db;
    public UnitOfWork(IKartDbContext db) => _db = db;

    public async Task<IDisposable> BeginTransactionAsync(CancellationToken ct = default) => await _db.Database.BeginTransactionAsync(ct);
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
