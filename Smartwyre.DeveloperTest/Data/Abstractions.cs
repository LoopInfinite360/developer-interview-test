using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public interface IProductDataStore
{
    Product? GetProduct(string productIdentifier);
}

public interface IRebateDataStore
{
    Rebate? GetRebate(string rebateIdentifier);
    void StoreCalculationResult(Rebate rebate, decimal rebateAmount);
}
