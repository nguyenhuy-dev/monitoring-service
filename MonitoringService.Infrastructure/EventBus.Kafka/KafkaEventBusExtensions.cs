using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MonitoringService.Application.Interfaces.EventBus;
using System.Text.Json;
namespace MonitoringService.Infrastructure.EventBus.Kafka
{
    public static class KafkaEventBusExtensions
    {
        public static IHostApplicationBuilder AddKafkaMessageEnvelopConsumer(this IHostApplicationBuilder builder, string groupId, string connectionName = "kafka")
        {
            builder.AddKafkaConsumer<string, MessageEnvelop>(connectionName,
                settings =>
                {
                    settings.Config.GroupId = groupId;
                    settings.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
                },
                builder =>
                {
                    builder.SetValueDeserializer(new MessageEnvelopDeserializer());
                }
            );

            return builder;
        }

        public static IHostApplicationBuilder AddKafkaEventConsumer(this IHostApplicationBuilder builder, Action<EventHandlingWorkerOptions>? configureOptions = null, string connectionName = "kafka")
        {
            var options = new EventHandlingWorkerOptions();
            configureOptions?.Invoke(options);

            builder.AddKafkaMessageEnvelopConsumer(options.KafkaGroupId, connectionName);
            builder.Services.AddSingleton(options);
            builder.Services.AddSingleton(services => options.IntegrationEventFactory);
            builder.Services.AddHostedService<EventHandlingService>();

            return builder;
        }
    }

    internal class MessageEnvelopDeserializer : IDeserializer<MessageEnvelop>
    {
        public MessageEnvelop Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            return JsonSerializer.Deserialize<MessageEnvelop>(data) ?? throw new InvalidOperationException("Error deserialize data.");
        }
    }
}
