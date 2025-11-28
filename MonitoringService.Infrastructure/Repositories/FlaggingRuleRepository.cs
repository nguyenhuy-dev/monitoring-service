using Microsoft.EntityFrameworkCore;
using MonitoringService.Application.Interfaces;
using MonitoringService.Domain.Entities;
using MonitoringService.Infrastructure.Data;
namespace MonitoringService.Infrastructure.Repositories
{
    public class FlaggingRuleRepository(MonitoringServiceDbContext context) : IFlaggingRuleRepository
    {
        private readonly MonitoringServiceDbContext _context = context;

        public async Task<IEnumerable<FlaggingRule>> GetFlaggingRulesIncludeAllByTestDefinitionIdAsync(int testDefinitionId, CancellationToken cancellationToken)
        {
            return await _context.FlaggingRules
                .Include(f => f.TestDefinition)
                .Include(f => f.FlaggingDefinition)
                .Where(f => f.TestDefinitionId == testDefinitionId)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<FlaggingRule?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingRules
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlaggingRuleId == id, cancellationToken);
        }


        public async Task<IEnumerable<FlaggingRule>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingRules
                .Include(f => f.TestDefinition)
                .Include(f => f.FlaggingDefinition)
                .AsNoTracking()
                .OrderBy(f => f.TestDefinitionId)
                .ThenBy(f => f.FlaggingDefinitionId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<FlaggingRule>> GetByTestDefinitionIdAsync(int testDefinitionId, CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingRules
                .Include(f => f.TestDefinition)
                .Include(f => f.FlaggingDefinition)
                .AsNoTracking()
                .Where(f => f.TestDefinitionId == testDefinitionId)
                .OrderBy(f => f.FlaggingDefinitionId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<FlaggingRule>> GetByFlaggingDefinitionIdAsync(int flaggingDefinitionId, CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingRules
                .Include(f => f.TestDefinition)
                .Include(f => f.FlaggingDefinition)
                .AsNoTracking()
                .Where(f => f.FlaggingDefinitionId == flaggingDefinitionId)
                .OrderBy(f => f.TestDefinitionId)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(FlaggingRule entity, CancellationToken cancellationToken = default)
        {
            await _context.FlaggingRules.AddAsync(entity, cancellationToken);
        }

        public void Update(FlaggingRule entity)
        {
            _context.FlaggingRules.Update(entity);
        }

        public void Delete(FlaggingRule entity)
        {
            _context.FlaggingRules.Remove(entity);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingRules
                .AnyAsync(f => f.FlaggingRuleId == id, cancellationToken);
        }

        public async Task<bool> RuleExistsForTestAndFlagAsync(int testDefinitionId, int flaggingDefinitionId, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.FlaggingRules
                .Where(f => f.TestDefinitionId == testDefinitionId && f.FlaggingDefinitionId == flaggingDefinitionId);

            if (excludeId.HasValue)
            {
                query = query.Where(f => f.FlaggingRuleId != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }
    }
}
