Smartwyre Developer Test — Instructions
1) Design Choices (Why this design)

Goals: SOLID, testability, extensibility, readability.

Strategy Pattern for incentives:
Each incentive type is a small class implementing IIncentiveCalculator. This removes the big switch and keeps RebateService closed for modification but open for extension.

DIP & testability via interfaces:
IProductDataStore and IRebateDataStore make data access mockable; RebateService depends on abstractions, not concrete stores.

Resolver/Factory for calculators:
IIncentiveCalculatorResolver maps IncentiveType → calculator, letting DI compose available strategies. Adding a new incentive is add-only (no edits to existing code).

Validation at the edge of each strategy:
Inputs required by a specific incentive (e.g., percentage, volume) are validated within that calculator—this localizes rules and makes failures obvious.

Small, focused methods:
Orchestration sits in RebateService; math & rules live in calculators; persistence stays in data stores.

2) How the Solution Works (Walkthrough)

Input received (CalculateRebateRequest with RebateIdentifier, ProductIdentifier, Volume).

Load data via IRebateDataStore.GetRebate and IProductDataStore.GetProduct.

Resolve calculator using IIncentiveCalculatorResolver.Resolve(rebate.Incentive).

Try calculation with the resolved strategy.

If validation fails, returns (ok: false, amount: 0).

If valid, computes the amount.

Persist result only when ok == true via IRebateDataStore.StoreCalculationResult.

Return CalculateRebateResult { Success = ok }.

Adding a New Incentive (example flow)

Create XyzIncentiveCalculator : IIncentiveCalculator.

Implement IncentiveType Xyz, validations, and amount logic.

Register it in DI: services.AddSingleton<IIncentiveCalculator, XyzIncentiveCalculator>();

Done—no changes to RebateService.

3) Project Structure (key parts)
Smartwyre.DeveloperTest.Data/
  IProductDataStore.cs
  IRebateDataStore.cs
  ProductDataStore.cs
  RebateDataStore.cs

Smartwyre.DeveloperTest.Services/
  IRebateService.cs
  RebateService.cs
  Incentives/
    IIncentiveCalculator.cs
    IncentiveCalculatorResolver.cs
    FixedCashAmountCalculator.cs
    FixedRateRebateCalculator.cs
    AmountPerUomCalculator.cs

Smartwyre.DeveloperTest.Runner/
  Program.cs

Smartwyre.DeveloperTest.Tests/
  RebateServiceTests.cs

4) Build, Test, Run
Prerequisites

.NET SDK (LTS, e.g., 8.0.x)

Build & Test
dotnet restore
dotnet build -c Release
dotnet test -c Release --no-build

Run the console (interactive prompts)
dotnet run --project Smartwyre.DeveloperTest.Runner

Run with arguments
dotnet run --project Smartwyre.DeveloperTest.Runner -- \
  --rebate R1 --product P1 --volume 10


The runner composes DI, resolves IRebateService, accepts prompts or CLI args, calls Calculate, prints success/failure, and (on success) the calculation is stored via IRebateDataStore.

5) Unit Tests (what’s covered)

Happy paths for:

FixedCashAmount

FixedRateRebate

AmountPerUom

Failure paths:

Missing rebate/product

Unsupported incentive on product

Invalid inputs (zero/negative price, amount, percentage, or volume)

Unknown incentive type (no calculator registered)

Behavioral checks:

StoreCalculationResult is only called when calculation succeeds.

Tests use xUnit + Moq + FluentAssertions. Stores are mocked; calculators are real (unit-testing the logic).

6) Notable Implementation Details

Null-safety: All data fetches are null-checked before use.

Separation of concerns:
RebateService orchestrates; calculators validate & compute; data stores read/write.

Extensibility: New incentives don’t require editing a central switch; just register another calculator.

Readability: Each rule is close to the calculation that needs it.

7) Assumptions

Data stores are simplified (DB code elided). The runner works without a real DB (can be swapped with in-memory stores for demo).

CalculateRebateResult requires only a Success flag per the original brief; amount persistence happens inside the service.

8) Time Spent (approx.)

Refactor & DI: ~25–30 min

Calculators & resolver: ~15–20 min

Tests & runner: ~15–20 min

README/Instructions & polish: ~10–15 min

9) How to Verify (Checklist)

✅ dotnet build -c Release — succeeds

✅ dotnet test -c Release — all green

✅ Runner works with prompts and args

✅ Adding a new calculator requires no changes to RebateService

✅ Code is commented where useful; names are self-explanatory