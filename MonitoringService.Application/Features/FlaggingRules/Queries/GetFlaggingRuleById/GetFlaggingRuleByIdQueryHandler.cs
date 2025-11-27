using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRuleById
{
    public class GetFlaggingRuleByIdQueryHandler : IRequestHandler<GetFlaggingRuleByIdQuery, FlaggingRuleDto?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetFlaggingRuleByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FlaggingRuleDto?> Handle(GetFlaggingRuleByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.FlaggingRules.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
                return null;

            return new FlaggingRuleDto
            {
                FlaggingRuleId = entity.FlaggingRuleId,
                TestDefinitionId = entity.TestDefinitionId,
                FlaggingDefinitionId = entity.FlaggingDefinitionId,
                LowerLimit = entity.LowerLimit,
                UpperLimit = entity.UpperLimit,
                Tolerance = entity.Tolerance,
                TestDefinitionName = entity.TestDefinition?.TestName,
                FlagCode = entity.FlaggingDefinition?.FlagCode,
                FlagDescription = entity.FlaggingDefinition?.FlagDescription
            };
        }
    }
}
