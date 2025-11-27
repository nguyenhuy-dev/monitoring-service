using MediatR;
using MonitoringService.Application.Dtos;
namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetAllFlaggingRules
{
    public record GetAllFlaggingRulesQuery : IRequest<IEnumerable<FlaggingRuleDto>>;
}
