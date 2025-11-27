using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetAllFlaggingRule
{
    public class GetAllFlaggingRulesQueryHandler : IRequestHandler<GetAllFlaggingRulesQuery, IEnumerable<FlaggingRuleDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllFlaggingRulesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<FlaggingRuleDto>> Handle(GetAllFlaggingRulesQuery request, CancellationToken cancellationToken)
        {
            var entities = await _unitOfWork.FlaggingRules.GetAllAsync(cancellationToken);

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
