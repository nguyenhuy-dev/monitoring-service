using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingRules.Commands.CreateFlaggingRule
{
    public record CreateFlaggingRuleCommand(
        int TestDefinitionId,
        int FlaggingDefinitionId,
        double? LowerLimit,
        double? UpperLimit,
        double Tolerance
    ) : IRequest<FlaggingRuleDto>;
}
