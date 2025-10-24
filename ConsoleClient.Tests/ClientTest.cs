using ConsoleClient;
using FluentAssertions;
using Moq;
using Moq.Protected;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace ConsoleClient.Tests
{
    public class ClientTests
    {
        [Fact]
        public async Task Main_ShouldReturn1_WhenNoUrlProvided()
        {
            var exitCode = await Program.Main(new string[] { });
            exitCode.Should().Be(1);
        }

        [Fact]
        public async Task Main_ShouldReturn0_WhenResponseIsSuccess()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"ok\":true}")
            };

            SetupHttpClientMock(response);

            var exitCode = await Program.Main(new[] { "https://test.com" });
            exitCode.Should().Be(0);
        }

        [Fact]
        public async Task Main_ShouldReturn404_WhenNotFound()
        {
            var response = new HttpResponseMessage(HttpStatusCode.NotFound);

            SetupHttpClientMock(response);

            var exitCode = await Program.Main(new[] { "https://test.com/notfound" });
            exitCode.Should().Be(404);
        }

        private void SetupHttpClientMock(HttpResponseMessage response)
        {
            var handlerMock = new Mock<HttpMessageHandler>();

            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(response);

            Program.HttpClientFactory = () => new HttpClient(handlerMock.Object);
        }
    }
}
