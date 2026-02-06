using System.Net;
using System.Text;

namespace Codi.Core.Tests.Helpers
{
    public class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> _responses = new();

        public List<HttpRequestMessage> SentRequests { get; } = [];

        public MockHttpMessageHandler WithResponse(HttpStatusCode statusCode, string? content = null)
        {
            var response = new HttpResponseMessage(statusCode);

            if (content is not null)
                response.Content = new StringContent(content, Encoding.UTF8, "application/json");

            _responses.Enqueue(response);
            return this;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            SentRequests.Add(request);

            if (_responses.Count == 0)
                throw new InvalidOperationException("No hay respuestas configuradas en el mock");

            return Task.FromResult(_responses.Dequeue());
        }
    }
}
