using FluentValidation;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Commands.CreateFlaggingDefinition
{
    public class CreateFlaggingDefinitionCommandValidator : AbstractValidator<CreateFlaggingDefinitionCommand>
    {
        public CreateFlaggingDefinitionCommandValidator()
        {
            RuleFor(x => x.FlagCode)
                .NotEmpty().WithMessage("FlagCode is required.")
                .MaximumLength(50).WithMessage("FlagCode must not exceed 50 characters.")
                .Matches(@"^[A-Z0-9_]+$").WithMessage("FlagCode must contain only uppercase letters, numbers, and underscores.");

            RuleFor(x => x.FlagDescription)
                .NotEmpty().WithMessage("FlagDescription is required.")
                .MaximumLength(500).WithMessage("FlagDescription must not exceed 500 characters.");
        }
    }
}
