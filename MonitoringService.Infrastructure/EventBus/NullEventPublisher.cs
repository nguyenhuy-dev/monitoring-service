using Microsoft.Extensions.Logging;
using MonitoringService.Application.Interfaces.EventBus;
using MonitoringService.Application.Interfaces.Events;
namespace MonitoringService.Infrastructure.EventBus
{
    public class NullEventPublisher : IEventPublisher
    {
        public NullEventPublisher(ILogger<NullEventPublisher> logger)
        {
            logger.LogInformation("NullEventPublisher is used.");
        }

        public Task<bool> PublishAsync<TEvent>(TEvent @event) where TEvent : IntegrationEvent
        {
            return Task.FromResult(true);
        }
    }
}
