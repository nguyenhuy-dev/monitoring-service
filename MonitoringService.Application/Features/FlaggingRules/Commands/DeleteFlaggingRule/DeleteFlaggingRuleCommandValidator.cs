using FluentValidation;

namespace MonitoringService.Application.Features.FlaggingRules.Commands.DeleteFlaggingRule
{
    public class DeleteFlaggingRuleCommandValidator : AbstractValidator<DeleteFlaggingRuleCommand>
    {
        public DeleteFlaggingRuleCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
        }
    }
}
