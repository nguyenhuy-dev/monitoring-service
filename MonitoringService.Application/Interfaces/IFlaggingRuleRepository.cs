using MonitoringService.Domain.Entities;
namespace MonitoringService.Application.Interfaces
{
    public interface IFlaggingRuleRepository
    {
        Task<FlaggingRule?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<IEnumerable<FlaggingRule>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<IEnumerable<FlaggingRule>> GetByTestDefinitionIdAsync(int testDefinitionId, CancellationToken cancellationToken = default);

        Task<IEnumerable<FlaggingRule>> GetByFlaggingDefinitionIdAsync(int flaggingDefinitionId, CancellationToken cancellationToken = default);

        Task AddAsync(FlaggingRule entity, CancellationToken cancellationToken = default);

        void Update(FlaggingRule entity);

        void Delete(FlaggingRule entity);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> RuleExistsForTestAndFlagAsync(int testDefinitionId, int flaggingDefinitionId, int? excludeId = null, CancellationToken cancellationToken = default);

        Task<IEnumerable<FlaggingRule>> GetFlaggingRulesIncludeAllByTestDefinitionIdAsync(int testDefinitionId, CancellationToken cancellationToken);
    }
}
