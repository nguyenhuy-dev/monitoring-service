using MediatR;
using Microsoft.AspNetCore.Mvc;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Features.FlaggingDefinitions.Commands.CreateFlaggingDefinition;
using MonitoringService.Application.Features.FlaggingDefinitions.Commands.UpdateFlaggingDefinition;
using MonitoringService.Application.Features.FlaggingDefinitions.Commands.DeleteFlaggingDefinition;
using MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetAllFlaggingDefinitions;
using MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetFlaggingDefinitionById;
using MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetFlaggingDefinitionByCode;

namespace MonitoringService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlaggingDefinitionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FlaggingDefinitionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all flagging definitions
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FlaggingDefinitionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<FlaggingDefinitionDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllFlaggingDefinitionsQuery(), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Get flagging definition by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(FlaggingDefinitionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FlaggingDefinitionDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetFlaggingDefinitionByIdQuery(id), cancellationToken);

            if (result == null)
            {
                return NotFound(new { message = $"FlaggingDefinition with Id {id} not found." });
            }

            return Ok(result);
        }

        /// <summary>
        /// Get flagging definition by flag code
        /// </summary>
        [HttpGet("by-code/{flagCode}")]
        [ProducesResponseType(typeof(FlaggingDefinitionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FlaggingDefinitionDto>> GetByCode(string flagCode, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetFlaggingDefinitionByCodeQuery(flagCode), cancellationToken);

            if (result == null)
            {
                return NotFound(new { message = $"FlaggingDefinition with FlagCode '{flagCode}' not found." });
            }

            return Ok(result);
        }

        /// <summary>
        /// Create a new flagging definition
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(FlaggingDefinitionDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<FlaggingDefinitionDto>> Create([FromBody] CreateFlaggingDefinitionCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _mediator.Send(command, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = result.FlaggingDefinitionId }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing flagging definition
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(FlaggingDefinitionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FlaggingDefinitionDto>> Update(int id, [FromBody] UpdateFlaggingDefinitionRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateFlaggingDefinitionCommand(
                FlaggingDefinitionId: id,
                FlagCode: request.FlagCode,
                FlagDescription: request.FlagDescription
            );
            if (id != command.FlaggingDefinitionId)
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
        /// Delete a flagging definition
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteFlaggingDefinitionCommand(id), cancellationToken);

            if (!result)
            {
                return NotFound(new { message = $"FlaggingDefinition with Id {id} not found." });
            }

            return NoContent();
        }
    }
}