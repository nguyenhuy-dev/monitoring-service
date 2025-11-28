using MonitoringService.Application.Interfaces;
using MonitoringService.Application.Interfaces.Message;
using MonitoringService.Domain.Entities;
namespace MonitoringService.Application.Features.TestDefinitions.Queries.GetFlaggingRulesByTestDefinitionId
{
    public class GetFlaggingRulesByTestDefinitionIdQueryHandler(IFlaggingRuleRepository flaggingRuleRepository)
        : IQueryHandler<GetFlaggingRulesByTestDefinitionIdQuery, List<FlaggingRule>>
    {
        private readonly IFlaggingRuleRepository _flaggingRuleRepository = flaggingRuleRepository;

        public async Task<List<FlaggingRule>> Handle(GetFlaggingRulesByTestDefinitionIdQuery request, CancellationToken cancellationToken)
        {
            return [..await _flaggingRuleRepository.GetFlaggingRulesIncludeAllByTestDefinitionIdAsync(request.TestDefinitionId, cancellationToken)];
        }
    }
}
