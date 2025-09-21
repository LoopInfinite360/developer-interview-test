using Smartwyre.DeveloperTest.Types;
using Smartwyre.DeveloperTest.Services.Incentives;

namespace Smartwyre.DeveloperTest.Services.Incentives;
public sealed class FixedCashAmountCalculator : IIncentiveCalculator
{
    public IncentiveType IncentiveType => IncentiveType.FixedCashAmount;

    public (bool ok, decimal amount, string? reason) TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (rebate is null) return (false, 0m, "Rebate not found");
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount))
            return (false, 0m, "Product does not support FixedCashAmount");
        if (rebate.Amount <= 0) return (false, 0m, "Rebate amount must be > 0");

        return (true, rebate.Amount, null);
    }
}