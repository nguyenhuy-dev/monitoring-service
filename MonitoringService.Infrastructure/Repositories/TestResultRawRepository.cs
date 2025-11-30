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
    }
}
