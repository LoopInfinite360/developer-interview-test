using Smartwyre.DeveloperTest.Types;
namespace Smartwyre.DeveloperTest.Services.Incentives
{
    public interface IIncentiveCalculator
    {
        IncentiveType IncentiveType { get; }

        // Returns (success, amount, failureReason)
        (bool ok, decimal amount, string? reason) TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request);
    }
}
