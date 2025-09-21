using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebates;
    private readonly IProductDataStore _products;
    private readonly IIncentiveCalculatorResolver _resolver;

    public RebateService(
        IRebateDataStore rebates,
        IProductDataStore products,
        IIncentiveCalculatorResolver resolver)
    {
        _rebates = rebates;
        _products = products;
        _resolver = resolver;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var result = new CalculateRebateResult();

        if (request is null ||
            string.IsNullOrWhiteSpace(request.RebateIdentifier) ||
            string.IsNullOrWhiteSpace(request.ProductIdentifier))
        {
            result.Success = false;
            return result;
        }

        var rebate = _rebates.GetRebate(request.RebateIdentifier);
        var product = _products.GetProduct(request.ProductIdentifier);

        if (rebate is null || product is null)
        {
            result.Success = false;
            return result;
        }

        var calculator = _resolver.Resolve(rebate.Incentive);
        if (calculator is null)
        {
            result.Success = false; // unknown/unsupported incentive type
            return result;
        }

        var (ok, amount, _) = calculator.TryCalculate(rebate, product, request);
        result.Success = ok;

        if (ok)
        {
            _rebates.StoreCalculationResult(rebate, amount);
        }

        return result;
    }
}
