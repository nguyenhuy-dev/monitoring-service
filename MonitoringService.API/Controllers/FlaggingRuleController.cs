using MediatR;
using Microsoft.AspNetCore.Mvc;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Features.FlaggingRules.Commands.CreateFlaggingRule;
using MonitoringService.Application.Features.FlaggingRules.Commands.DeleteFlaggingRule;
using MonitoringService.Application.Features.FlaggingRules.Commands.UpdateFlaggingRule;
using MonitoringService.Application.Features.FlaggingRules.Queries.GetAllFlaggingRule;
using MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRuleById;
using MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRulesByFlaggingDefinition;
using MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRulesByTestDefinition;

namespace MonitoringService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlaggingRuleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FlaggingRuleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all flagging rules
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FlaggingRuleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<FlaggingRuleDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllFlaggingRulesQuery(), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Get flagging rule by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(FlaggingRuleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FlaggingRuleDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetFlaggingRuleByIdQuery(id), cancellationToken);

            if (result == null)
            {
                return NotFound(new { message = $"FlaggingRule with Id {id} not found." });
            }

            return Ok(result);
        }

        /// <summary>
        /// Get flagging rules by test definition ID
        /// </summary>
        [HttpGet("by-test-definition/{testDefinitionId}")]
        [ProducesResponseType(typeof(IEnumerable<FlaggingRuleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<FlaggingRuleDto>>> GetByTestDefinition(int testDefinitionId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetFlaggingRulesByTestDefinitionQuery(testDefinitionId), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Get flagging rules by flagging definition ID
        /// </summary>
        [HttpGet("by-flagging-definition/{flaggingDefinitionId}")]
        [ProducesResponseType(typeof(IEnumerable<FlaggingRuleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<FlaggingRuleDto>>> GetByFlaggingDefinition(int flaggingDefinitionId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetFlaggingRulesByFlaggingDefinitionQuery(flaggingDefinitionId), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Create a new flagging rule
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(FlaggingRuleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FlaggingRuleDto>> Create([FromBody] CreateFlaggingRuleCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _mediator.Send(command, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = result.FlaggingRuleId }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing flagging rule
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(FlaggingRuleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FlaggingRuleDto>> Update(int id, [FromBody] UpdateFlaggingRuleCommand command, CancellationToken cancellationToken)
        {
            if (id != command.FlaggingRuleId)
            {
                return BadRequest(new { message = "ID mismatch between route and body." });
            }

            try
            {
                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Delete a flagging rule
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteFlaggingRuleCommand(id), cancellationToken);

            if (!result)
            {
                return NotFound(new { message = $"FlaggingRule with Id {id} not found." });
            }

            return NoContent();
        }
    }
}
