using MediatR;
using MonitoringService.Application.Interfaces;

namespace MonitoringService.Application.Features.FlaggingDefinitions.Commands.DeleteFlaggingDefinition
{
    public class DeleteFlaggingDefinitionCommandHandler : IRequestHandler<DeleteFlaggingDefinitionCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteFlaggingDefinitionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteFlaggingDefinitionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.FlaggingDefinitions.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
            {
                return false;
            }

            _unitOfWork.FlaggingDefinitions.Delete(entity);
            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }
    }
}
