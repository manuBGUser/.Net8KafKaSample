using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsumerService.Interfaces
{
    public interface IMessageHandler
    {
        Task HandleAsync(string message, CancellationToken cancellationToken);
    }
}
