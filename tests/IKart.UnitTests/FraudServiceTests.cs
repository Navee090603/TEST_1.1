using IKart.Application.Interfaces;
using IKart.Domain.Entities;
using IKart.Infrastructure.Services;
using Moq;
using Xunit;

namespace IKart.UnitTests;

public class FraudServiceTests
{
    [Fact]
    public async Task DetectFraudSignals_ShouldFlagLargeAmount()
    {
        var fraudRepo = new Mock<IRepository<FraudLog>>();
        var txRepo = new Mock<IRepository<CreditTransaction>>();
        txRepo.Setup(x => x.Query()).Returns(new List<CreditTransaction>().AsQueryable());
        var service = new FraudService(fraudRepo.Object, txRepo.Object);

        var result = await service.DetectFraudSignalsAsync(Guid.NewGuid(), Guid.NewGuid(), 200000, "10.0.0.1", "US", CancellationToken.None);

        Assert.Contains(result, x => x.Contains("Credit limit anomaly"));
    }
}
