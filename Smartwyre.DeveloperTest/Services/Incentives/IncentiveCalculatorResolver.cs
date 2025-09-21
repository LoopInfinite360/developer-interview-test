using Smartwyre.DeveloperTest.Types;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Services.Incentives;

public interface IIncentiveCalculatorResolver
{
    IIncentiveCalculator? Resolve(IncentiveType type);
}

public sealed class IncentiveCalculatorResolver : IIncentiveCalculatorResolver
{
    private readonly IReadOnlyDictionary<IncentiveType, IIncentiveCalculator> _map;

    public IncentiveCalculatorResolver(IEnumerable<IIncentiveCalculator> calculators)
    {
        _map = calculators.ToDictionary(c => c.IncentiveType, c => c);
    }

    public IIncentiveCalculator? Resolve(IncentiveType type)
        => _map.TryGetValue(type, out var calc) ? calc : null;
}
