using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleClient.Interfaces
{
    public interface IHttpRequestService
    {
        Task<(bool Success, string Content, HttpStatusCode StatusCode)> GetAsync(string url);
    }
}
