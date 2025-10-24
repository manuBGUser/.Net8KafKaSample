using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProducerService.Utilities
{
    public class KafkaPayload
    {
        public string Hash { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
