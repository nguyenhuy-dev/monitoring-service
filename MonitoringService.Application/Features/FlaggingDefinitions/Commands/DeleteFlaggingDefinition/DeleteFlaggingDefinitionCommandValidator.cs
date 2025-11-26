using FluentValidation;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Commands.DeleteFlaggingDefinition
{
    public class DeleteFlaggingDefinitionCommandValidator : AbstractValidator<DeleteFlaggingDefinitionCommand>
    {
        public DeleteFlaggingDefinitionCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
        }
    }
}
