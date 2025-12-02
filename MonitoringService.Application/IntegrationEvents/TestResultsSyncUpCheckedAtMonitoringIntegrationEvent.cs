using MonitoringService.Application.Interfaces.Events;
namespace MonitoringService.Application.IntegrationEvents
{
    public class TestResultsSyncUpCheckedAtMonitoringIntegrationEvent : IntegrationEvent
    {
        public List<Guid> TestOrderIds { get; set; } = [];

        public Guid UpdatedBy { get; set; }
    }
}
