using System.Linq.Expressions;
using IKart.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IKart.Infrastructure.Persistence;

public sealed class IKartDbContext : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>
{
    public IKartDbContext(DbContextOptions<IKartDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<CreditCardApplication> CreditCardApplications => Set<CreditCardApplication>();
    public DbSet<CreditCard> CreditCards => Set<CreditCard>();
    public DbSet<CreditTransaction> CreditTransactions => Set<CreditTransaction>();
    public DbSet<CreditStatement> CreditStatements => Set<CreditStatement>();
    public DbSet<FraudLog> FraudLogs => Set<FraudLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        foreach (var type in builder.Model.GetEntityTypes().Where(t => t.FindProperty("RowVersion") != null))
        {
            builder.Entity(type.ClrType).Property("RowVersion").IsRowVersion();
            builder.Entity(type.ClrType).HasQueryFilter(CreateSoftDeleteFilter(type.ClrType));
        }

        builder.Entity<Product>().HasIndex(p => new { p.Name, p.IsDeleted });
        builder.Entity<Payment>().HasIndex(p => p.IdempotencyKey).IsUnique();
        builder.Entity<CreditCard>().HasIndex(c => c.Last4);
        builder.Entity<CreditCardApplication>().HasIndex(c => c.Pan);
    }

    private static LambdaExpression CreateSoftDeleteFilter(Type clrType)
    {
        var parameter = Expression.Parameter(clrType, "e");
        var prop = Expression.Property(parameter, "IsDeleted");
        var body = Expression.Equal(prop, Expression.Constant(false));
        return Expression.Lambda(body, parameter);
    }
}
