using MediatR;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingRules.Commands.UpdateFlaggingRule
{
    public class UpdateFlaggingRuleCommandHandler : IRequestHandler<UpdateFlaggingRuleCommand, FlaggingRuleDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateFlaggingRuleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FlaggingRuleDto> Handle(UpdateFlaggingRuleCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.FlaggingRules.GetByIdAsync(request.FlaggingRuleId, cancellationToken);

            if (entity == null)
            {
                throw new KeyNotFoundException($"FlaggingRule with Id {request.FlaggingRuleId} not found.");
            }

            // Validate that FlaggingDefinition exists
            var flaggingDefinitionExists = await _unitOfWork.FlaggingDefinitions.ExistsAsync(request.FlaggingDefinitionId, cancellationToken);
            if (!flaggingDefinitionExists)
            {
                throw new KeyNotFoundException($"FlaggingDefinition with Id {request.FlaggingDefinitionId} not found.");
            }

            // Check if rule already exists for this combination (excluding current entity)
            var ruleExists = await _unitOfWork.FlaggingRules.RuleExistsForTestAndFlagAsync(
                request.TestDefinitionId,
                request.FlaggingDefinitionId,
                request.FlaggingRuleId,
                cancellationToken);

            if (ruleExists)
            {
                throw new InvalidOperationException($"A flagging rule already exists for TestDefinitionId {request.TestDefinitionId} and FlaggingDefinitionId {request.FlaggingDefinitionId}.");
            }

            entity.TestDefinitionId = request.TestDefinitionId;
            entity.FlaggingDefinitionId = request.FlaggingDefinitionId;
            entity.LowerLimit = request.LowerLimit;
            entity.UpperLimit = request.UpperLimit;
            entity.Tolerance = request.Tolerance;

            _unitOfWork.FlaggingRules.Update(entity);
            await _unitOfWork.CommitAsync(cancellationToken);

            // Reload to get navigation properties
            var updatedEntity = await _unitOfWork.FlaggingRules.GetByIdAsync(entity.FlaggingRuleId, cancellationToken);

            return new FlaggingRuleDto
            {
                FlaggingRuleId = updatedEntity!.FlaggingRuleId,
                TestDefinitionId = updatedEntity.TestDefinitionId,
                FlaggingDefinitionId = updatedEntity.FlaggingDefinitionId,
                LowerLimit = updatedEntity.LowerLimit,
                UpperLimit = updatedEntity.UpperLimit,
                Tolerance = updatedEntity.Tolerance,
                TestDefinitionName = updatedEntity.TestDefinition?.TestName,
                FlagCode = updatedEntity.FlaggingDefinition?.FlagCode,
                FlagDescription = updatedEntity.FlaggingDefinition?.FlagDescription
            };
        }
    }
}
