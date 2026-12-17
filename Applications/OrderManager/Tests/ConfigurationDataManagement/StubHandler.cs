using System.Net;
using System.Text;

using HomagConnect.OrderManager.Client;

namespace HomagConnect.OrderManager.Tests.ConfigurationDataManagement
{
    internal sealed class StubHandler(HttpStatusCode statusCode, string content, string mediaType = "application/json") : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        public string? Body { get; private set; }

        public ConfigurationDataManagementClient CreateClient()
        {
            return new ConfigurationDataManagementClient(new HttpClient(this) { BaseAddress = new Uri("https://connect.example.com") });
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;
            Body = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content, Encoding.UTF8, mediaType)
            };
        }
    }
}
