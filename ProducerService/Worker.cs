using Confluent.Kafka;
using ProducerService.Interfaces;
using ProducerService.Utilities;
using System.Security.Cryptography;
using System.Text;

namespace ProducerService
{
    public class Worker : BackgroundService
    {
        private readonly IMessageProducerService _producerService;
        private readonly IMessageFactory _messageFactory;

        public Worker(IMessageProducerService producerService, IMessageFactory messageFactory)
        {
            _producerService = producerService;
            _messageFactory = messageFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var message = _messageFactory.CreateMessage();
                await _producerService.ProduceAsync(message, stoppingToken);
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
