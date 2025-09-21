using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Incentives;
using Smartwyre.DeveloperTest.Types;
using System;

var services = new ServiceCollection();

// Data stores
services.AddSingleton<IRebateDataStore, RebateDataStore>();
services.AddSingleton<IProductDataStore, ProductDataStore>();

// Incentive calculators
services.AddSingleton<IIncentiveCalculator, FixedCashAmountCalculator>();
services.AddSingleton<IIncentiveCalculator, FixedRateRebateCalculator>();
services.AddSingleton<IIncentiveCalculator, AmountPerUomCalculator>();
services.AddSingleton<IIncentiveCalculatorResolver, IncentiveCalculatorResolver>();

// Rebate service
services.AddSingleton<IRebateService, RebateService>();

var sp = services.BuildServiceProvider();
var svc = sp.GetRequiredService<IRebateService>();

// Simple CLI
Console.Write("Rebate Id: ");
var rebateId = Console.ReadLine();

Console.Write("Product Id: ");
var productId = Console.ReadLine();

Console.Write("Volume (number): ");
decimal.TryParse(Console.ReadLine(), out var volume);

var req = new CalculateRebateRequest
{
    RebateIdentifier = rebateId ?? "",
    ProductIdentifier = productId ?? "",
    Volume = volume
};

var res = svc.Calculate(req);
Console.WriteLine(res.Success ? "Rebate calculation stored." : "Calculation failed.");
