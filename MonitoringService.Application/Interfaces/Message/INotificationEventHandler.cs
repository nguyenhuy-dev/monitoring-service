using MediatR;
namespace MonitoringService.Application.Interfaces.Message
{
    public interface INotificationEventHandler<in TNotification> : INotificationHandler<TNotification> where TNotification : INotificationEvent
    {
    }
}
