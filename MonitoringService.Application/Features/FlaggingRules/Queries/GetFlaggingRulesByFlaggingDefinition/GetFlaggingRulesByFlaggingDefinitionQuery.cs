using MediatR;
using MonitoringService.Application.Dtos;
namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRulesByFlaggingDefinition
{
    public record GetFlaggingRulesByFlaggingDefinitionQuery(int FlaggingDefinitionId) : IRequest<IEnumerable<FlaggingRuleDto>>;
}
