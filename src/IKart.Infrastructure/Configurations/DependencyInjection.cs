using IKart.Application.Interfaces;
using IKart.Application.Services;
using IKart.Infrastructure.Background;
using IKart.Infrastructure.Payments;
using IKart.Infrastructure.Persistence;
using IKart.Infrastructure.Repositories;
using IKart.Infrastructure.Security;
using IKart.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IKart.Infrastructure.Configurations;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<IKartDbContext>(opt =>
            opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ICreditBillingService, CreditBillingService>();
        services.AddScoped<IFraudService, FraudService>();

        services.AddSingleton<IEncryptionService>(new AesEncryptionService(configuration["Security:EncryptionKey"] ?? "dev-only-key"));
        services.AddSingleton<IRazorpayService>(new RazorpayService(configuration["Razorpay:Key"] ?? "rzp_test", configuration["Razorpay:Secret"] ?? "secret"));
        services.AddHostedService<BillingCycleHostedService>();
        return services;
    }
}
