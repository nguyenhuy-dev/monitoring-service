using MediatR;
namespace MonitoringService.Application.Interfaces.Message
{
    public interface IQuery<out TResponse> : IRequest<TResponse>
    {
    }
}
