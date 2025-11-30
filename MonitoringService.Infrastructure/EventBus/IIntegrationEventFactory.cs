using MonitoringService.Application.Interfaces.Events;
namespace MonitoringService.Infrastructure.EventBus
{
    public interface IIntegrationEventFactory
    {
        IntegrationEvent? CreateEvent(string typeName, string value);
    }
}
