using MonitoringService.Application.Interfaces.Message;
namespace MonitoringService.Application.Interfaces.Events
{
    public class IntegrationEvent : INotificationEvent
    {
        public IntegrationEvent()
        {
            EventId = Guid.NewGuid();
            EventCreationDate = DateTime.UtcNow;
        }

        public Guid EventId { get; private set; }

        public DateTime EventCreationDate { get; private set; }
    }
}
