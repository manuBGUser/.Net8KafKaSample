using Confluent.Kafka;
using ConsumerService.Interfaces;

namespace ConsumerService.Services
{
    public class KafkaMessageConsumerService : IMessageConsumerService
    {
        private readonly ILogger<KafkaMessageConsumerService> _logger;
        private readonly IMessageHandler _handler;
        private readonly ConsumerConfig _config;
        private readonly string _topic;

        public KafkaMessageConsumerService(
            ILogger<KafkaMessageConsumerService> logger,
            IConfiguration config,
            IMessageHandler handler)
        {
            _logger = logger;
            _handler = handler;

            _config = new ConsumerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"] ?? "localhost:9092",
                GroupId = config["Kafka:GroupId"] ?? "default-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            _topic = config["Kafka:Topic"] ?? "system-dates";
        }

        public async Task StartAsync(CancellationToken stoppingToken)
        {
            using var consumer = new ConsumerBuilder<Null, string>(_config).Build();
            consumer.Subscribe(_topic);

            _logger.LogInformation("📡 Kafka Consumer iniciado... Topic: {Topic}", _topic);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = consumer.Consume(stoppingToken);
                    await _handler.HandleAsync(result.Message.Value, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("🔻 Cancelado por request");
            }
            finally
            {
                consumer.Close();
            }
        }
    }
}
