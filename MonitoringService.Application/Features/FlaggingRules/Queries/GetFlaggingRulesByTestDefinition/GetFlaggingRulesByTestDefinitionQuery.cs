using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRulesByTestDefinition
{
    public record GetFlaggingRulesByTestDefinitionQuery(int TestDefinitionId) : IRequest<IEnumerable<FlaggingRuleDto>>;
}
