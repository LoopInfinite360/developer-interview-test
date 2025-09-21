using FluentAssertions;
using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class RebateServiceTests
{
    private static (RebateService sut, Mock<IRebateDataStore> rebates, Mock<IProductDataStore> products) BuildSut(IIncentiveCalculator calc)
    {
        var rebates = new Mock<IRebateDataStore>(MockBehavior.Strict);
        var products = new Mock<IProductDataStore>(MockBehavior.Strict);

        var resolver = new IncentiveCalculatorResolver(new[] { calc });

        var sut = new RebateService(rebates.Object, products.Object, resolver);
        return (sut, rebates, products);
    }

    [Fact]
    public void FixedCashAmount_Success_StoresResult()
    {
        // Arrange
        var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount, Amount = 100m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        var calc = new FixedCashAmountCalculator();
        var (sut, rebates, products) = BuildSut(calc);

        rebates.Setup(r => r.GetRebate("R1")).Returns(rebate);
        products.Setup(p => p.GetProduct("P1")).Returns(product);
        rebates.Setup(r => r.StoreCalculationResult(rebate, 100m));

        var req = new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 5 };

        // Act
        var res = sut.Calculate(req);

        // Assert
        res.Success.Should().BeTrue();
        rebates.VerifyAll();
        products.VerifyAll();
    }

    [Fact]
    public void FixedRateRebate_InvalidInputs_Fails()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedRateRebate, Percentage = 0m };
        var product = new Product { Price = 0m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };

        var calc = new FixedRateRebateCalculator();
        var (sut, rebates, products) = BuildSut(calc);

        rebates.Setup(r => r.GetRebate("R2")).Returns(rebate);
        products.Setup(p => p.GetProduct("P2")).Returns(product);

        var req = new CalculateRebateRequest { RebateIdentifier = "R2", ProductIdentifier = "P2", Volume = 0 };

        var res = sut.Calculate(req);

        res.Success.Should().BeFalse();
        rebates.Verify(r => r.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public void AmountPerUom_Success_ComputesVolumeBasedAmount()
    {
        var rebate = new Rebate { Incentive = IncentiveType.AmountPerUom, Amount = 12.5m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };

        var calc = new AmountPerUomCalculator();
        var (sut, rebates, products) = BuildSut(calc);

        rebates.Setup(r => r.GetRebate("R3")).Returns(rebate);
        products.Setup(p => p.GetProduct("P3")).Returns(product);
        rebates.Setup(r => r.StoreCalculationResult(rebate, 12.5m * 8));

        var req = new CalculateRebateRequest { RebateIdentifier = "R3", ProductIdentifier = "P3", Volume = 8 };

        var res = sut.Calculate(req);

        res.Success.Should().BeTrue();
        rebates.VerifyAll();
        products.VerifyAll();
    }

    [Fact]
    public void UnknownIncentiveType_Fails()
    {
        var rebate = new Rebate { Incentive = (IncentiveType)999 };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        var calc = new FixedCashAmountCalculator();
        var (sut, rebates, products) = BuildSut(calc);

        rebates.Setup(r => r.GetRebate("R4")).Returns(rebate);
        products.Setup(p => p.GetProduct("P4")).Returns(product);

        var req = new CalculateRebateRequest { RebateIdentifier = "R4", ProductIdentifier = "P4", Volume = 1 };

        var res = sut.Calculate(req);

        res.Success.Should().BeFalse();
        rebates.Verify(r => r.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }
}
