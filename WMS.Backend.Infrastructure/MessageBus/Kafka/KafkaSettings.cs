namespace WMS.Backend.Infrastructure.MessageBus.Kafka
{
    internal class KafkaSettings
    {
        internal const string Section = "Kafka";
        public string? BootstrapServers { get; set; }
        public int CancellationDelayMaxMs { get; set; } = 1000;
    }
}
