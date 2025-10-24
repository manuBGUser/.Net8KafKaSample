using ProducerService.Interfaces;
using ProducerService.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProducerService.Services
{
    public class HashMessageFactory : IMessageFactory
    {
        public string CreateMessage()
        {
            var timestamp = DateTime.UtcNow.ToString("O");
            return Utils.ComputeSha256Hash(timestamp);
        }
    }
}
