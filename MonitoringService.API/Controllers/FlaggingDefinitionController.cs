using MediatR;
using Microsoft.AspNetCore.Mvc;
using MonitoringService.API.Common;
using MonitoringService.API.Middleware;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Features.FlaggingDefinitions.Commands.CreateFlaggingDefinition;
using MonitoringService.Application.Features.FlaggingDefinitions.Commands.DeleteFlaggingDefinition;
using MonitoringService.Application.Features.FlaggingDefinitions.Commands.UpdateFlaggingDefinition;
using MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetAllFlaggingDefinitions;
using MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetFlaggingDefinitionByCode;
using MonitoringService.Application.Features.FlaggingDefinitions.Queries.GetFlaggingDefinitionById;
namespace MonitoringService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlaggingDefinitionController(ISender sender) : ControllerBase
    {
        /// <summary>
        ///     Get all flagging definitions
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlaggingDefinitionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<FlaggingDefinitionDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetAllFlaggingDefinitionsQuery(), cancellationToken);
            
            return Ok(ApiResponse<IEnumerable<FlaggingDefinitionDto>>.Success(
                result, 
                "Retrieved all flagging definitions successfully"
            ));
        }

        /// <summary>
        ///     Get flagging definition by ID
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<FlaggingDefinitionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<FlaggingDefinitionDto>>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetFlaggingDefinitionByIdQuery(id), cancellationToken);

            if (result == null)
            {
                return NotFound(new { message = $"FlaggingDefinition with Id {id} not found." });
            }

            return Ok(ApiResponse<FlaggingDefinitionDto>.Success(
                result, 
                "Retrieved flagging definition successfully"
            ));
        }

        /// <summary>
        ///     Get flagging definition by flag code
        /// </summary>
        [HttpGet("by-code/{flagCode}")]
        [ProducesResponseType(typeof(ApiResponse<FlaggingDefinitionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<FlaggingDefinitionDto>>> GetByCode(string flagCode, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetFlaggingDefinitionByCodeQuery(flagCode), cancellationToken);

            if (result == null)
            {
                return NotFound(new { message = $"FlaggingDefinition with FlagCode '{flagCode}' not found." });
            }

            return Ok(ApiResponse<FlaggingDefinitionDto>.Success(
                result, 
                "Retrieved flagging definition successfully"
            ));
        }

        /// <summary>
        ///     Create a new flagging definition
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<FlaggingDefinitionDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<FlaggingDefinitionDto>>> Create([FromBody] CreateFlaggingDefinitionCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var result = await sender.Send(command, cancellationToken);
                
                var response = ApiResponse<FlaggingDefinitionDto>.Success(
                    result, 
                    "Flagging definition created successfully", 
                    StatusCodes.Status201Created
                );

                return CreatedAtAction(nameof(GetById), new { id = result.FlaggingDefinitionId }, response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        ///     Update an existing flagging definition
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<FlaggingDefinitionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<FlaggingDefinitionDto>>> Update(int id, [FromBody] UpdateFlaggingDefinitionRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateFlaggingDefinitionCommand(
                id,
                request.FlagCode,
                request.FlagDescription
            );

            try
            {
                var result = await sender.Send(command, cancellationToken);
                
                return Ok(ApiResponse<FlaggingDefinitionDto>.Success(
                    result, 
                    "Flagging definition updated successfully"
                ));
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
        ///     Delete a flagging definition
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
            var result = await sender.Send(new DeleteFlaggingDefinitionCommand(id), cancellationToken);

            if (!result)
            {
                return NotFound(new { message = $"FlaggingDefinition with Id {id} not found." });
            }

            // Using object? as T since there is no specific DTO for delete
            return Ok(ApiResponse<object?>.Success(
                null, 
                "Flagging definition deleted successfully"
            ));
        }
    }
}