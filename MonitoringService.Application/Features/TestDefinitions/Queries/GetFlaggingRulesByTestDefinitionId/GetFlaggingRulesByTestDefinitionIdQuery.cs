using MonitoringService.Application.Interfaces.Message;
using MonitoringService.Domain.Entities;
namespace MonitoringService.Application.Features.TestDefinitions.Queries.GetFlaggingRulesByTestDefinitionId
{
    public sealed record GetFlaggingRulesByTestDefinitionIdQuery(int TestDefinitionId) : IQuery<List<FlaggingRule>>;
}
