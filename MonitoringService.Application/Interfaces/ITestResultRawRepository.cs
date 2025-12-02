using MonitoringService.Domain.Entities;
namespace MonitoringService.Application.Interfaces
{
    public interface ITestResultRawRepository
    {
        Task<TestResultRaw> CreateTestResultRawAsync(TestResultRaw testResultRaw, CancellationToken cancellationToken);

        Task<IEnumerable<TestResultRaw>> GetTestResultsByTestOrderIdAsync(Guid testOrderId, CancellationToken cancellationToken);
    }
}
