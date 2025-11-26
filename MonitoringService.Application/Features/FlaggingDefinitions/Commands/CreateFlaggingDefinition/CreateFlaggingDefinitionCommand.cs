using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Commands.CreateFlaggingDefinition
{
    public record CreateFlaggingDefinitionCommand(
        string FlagCode,
        string FlagDescription
    ) : IRequest<FlaggingDefinitionDto>;
}
