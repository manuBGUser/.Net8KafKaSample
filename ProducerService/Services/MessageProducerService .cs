using Confluent.Kafka;
using ProducerService.Interfaces;
using ProducerService.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProducerService.Services
{
    public class KafkaMessageProducerService : IMessageProducerService
    {
        private readonly ILogger<KafkaMessageProducerService> _logger;
        private readonly IProducer<Null, string> _producer;
        private readonly string _topic;

        public KafkaMessageProducerService(
            ILogger<KafkaMessageProducerService> logger,
            IConfiguration config)
        {
            _logger = logger;

            var producerConfig = new ProducerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"] ?? "localhost:9092"
            };

            _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
            _topic = config["Kafka:Topic"] ?? "system-dates";
        }

        public async Task ProduceAsync(string message, CancellationToken cancellationToken)
        {
            var payload = new KafkaPayload
            {
                Hash = message,
                Timestamp = DateTime.UtcNow
            };

            string jsonMessage = JsonSerializer.Serialize(payload);

            try
            {
                await _producer.ProduceAsync(_topic,
                    new Message<Null, string> { Value = jsonMessage },
                    cancellationToken);

                _logger.LogInformation("✅ Mensaje enviado a Kafka: {Value}", jsonMessage);
            }
            catch (ProduceException<Null, string> ex)
            {
                _logger.LogError("❌ Error enviando mensaje: {Reason}", ex.Error.Reason);
            }
        }
    }
}
