using Microsoft.EntityFrameworkCore;
using MonitoringService.Application.Interfaces;
using MonitoringService.Domain.Entities;
using MonitoringService.Infrastructure.Data;

namespace MonitoringService.Infrastructure.Repositories;

public class FlaggingRuleRepository(MonitoringServiceDbContext dbContext) : IFlaggingRuleRepository
{
    private readonly MonitoringServiceDbContext _dbContext = dbContext;

    public async Task<IEnumerable<FlaggingRule>> GetFlaggingRulesIncludeAllByTestDefinitionIdAsync(int testDefinitionId, CancellationToken cancellationToken) 
        => await _dbContext.FlaggingRules
                    .Include(f => f.TestDefinition)
                    .Include(f => f.FlaggingDefinition)
                    .Where(f => f.TestDefinitionId == testDefinitionId)
                    .ToArrayAsync(cancellationToken);
}
