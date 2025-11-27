using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingRules.Commands.UpdateFlaggingRule
{
    public record UpdateFlaggingRuleCommand(
        int FlaggingRuleId,
        int TestDefinitionId,
        int FlaggingDefinitionId,
        double? LowerLimit,
        double? UpperLimit,
        double Tolerance
    ) : IRequest<FlaggingRuleDto>;
}
