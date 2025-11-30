using MonitoringService.Application.Dtos;
using MonitoringService.Application.Interfaces.Events;
namespace MonitoringService.Application.IntegrationEvents
{
    public class TestResultsCreatedIntegrationEvent : IntegrationEvent
    {
        public Guid TestOrderId { get; set; }

        public List<TestResultDto> TestResults { get; set; } = [];

        public Guid CreatedBy { get; set; }
    }
}
