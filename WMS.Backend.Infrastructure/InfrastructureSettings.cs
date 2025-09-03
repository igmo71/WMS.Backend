using WMS.Backend.Infrastructure.Cache.Redis;
using WMS.Backend.Infrastructure.MessageBus.Kafka;

namespace WMS.Backend.Infrastructure
{
    internal class InfrastructureSettings
    {
        internal const string Section = "Infrastructure";

        public required CacheSettings Cache { get; set; }
        public required SignalRSettings SignalR { get; set; }
        public required MessageBusSettings MessageBus { get; set; }
    }

    internal class CacheSettings
    {
        public RedisSettings? Redis { get; set; }
    }

    public class SignalRSettings
    {
        public bool IsUse { get; set; }
    }

    internal class MessageBusSettings
    {
        public bool IsUse { get; set; }
        public KafkaSettings? Kafka { get; set; }
    }
}
