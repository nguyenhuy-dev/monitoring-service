using MonitoringService.Domain.Entities;
namespace MonitoringService.Application.Interfaces
{
    public interface ITestDefinitionRepository
    {
        Task<IEnumerable<TestDefinition>> GetAllTestDefinitionsAsync(CancellationToken cancellationToken);
    }
}
