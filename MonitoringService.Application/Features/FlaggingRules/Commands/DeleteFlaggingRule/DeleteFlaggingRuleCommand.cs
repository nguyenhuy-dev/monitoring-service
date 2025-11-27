using MediatR;

namespace MonitoringService.Application.Features.FlaggingRules.Commands.DeleteFlaggingRule
{
    public record DeleteFlaggingRuleCommand(int Id) : IRequest<bool>;
}
