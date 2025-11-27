using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRulesByFlaggingDefinition
{
    public class GetFlaggingRulesByFlaggingDefinitionQueryHandler : IRequestHandler<GetFlaggingRulesByFlaggingDefinitionQuery, IEnumerable<FlaggingRuleDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetFlaggingRulesByFlaggingDefinitionQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<FlaggingRuleDto>> Handle(GetFlaggingRulesByFlaggingDefinitionQuery request, CancellationToken cancellationToken)
        {
            var entities = await _unitOfWork.FlaggingRules.GetByFlaggingDefinitionIdAsync(request.FlaggingDefinitionId, cancellationToken);

            return entities.Select(e => new FlaggingRuleDto
            {
                FlaggingRuleId = e.FlaggingRuleId,
                TestDefinitionId = e.TestDefinitionId,
                FlaggingDefinitionId = e.FlaggingDefinitionId,
                LowerLimit = e.LowerLimit,
                UpperLimit = e.UpperLimit,
                Tolerance = e.Tolerance,
                TestDefinitionName = e.TestDefinition?.TestName,
                FlagCode = e.FlaggingDefinition?.FlagCode,
                FlagDescription = e.FlaggingDefinition?.FlagDescription
            }).ToList();
        }
    }
}
