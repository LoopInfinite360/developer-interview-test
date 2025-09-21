using Smartwyre.DeveloperTest.Types;
using Smartwyre.DeveloperTest.Services.Incentives;

namespace Smartwyre.DeveloperTest.Services.Incentives;
public sealed class FixedRateRebateCalculator : IIncentiveCalculator
{
    public IncentiveType IncentiveType => IncentiveType.FixedRateRebate;

    public (bool ok, decimal amount, string? reason) TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (rebate is null) return (false, 0m, "Rebate not found");
        if (product is null) return (false, 0m, "Product not found");
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate))
            return (false, 0m, "Product does not support FixedRateRebate");
        if (rebate.Percentage <= 0 || product.Price <= 0 || request.Volume <= 0)
            return (false, 0m, "Percentage, product price and volume must be > 0");

        var amount = product.Price * rebate.Percentage * request.Volume;
        return (true, amount, null);
    }
}