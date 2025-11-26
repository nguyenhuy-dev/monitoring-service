using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Commands.UpdateFlaggingDefinition
{
    public class UpdateFlaggingDefinitionCommandHandler : IRequestHandler<UpdateFlaggingDefinitionCommand, UpdateFlaggingDefinitionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateFlaggingDefinitionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UpdateFlaggingDefinitionDto> Handle(UpdateFlaggingDefinitionCommand request, CancellationToken cancellationToken)
        {
            // Retrieve the existing entity by ID
            var entity = await _unitOfWork.FlaggingDefinitions.GetByIdAsync(request.FlaggingDefinitionId, cancellationToken);

            if (entity == null)
            {
                throw new KeyNotFoundException($"FlaggingDefinition with Id {request.FlaggingDefinitionId} not found.");
            }

            // Check for FlagCode uniqueness (excluding current entity)
            var exists = await _unitOfWork.FlaggingDefinitions.FlagCodeExistsAsync(
                request.FlagCode,
                request.FlaggingDefinitionId, // Pass the current ID to exclude it from the check
                cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException($"FlagCode '{request.FlagCode}' already exists.");
            }

            // Update the entity's properties
            entity.FlagCode = request.FlagCode;
            entity.FlagDescription = request.FlagDescription;

            // Persist changes
            _unitOfWork.FlaggingDefinitions.Update(entity);
            await _unitOfWork.CommitAsync(cancellationToken);

            // Map the updated entity back to the DTO for response
            return new UpdateFlaggingDefinitionDto
            {
                FlaggingDefinitionId = entity.FlaggingDefinitionId,
                FlagCode = entity.FlagCode,
                FlagDescription = entity.FlagDescription
            };
        }
    }
}