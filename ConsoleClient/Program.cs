using ConsoleClient.Interfaces;
using ConsoleClient.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net;
using System.Threading.Tasks;

namespace ConsoleClient
{
    public class Program
    {
        public static Func<HttpClient> HttpClientFactory { get; set; } = () => new HttpClient();

        public static async Task<int> Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("⚠ Error: Debe especificar un URL como parámetro.");
                return 1;
            }

            var services = ConfigureServices();
            var serviceProvider = services.BuildServiceProvider();

            var httpService = serviceProvider.GetRequiredService<IHttpRequestService>();
            var (success, content, statusCode) = await httpService.GetAsync(args[0]);

            if (!success)
            {
                Console.WriteLine($"❌ Error HTTP: {(int)statusCode} - {content}");
                return (int)statusCode;
            }

            Console.WriteLine(content);
            return 0;
        }

        private static IServiceCollection ConfigureServices()
        {
            var services = new ServiceCollection();
            services.AddSingleton<IHttpRequestService>(sp => new HttpRequestService(HttpClientFactory));
            return services;
        }
    }
}
