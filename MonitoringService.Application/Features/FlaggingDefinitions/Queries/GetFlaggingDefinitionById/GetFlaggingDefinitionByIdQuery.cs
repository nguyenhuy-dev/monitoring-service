using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetFlaggingDefinitionById
{
    public record GetFlaggingDefinitionByIdQuery(int Id) : IRequest<FlaggingDefinitionDto?>;
}
