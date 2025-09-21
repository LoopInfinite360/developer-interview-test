using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Incentives;

public sealed class AmountPerUomCalculator : IIncentiveCalculator
{
    public IncentiveType IncentiveType => IncentiveType.AmountPerUom;

    public (bool ok, decimal amount, string? reason) TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (rebate is null) return (false, 0m, "Rebate not found");
        if (product is null) return (false, 0m, "Product not found");
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom))
            return (false, 0m, "Product does not support AmountPerUom");
        if (rebate.Amount <= 0 || request.Volume <= 0)
            return (false, 0m, "Rebate amount and volume must be > 0");

        var amount = rebate.Amount * request.Volume;
        return (true, amount, null);
    }
}
