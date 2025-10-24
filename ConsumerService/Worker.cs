using ConsumerService.Interfaces;

namespace ConsumerService
{
    public class Worker : BackgroundService
    {
        private readonly IMessageConsumerService _consumerService;

        public Worker(IMessageConsumerService consumerService)
        {
            _consumerService = consumerService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await _consumerService.StartAsync(stoppingToken);
        }
    }
}
