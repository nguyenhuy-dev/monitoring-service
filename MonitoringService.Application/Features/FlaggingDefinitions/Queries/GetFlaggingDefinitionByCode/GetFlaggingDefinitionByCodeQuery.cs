using MediatR;
using MonitoringService.Application.Dtos;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetFlaggingDefinitionByCode
{
    public record GetFlaggingDefinitionByCodeQuery(string FlagCode) : IRequest<FlaggingDefinitionDto?>;
}
