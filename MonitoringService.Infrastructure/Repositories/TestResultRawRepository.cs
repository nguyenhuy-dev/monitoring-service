using Microsoft.EntityFrameworkCore;
using MonitoringService.Application.Interfaces;
using MonitoringService.Domain.Entities;
using MonitoringService.Infrastructure.Data;
namespace MonitoringService.Infrastructure.Repositories
{
    public class TestResultRawRepository(MonitoringServiceDbContext dbContext) : ITestResultRawRepository
    {
        private readonly MonitoringServiceDbContext _dbContext = dbContext;

        public async Task<TestResultRaw> CreateTestResultRawAsync(TestResultRaw testResultRaw, CancellationToken cancellationToken)
        {
            await _dbContext.TestResultRaws.AddAsync(testResultRaw, cancellationToken);

            return testResultRaw;
        }

        public async Task<IEnumerable<TestResultRaw>> GetTestResultsByTestOrderIdAsync(Guid testOrderId, CancellationToken cancellationToken)
        {
            return await _dbContext.TestResultRaws.Where(t => t.TestOrderId == testOrderId).ToListAsync(cancellationToken);
        }
    }
}
