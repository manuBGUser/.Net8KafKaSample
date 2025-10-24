using ConsoleClient.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleClient.Services
{
    public class HttpRequestService : IHttpRequestService
    {
        private readonly Func<HttpClient> _httpClientFactory;

        public HttpRequestService(Func<HttpClient> httpClientFactory)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        }

        public async Task<(bool Success, string Content, HttpStatusCode StatusCode)> GetAsync(string url)
        {
            using var client = _httpClientFactory();

            try
            {
                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                return (response.IsSuccessStatusCode, content, response.StatusCode);
            }
            catch (HttpRequestException)
            {
                return (false, "Error de solicitud", HttpStatusCode.ServiceUnavailable);
            }
            catch (Exception ex)
            {
                return (false, $"Error inesperado: {ex.Message}", HttpStatusCode.InternalServerError);
            }
        }
    }
}
