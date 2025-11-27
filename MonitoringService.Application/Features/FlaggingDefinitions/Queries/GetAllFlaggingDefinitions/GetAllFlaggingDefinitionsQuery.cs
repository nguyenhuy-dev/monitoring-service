using MediatR;
using MonitoringService.Application.Dtos;
namespace MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetAllFlaggingDefinitions
{
    public record GetAllFlaggingDefinitionsQuery : IRequest<IEnumerable<FlaggingDefinitionDto>>;
}
