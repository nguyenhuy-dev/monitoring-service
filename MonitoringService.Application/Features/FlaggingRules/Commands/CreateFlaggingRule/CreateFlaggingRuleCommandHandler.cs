using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;
using MonitoringService.Domain.Entities;

namespace MonitoringService.Application.Features.FlaggingRules.Commands.CreateFlaggingRule
{
    public class CreateFlaggingRuleCommandHandler : IRequestHandler<CreateFlaggingRuleCommand, FlaggingRuleDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateFlaggingRuleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FlaggingRuleDto> Handle(CreateFlaggingRuleCommand request, CancellationToken cancellationToken)
        {
            // Validate that FlaggingDefinition exists
            var flaggingDefinitionExists = await _unitOfWork.FlaggingDefinitions.ExistsAsync(request.FlaggingDefinitionId, cancellationToken);
            if (!flaggingDefinitionExists)
            {
                throw new KeyNotFoundException($"FlaggingDefinition with Id {request.FlaggingDefinitionId} not found.");
            }

            // Check if rule already exists for this combination
            var ruleExists = await _unitOfWork.FlaggingRules.RuleExistsForTestAndFlagAsync(
                request.TestDefinitionId,
                request.FlaggingDefinitionId,
                null,
                cancellationToken);

            if (ruleExists)
            {
                throw new InvalidOperationException($"A flagging rule already exists for TestDefinitionId {request.TestDefinitionId} and FlaggingDefinitionId {request.FlaggingDefinitionId}.");
            }

            var entity = new FlaggingRule
            {
                TestDefinitionId = request.TestDefinitionId,
                FlaggingDefinitionId = request.FlaggingDefinitionId,
                LowerLimit = request.LowerLimit,
                UpperLimit = request.UpperLimit,
                Tolerance = request.Tolerance
            };

            await _unitOfWork.FlaggingRules.AddAsync(entity, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            // Reload to get navigation properties
            var createdEntity = await _unitOfWork.FlaggingRules.GetByIdAsync(entity.FlaggingRuleId, cancellationToken);

            return new FlaggingRuleDto
            {
                FlaggingRuleId = createdEntity!.FlaggingRuleId,
                TestDefinitionId = createdEntity.TestDefinitionId,
                FlaggingDefinitionId = createdEntity.FlaggingDefinitionId,
                LowerLimit = createdEntity.LowerLimit,
                UpperLimit = createdEntity.UpperLimit,
                Tolerance = createdEntity.Tolerance,
                TestDefinitionName = createdEntity.TestDefinition?.TestName,
                FlagCode = createdEntity.FlaggingDefinition?.FlagCode,
                FlagDescription = createdEntity.FlaggingDefinition?.FlagDescription
            };
        }
    }
}
