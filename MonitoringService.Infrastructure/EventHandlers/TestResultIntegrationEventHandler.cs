using Microsoft.Extensions.Logging;
using MonitoringService.Application.Dtos;
using MonitoringService.Application.IntegrationEvents;
using MonitoringService.Application.Interfaces;
using MonitoringService.Application.Interfaces.EventBus;
using MonitoringService.Application.Interfaces.Message;
using MonitoringService.Domain.Entities;
using System.Text.Json;
namespace MonitoringService.Infrastructure.EventHandlers
{
    public class TestResultsCreatedIntegrationEventHandler(
        ITestResultRawRepository testResultRawRepository,
        ILogger<TestResultsCreatedIntegrationEventHandler> logger,
        IUnitOfWork unitOfWork)
        : INotificationEventHandler<TestResultsCreatedIntegrationEvent>
    {

        private readonly ILogger<TestResultsCreatedIntegrationEventHandler> _logger = logger;

        private readonly ITestResultRawRepository _testResultRawRepository = testResultRawRepository;

        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(TestResultsCreatedIntegrationEvent notification, CancellationToken cancellationToken)
        {
            var testOrderId = notification.TestOrderId;

            _logger.LogInformation("Handling test results created event 'TestOrderId': {TestOrderId}.", testOrderId);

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

            _logger.LogInformation("Handled test results created event successfully: 'TestOrderId' {TestOrderId}.", testOrderId);
        }
    }

    public class TestResultsSyncUpCheckedAtMonitoringIntegrationEventHandler(
        ITestResultRawRepository testResultRawRepository,
        IEventPublisher eventPublisher,
        ILogger<TestResultsSyncUpCheckedAtMonitoringIntegrationEventHandler> logger)
        : INotificationEventHandler<TestResultsSyncUpCheckedAtMonitoringIntegrationEvent>
    {

        private readonly IEventPublisher _eventPublisher = eventPublisher;

        private readonly ILogger<TestResultsSyncUpCheckedAtMonitoringIntegrationEventHandler> _logger = logger;
        private readonly ITestResultRawRepository _testResultRawRepository = testResultRawRepository;

        public async Task Handle(TestResultsSyncUpCheckedAtMonitoringIntegrationEvent notification, CancellationToken cancellationToken)
        {
            var testOrderIds = notification.TestOrderIds;
            var eventId = notification.EventId;

            _logger.LogInformation("Handling list test orders need sync up event: 'EventId' {EventId}", eventId);

            foreach (var testOrderId in testOrderIds)
            {
                var testResultRawList = await _testResultRawRepository.GetTestResultsByTestOrderIdAsync(testOrderId, cancellationToken);
                if (!testResultRawList.Any())
                {
                    // Publish for Instrument Service.
                    await _eventPublisher.PublishAsync(notification);
                    _logger.LogInformation("Published notification about test order list need to sync up to Instrument Service: 'EventId' {EventId}", eventId);
                    return;
                }

                var testResults = testResultRawList.Select(t => JsonSerializer.Deserialize<TestResultDto>(t.Message));
                var testResultsEvent = new TestResultsSyncUpUpdatedFromMonitoringServiceIntegrationEvent
                {
                    TestOrderId = testOrderId,
                    TestResults = [.. testResults],
                    UpdatedBy = notification.UpdatedBy
                };

                await _eventPublisher.PublishAsync(testResultsEvent);
            }

            _logger.LogInformation("Published all missing test results corresponding to requested test order list: 'EventId' {EventId}", eventId);
        }
    }

    public class TestResultsSyncUpUpdatedFromInstrumentIntegrationEventHandler(
        ILogger<TestResultsSyncUpUpdatedFromInstrumentIntegrationEventHandler> logger,
        ITestResultRawRepository testResultRawRepository,
        IUnitOfWork unitOfWork)
        : INotificationEventHandler<TestResultsSyncUpUpdatedFromInstrumentIntegrationEvent>
    {
        private readonly ILogger<TestResultsSyncUpUpdatedFromInstrumentIntegrationEventHandler> _logger = logger;

        private readonly ITestResultRawRepository _testResultRawRepository = testResultRawRepository;

        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(TestResultsSyncUpUpdatedFromInstrumentIntegrationEvent notification, CancellationToken cancellationToken)
        {
            var testOrderId = notification.TestOrderId;

            _logger.LogInformation("Handling test results sync up updated from 'Instrument Service' integration event: 'TestOrderId' {TestOrderId}", testOrderId);

            var testResults = notification.TestResults;
            foreach (var testResult in testResults)
            {
                var testResultRaw = MapToTestResultRaw(testResult);
                await _testResultRawRepository.CreateTestResultRawAsync(testResultRaw, cancellationToken);
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Handled test results sync up updated from 'Instrument Service' integration event successfully: 'TestOrderId' {TestOrderId}", testOrderId);
        }

        private static TestResultRaw MapToTestResultRaw(TestResultDto testResult)
        {
            var testResultRaw = new TestResultRaw
            {
                TestResultRawId = Guid.NewGuid(),
                TestResultId = testResult.TestResultId,
                TestOrderId = testResult.TestOrderId,
                Message = JsonSerializer.Serialize(testResult, testResult.GetType()),
                CreatedBy = testResult.CreatedBy,
                CreatedAt = testResult.CreatedAt
            };

            return testResultRaw;
        }
    }
}
