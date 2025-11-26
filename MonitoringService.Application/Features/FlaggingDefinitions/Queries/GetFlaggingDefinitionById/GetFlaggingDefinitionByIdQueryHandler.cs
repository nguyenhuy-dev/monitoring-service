
using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetFlaggingDefinitionById
{
    public class GetFlaggingDefinitionByIdQueryHandler : IRequestHandler<GetFlaggingDefinitionByIdQuery, FlaggingDefinitionDto?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetFlaggingDefinitionByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FlaggingDefinitionDto?> Handle(GetFlaggingDefinitionByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.FlaggingDefinitions.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
                return null;

            return new FlaggingDefinitionDto
            {
                FlaggingDefinitionId = entity.FlaggingDefinitionId,
                FlagCode = entity.FlagCode,
                FlagDescription = entity.FlagDescription
            };
        }
    }
}