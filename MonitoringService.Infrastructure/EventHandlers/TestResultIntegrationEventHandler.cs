using Microsoft.Extensions.Logging;
using MonitoringService.Application.IntegrationEvents;
using MonitoringService.Application.Interfaces;
using MonitoringService.Application.Interfaces.Message;
using MonitoringService.Domain.Entities;
using System.Text.Json;
namespace MonitoringService.Infrastructure.EventHandlers
{
    public class TestResultIntegrationEventHandler(
        ITestResultRawRepository testResultRawRepository,
        ILogger<TestResultIntegrationEventHandler> logger,
        IUnitOfWork unitOfWork)
        : INotificationEventHandler<TestResultsCreatedIntegrationEvent>
    {

        private readonly ILogger<TestResultIntegrationEventHandler> _logger = logger;
        private readonly ITestResultRawRepository _testResultRawRepository = testResultRawRepository;

        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(TestResultsCreatedIntegrationEvent notification, CancellationToken cancellationToken)
        {
            var testOrderId = notification.TestOrderId;

            _logger.LogInformation("Handling test results created event 'TestOrderId': {TestOrderId}", testOrderId);

            var testResults = notification.TestResults;
            foreach (var testResult in testResults)
            {
                var testResultRaw = new TestResultRaw
                {
                    TestResultRawId = Guid.NewGuid(),
                    TestResultId = testResult.TestResultId,
                    TestOrderId = testOrderId,
                    Message = JsonSerializer.Serialize(testResult, testResult.GetType()),
                    CreatedBy = notification.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };
                await _testResultRawRepository.CreateTestResultRawAsync(testResultRaw, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Handled test results created event 'TestOrderId': {TestOrderId}", testOrderId);
        }
    }
}
