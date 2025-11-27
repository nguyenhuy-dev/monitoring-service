using MonitoringService.Application.Interfaces;
using MonitoringService.Application.Interfaces.Message;
using MonitoringService.Domain.Entities;
namespace MonitoringService.Application.Features.TestDefinitions.Queries.GetAllTestDefinitions
{
    public class GetAllTestDefinitionsQueryHandler(ITestDefinitionRepository testDefinitionRepository)
        : IQueryHandler<GetAllTestDefinitionsQuery, List<TestDefinition>>
    {
        private readonly ITestDefinitionRepository _testDefinitionRepository = testDefinitionRepository;

        public async Task<List<TestDefinition>> Handle(GetAllTestDefinitionsQuery request, CancellationToken cancellationToken)
        {
            return (await _testDefinitionRepository.GetAllTestDefinitionsAsync(cancellationToken)).ToList();
        }
    }
}
