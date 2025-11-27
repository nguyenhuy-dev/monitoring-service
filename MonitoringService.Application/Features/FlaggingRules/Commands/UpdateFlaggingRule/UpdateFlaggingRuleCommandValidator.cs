using FluentValidation;
namespace MonitoringService.Application.Features.FlaggingRules.Commands.UpdateFlaggingRule
{
    public class UpdateFlaggingRuleCommandValidator : AbstractValidator<UpdateFlaggingRuleCommand>
    {
        public UpdateFlaggingRuleCommandValidator()
        {
            RuleFor(x => x.FlaggingRuleId)
                .GreaterThan(0).WithMessage("FlaggingRuleId must be greater than 0.");

            RuleFor(x => x.TestDefinitionId)
                .GreaterThan(0).WithMessage("TestDefinitionId must be greater than 0.");

            RuleFor(x => x.FlaggingDefinitionId)
                .GreaterThan(0).WithMessage("FlaggingDefinitionId must be greater than 0.");

            RuleFor(x => x)
                .Must(x => x.LowerLimit >= 0)
                .WithMessage("LowerLimit must be greater than or equal to 0.");

            RuleFor(x => x)
                .Must(x => x.LowerLimit.HasValue || x.UpperLimit.HasValue)
                .WithMessage("At least one of LowerLimit or UpperLimit must be specified.");

            RuleFor(x => x)
                .Must(x => !x.LowerLimit.HasValue || !x.UpperLimit.HasValue || x.LowerLimit.Value <= x.UpperLimit.Value)
                .WithMessage("LowerLimit must be less than or equal to UpperLimit.");
        }
    }
}
