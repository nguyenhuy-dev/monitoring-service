using MediatR;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingRules.Commands.DeleteFlaggingRule
{
    public class DeleteFlaggingRuleCommandHandler : IRequestHandler<DeleteFlaggingRuleCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteFlaggingRuleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteFlaggingRuleCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.FlaggingRules.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
            {
                return false;
            }

            _unitOfWork.FlaggingRules.Delete(entity);
            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }
    }
}
