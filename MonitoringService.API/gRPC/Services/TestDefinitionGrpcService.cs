using Grpc.Core;
using Mapster;
using MediatR;
using MonitoringService.API.gRPC.Protos.TestDefinitionProto;
using MonitoringService.Application.Features.TestDefinitions.Queries.GetAllTestDefinitions;
namespace MonitoringService.API.gRPC.Services
{
    public class TestDefinitionGrpcService(ISender sender, ILogger<TestDefinitionGrpcService> logger)
        : TestDefinition.TestDefinitionBase
    {

        private readonly ILogger<TestDefinitionGrpcService> _logger = logger;
        private readonly ISender _sender = sender;

        public override async Task<TestDefinitionListResponse> GetAllDefinitions(Empty request, ServerCallContext context)
        {
            _logger.LogInformation("Loading gRPC GetAllDefinitions...");

            var query = new GetAllTestDefinitionsQuery();
            var testDefinitions = await _sender.Send(query);

            var response = new TestDefinitionListResponse();
            response.TestDefinitions.AddRange(testDefinitions.Select(t => t.Adapt<TestDefinitionEntity>()));

            _logger.LogInformation("Call gRPC GetAllDefinitions successfully.");

            return response;
        }
    }
}
