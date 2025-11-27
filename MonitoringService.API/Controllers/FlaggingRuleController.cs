using MediatR;
using Microsoft.AspNetCore.Mvc;
using MonitoringService.API.Common;
using MonitoringService.API.Middleware;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Exceptions;
using MonitoringService.Application.Features.FlaggingRules.Commands.CreateFlaggingRule;
using MonitoringService.Application.Features.FlaggingRules.Commands.DeleteFlaggingRule;
using MonitoringService.Application.Features.FlaggingRules.Commands.UpdateFlaggingRule;
using MonitoringService.Application.Features.FlaggingRules.Queries.GetAllFlaggingRules;
using MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRuleById;
using MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRulesByFlaggingDefinition;
using MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRulesByTestDefinition;
namespace MonitoringService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlaggingRuleController(ISender sender) : ControllerBase
    {
        /// <summary>
        ///     Get all flagging rules
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlaggingRuleDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<FlaggingRuleDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetAllFlaggingRulesQuery(), cancellationToken);

            return Ok(ApiResponse<IEnumerable<FlaggingRuleDto>>.Success(
                result,
                "Retrieved all flagging rules successfully"
            ));
        }

        /// <summary>
        ///     Get flagging rule by ID
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<FlaggingRuleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<FlaggingRuleDto>>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetFlaggingRuleByIdQuery(id), cancellationToken);

            if (result == null)
            {
                throw new NotFoundException($"FlaggingRule with Id {id} not found.");
            }

            return Ok(ApiResponse<FlaggingRuleDto>.Success(
                result,
                "Retrieved flagging rule successfully"
            ));
        }

        /// <summary>
        ///     Get flagging rules by test definition ID
        /// </summary>
        [HttpGet("by-test-definition/{testDefinitionId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlaggingRuleDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<FlaggingRuleDto>>>> GetByTestDefinition(int testDefinitionId, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetFlaggingRulesByTestDefinitionQuery(testDefinitionId), cancellationToken);

            return Ok(ApiResponse<IEnumerable<FlaggingRuleDto>>.Success(
                result,
                "Retrieved flagging rules by test definition successfully"
            ));
        }

        /// <summary>
        ///     Get flagging rules by flagging definition ID
        /// </summary>
        [HttpGet("by-flagging-definition/{flaggingDefinitionId:int}")]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<FlaggingRuleDto>>>> GetByFlaggingDefinition(int flaggingDefinitionId, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetFlaggingRulesByFlaggingDefinitionQuery(flaggingDefinitionId), cancellationToken);

            return Ok(ApiResponse<IEnumerable<FlaggingRuleDto>>.Success(
                result,
                "Retrieved flagging rules by flagging definition successfully"
            ));
        }

        /// <summary>
        ///     Create a new flagging rule
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<FlaggingRuleDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<FlaggingRuleDto>>> Create([FromBody] CreateFlaggingRuleCommand command, CancellationToken cancellationToken)
        {
            // Middleware handles KeyNotFoundException (404) and InvalidOperationException (400)
            var result = await sender.Send(command, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.FlaggingRuleId },
                ApiResponse<FlaggingRuleDto>.Success(result, "Flagging rule created successfully", StatusCodes.Status201Created)
            );
        }

        /// <summary>
        ///     Update an existing flagging rule
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<FlaggingRuleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<FlaggingRuleDto>>> Update(int id, [FromBody] UpdateFlaggingRuleRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateFlaggingRuleCommand(
                id,
                request.TestDefinitionId,
                request.FlaggingDefinitionId,
                request.LowerLimit,
                request.UpperLimit,
                request.Tolerance
            );

            if (id != command.FlaggingRuleId)
            {
                throw new BadRequestException("ID mismatch between route and body.");
            }

            // Middleware handles KeyNotFoundException (404) and InvalidOperationException (400)
            var result = await sender.Send(command, cancellationToken);

            return Ok(ApiResponse<FlaggingRuleDto>.Success(
                result,
                "Flagging rule updated successfully"
            ));
        }

        /// <summary>
        ///     Delete a flagging rule
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new DeleteFlaggingRuleCommand(id), cancellationToken);

            if (!result)
            {
                throw new NotFoundException($"FlaggingRule with Id {id} not found.");
            }

            return Ok(ApiResponse<object>.Success(null, "Flagging rule deleted successfully"));
        }
    }
}
