using Grpc.Core;
using Mapster;
using MediatR;
using MonitoringService.API.gRPC.Protos.TestDefinitionProto;
using MonitoringService.Application.Features.TestDefinitions.Queries.GetAllTestDefinitions;
namespace MonitoringService.API.gRPC.Services
{
    public class TestDefinitionGrpcService(ISender sender) : TestDefinition.TestDefinitionBase
    {
        private readonly ISender _sender = sender;

        public override async Task<TestDefinitionListResponse> GetAllTestDefinitions(Empty request, ServerCallContext context)
        {
            var query = new GetAllTestDefinitionsQuery();
            var testDefinitions = await _sender.Send(query);

            var response = new TestDefinitionListResponse();
            response.TestDefinitions.AddRange(testDefinitions.Select(t => t.Adapt<TestDefinitionEntity>()));

            return response;
        }
    }
}
