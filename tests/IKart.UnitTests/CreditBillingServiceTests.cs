using IKart.Application.DTOs;
using IKart.Application.Interfaces;
using IKart.Application.Services;
using IKart.Domain.Entities;
using Moq;
using Xunit;

namespace IKart.UnitTests;

public class CreditBillingServiceTests
{
    [Fact]
    public async Task ApplyRepayment_ShouldPreventDoubleRepayment()
    {
        var stmt = new CreditStatement { Id = Guid.NewGuid(), CreditCardId = Guid.NewGuid(), IsPaid = true, TotalDue = 0 };
        var statements = new Mock<IRepository<CreditStatement>>();
        var cards = new Mock<IRepository<CreditCard>>();
        var tx = new Mock<IRepository<CreditTransaction>>();
        var uow = new Mock<IUnitOfWork>();
        statements.Setup(x => x.GetByIdAsync(stmt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(stmt);

        var service = new CreditBillingService(cards.Object, tx.Object, statements.Object, uow.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.ApplyRepaymentAsync(new CreditRepaymentRequest(stmt.Id, 100, "idemp"), CancellationToken.None));
    }
}
