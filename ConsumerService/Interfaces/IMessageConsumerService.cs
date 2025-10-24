using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsumerService.Interfaces
{
    public interface IMessageConsumerService
    {
        Task StartAsync(CancellationToken cancellationToken);
    }
}
