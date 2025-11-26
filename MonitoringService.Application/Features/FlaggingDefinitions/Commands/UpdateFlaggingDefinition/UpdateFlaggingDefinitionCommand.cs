using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Commands.UpdateFlaggingDefinition
{
    public record UpdateFlaggingDefinitionCommand(
        int FlaggingDefinitionId,
        string FlagCode,
        string FlagDescription
    ) : IRequest<UpdateFlaggingDefinitionDto>;
}
