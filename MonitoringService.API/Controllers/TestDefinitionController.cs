using MediatR;
using Microsoft.AspNetCore.Mvc;
using MonitoringService.API.Common;
using MonitoringService.Application.Features.TestDefinitions.Queries.GetAllTestDefinitions;
using MonitoringService.Domain.Entities;

namespace MonitoringService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestDefinitionController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TestDefinition>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<TestDefinition>>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetAllTestDefinitionsQuery(), cancellationToken);

            return Ok(ApiResponse<IEnumerable<TestDefinition>>.Success(
                result,
                "Retrieved all test definitions successfully"
            ));
        }
    }
}
