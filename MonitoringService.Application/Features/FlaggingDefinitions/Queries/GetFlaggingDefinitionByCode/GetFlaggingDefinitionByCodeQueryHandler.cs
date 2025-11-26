using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetFlaggingDefinitionByCode
{
    public class GetFlaggingDefinitionByCodeQueryHandler : IRequestHandler<GetFlaggingDefinitionByCodeQuery, FlaggingDefinitionDto?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetFlaggingDefinitionByCodeQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FlaggingDefinitionDto?> Handle(GetFlaggingDefinitionByCodeQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.FlaggingDefinitions.GetByFlagCodeAsync(request.FlagCode, cancellationToken);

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
