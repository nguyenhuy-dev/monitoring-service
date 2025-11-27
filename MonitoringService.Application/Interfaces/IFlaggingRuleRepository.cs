using MonitoringService.Domain.Entities;

namespace MonitoringService.Application.Interfaces;

public interface IFlaggingRuleRepository
{
    Task<IEnumerable<FlaggingRule>> GetFlaggingRulesIncludeAllByTestDefinitionIdAsync(int testDefinitionId, CancellationToken cancellationToken);
}
