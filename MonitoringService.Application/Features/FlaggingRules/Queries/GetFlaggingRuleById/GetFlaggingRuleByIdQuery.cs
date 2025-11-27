using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRuleById
{
    public record GetFlaggingRuleByIdQuery(int Id) : IRequest<FlaggingRuleDto?>;
}
