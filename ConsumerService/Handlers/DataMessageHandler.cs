using ConsumerService.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsumerService.Handlers
{
    public class DateMessageHandler : IMessageHandler
    {
        private readonly ILogger<DateMessageHandler> _logger;

        public DateMessageHandler(ILogger<DateMessageHandler> logger)
        {
            _logger = logger;
        }

        public Task HandleAsync(string message, CancellationToken token)
        {
            var now = DateTime.UtcNow.ToString("O");
            try
            {
                var payload = JsonSerializer.Deserialize<KafkaPayload>(message);

                if (payload != null)
                {
                    _logger.LogInformation("✅ Hash recibido: {Hash} | 📅 Timestamp original: {Timestamp} | 🕒 Fecha procesado: {Processed}",
                        payload.Hash, payload.Timestamp.ToString("O"), now);
                }
                else
                {
                    _logger.LogWarning("⚠ No se pudo deserializar el mensaje: {Message}", message);
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError("❌ Error al deserializar mensaje: {Error}", ex.Message);
            }
            return Task.CompletedTask;
        }
    }
}
