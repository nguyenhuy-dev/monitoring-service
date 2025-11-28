using Grpc.Core;
using Mapster;
using MediatR;
using MonitoringService.API.gRPC.Protos.FlaggingRuleProto;
using MonitoringService.Application.Features.TestDefinitions.Queries.GetFlaggingRulesByTestDefinitionId;
namespace MonitoringService.API.gRPC.Services
{
    public class FlaggingRuleGrpcService(ISender sender) : FlaggingRule.FlaggingRuleBase
    {
        private readonly ISender _sender = sender;

        public override async Task<FlaggingRulesResponse> GetFlaggingRulesByTestDefinitionId(FlaggingRuleRequest request, ServerCallContext context)
        {
            var query = new GetFlaggingRulesByTestDefinitionIdQuery(request.TestDefinitionId);

            var flaggingRules = await _sender.Send(query);

            var flaggingRulesResponse = new FlaggingRulesResponse();

            flaggingRulesResponse.FlaggingRuleResponses.AddRange(flaggingRules.Select(MapToFlagResponse));

            return flaggingRulesResponse;
        }

        private static FlaggingRuleResponse MapToFlagResponse(Domain.Entities.FlaggingRule f)
        {
            var flagResponse = f.Adapt<FlaggingRuleResponse>();
            flagResponse.TestDefinitionResponse = f.TestDefinition.Adapt<TestDefinitionResponse>();
            flagResponse.FlaggingDefinitionResponse = f.FlaggingDefinition.Adapt<FlaggingDefinitionResponse>();

            return flagResponse;
        }
    }
}
