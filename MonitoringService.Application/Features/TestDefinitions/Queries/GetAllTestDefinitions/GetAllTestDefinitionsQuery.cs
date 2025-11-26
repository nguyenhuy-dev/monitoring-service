using MonitoringService.Application.Interfaces.Message;
using MonitoringService.Domain.Entities;
namespace MonitoringService.Application.Features.TestDefinitions.Queries.GetAllTestDefinitions
{
    public sealed record GetAllTestDefinitionsQuery : IQuery<List<TestDefinition>>;
}
