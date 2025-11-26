using MediatR;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Commands.DeleteFlaggingDefinition
{
    public record DeleteFlaggingDefinitionCommand(int Id) : IRequest<bool>;
}
