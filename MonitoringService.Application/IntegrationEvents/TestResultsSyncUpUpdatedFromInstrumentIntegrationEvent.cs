using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces.Events;
namespace MonitoringService.Application.IntegrationEvents
{
    public class TestResultsSyncUpUpdatedFromInstrumentIntegrationEvent : IntegrationEvent
    {
        public Guid TestOrderId { get; set; }

        public List<TestResultDto> TestResults { get; set; } = [];

        public Guid UpdatedBy { get; set; }
    }
}
