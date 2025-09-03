using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Serilog;
using WMS.Backend.Application.Abstractions.EventBus;
using Dto = WMS.Shared.Models;

namespace WMS.Backend.Infrastructure.MessageBus.Kafka
{
    internal class KafkaEventProducer<T> : IMessageBus<T> where T : Dto.EntityBase
    {
        private readonly ILogger _log = Log.ForContext<KafkaEventProducer<T>>();
        private readonly KafkaSettings _kafkaSettings;
        private readonly IProducer<Guid, T?> _producer;

        public KafkaEventProducer(IConfiguration configuration)
        {
            _kafkaSettings = configuration.GetSection(InfrastructureSettings.Section).Get<InfrastructureSettings>() ?.MessageBus?.Kafka
               ?? throw new InvalidOperationException("Kafka Settings Not Found");

            _producer = BuildProducer();
        }

        private IProducer<Guid, T?> BuildProducer()
        {
            var config = new ProducerConfig
            {
                BootstrapServers = _kafkaSettings.BootstrapServers,
                CancellationDelayMaxMs = _kafkaSettings.CancellationDelayMaxMs
            };

            return new ProducerBuilder<Guid, T?>(config)
                .SetKeySerializer(new JsonSerializer<Guid>())
                .SetValueSerializer(new JsonSerializer<T?>())
                .Build();
        }

        public async Task PublishAsync<TEvent>(TEvent appEvent) where TEvent : IAppEvent<T>
        {
            var (topic, message) = CreateTopicMessage(appEvent);
            try
            {
                var cts = new CancellationTokenSource(_kafkaSettings.CancellationDelayMaxMs);

                var deliveryResult = await _producer.ProduceAsync(topic, message, cts.Token);

                _log.Debug("{Source} {@Message} {@Status}", $"{nameof(KafkaEventProducer<T>)} {topic}", message, deliveryResult.Status);
            }
            catch (TaskCanceledException ex)
            {
                _log.Error(ex, "{Source} {@Message}", $"{nameof(KafkaEventProducer<T>)} {topic}", topic, message);
            }
        }

        private static (string topic, Message<Guid, T?> message) CreateTopicMessage<TEvent>(TEvent appEvent) where TEvent : IAppEvent<T>
        {
            var (topic, message) = appEvent switch
            {
                AppEvent.Created<T> created => (
                    typeof(T).Name + AppEvent.EventType.Created,
                    new Message<Guid, T?> { Key = created.Value.Id, Value = created.Value }
                    ),
                AppEvent.Updated<T> updated => (
                    typeof(T).Name + AppEvent.EventType.Updated,
                    new Message<Guid, T?> { Key = updated.Value.Id, Value = updated.Value }
                    ),
                AppEvent.Deleted<T> deleted => (
                    typeof(T).Name + AppEvent.EventType.Deleted,
                    new Message<Guid, T?> { Key = deleted.Value.Id, Value = null }
                    ),
                _ => throw new NotSupportedException($"{nameof(KafkaEventProducer<T>)} Event type is not supported")
            };

            return (topic, message);
        }
    }
}
