using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetAllFlaggingDefinitions
{
    public class GetAllFlaggingDefinitionsQueryHandler : IRequestHandler<GetAllFlaggingDefinitionsQuery, IEnumerable<FlaggingDefinitionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllFlaggingDefinitionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<FlaggingDefinitionDto>> Handle(GetAllFlaggingDefinitionsQuery request, CancellationToken cancellationToken)
        {
            var entities = await _unitOfWork.FlaggingDefinitions.GetAllAsync(cancellationToken);

            return entities.Select(e => new FlaggingDefinitionDto
            {
                FlaggingDefinitionId = e.FlaggingDefinitionId,
                FlagCode = e.FlagCode,
                FlagDescription = e.FlagDescription,
            }).ToList();
        }
    }
}
