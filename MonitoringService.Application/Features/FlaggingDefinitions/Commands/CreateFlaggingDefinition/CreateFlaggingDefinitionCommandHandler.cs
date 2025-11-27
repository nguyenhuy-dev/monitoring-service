using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;
using MonitoringService.Domain.Entities;
namespace MonitoringService.Application.Features.FlaggingDefinitions.Commands.CreateFlaggingDefinition
{
    public class CreateFlaggingDefinitionCommandHandler : IRequestHandler<CreateFlaggingDefinitionCommand, FlaggingDefinitionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateFlaggingDefinitionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FlaggingDefinitionDto> Handle(CreateFlaggingDefinitionCommand request, CancellationToken cancellationToken)
        {
            var exists = await _unitOfWork.FlaggingDefinitions.FlagCodeExistsAsync(request.FlagCode, null, cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException($"FlagCode '{request.FlagCode}' already exists.");
            }

            // Create the Domain Entity
            var entity = new FlaggingDefinition
            {
                FlagCode = request.FlagCode,
                FlagDescription = request.FlagDescription
            };

            // Add to repository and commit
            await _unitOfWork.FlaggingDefinitions.AddAsync(entity, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            // Map the created entity back to the DTO for response
            return new FlaggingDefinitionDto
            {
                FlaggingDefinitionId = entity.FlaggingDefinitionId,
                FlagCode = entity.FlagCode,
                FlagDescription = entity.FlagDescription
            };
        }
    }
}
