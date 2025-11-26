using Microsoft.EntityFrameworkCore;
using MonitoringService.Application.Interfaces;
using MonitoringService.Domain.Entities;
using MonitoringService.Infrastructure.Data;
namespace MonitoringService.Infrastructure.Repositories
{
    public class TestDefinitionRepository(MonitoringServiceDbContext dbContext) : ITestDefinitionRepository
    {
        private readonly MonitoringServiceDbContext _dbContext = dbContext;

        public async Task<IEnumerable<TestDefinition>> GetAllTestDefinitionsAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.TestDefinitions.ToArrayAsync(cancellationToken);
        }
    }
}
