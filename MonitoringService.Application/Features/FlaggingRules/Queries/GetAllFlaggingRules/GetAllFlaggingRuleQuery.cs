using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetAllFlaggingRule
{
    public record GetAllFlaggingRulesQuery : IRequest<IEnumerable<FlaggingRuleDto>>;
}
