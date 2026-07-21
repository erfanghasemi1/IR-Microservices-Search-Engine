using IRSearchEngine.Api.Configuration;
using IRSearchEngine.Api.Interfaces;
using IRSearchEngine.Api.Messaging;
using IRSearchEngine.Api.Messaging.Interfaces;
using Microsoft.Extensions.Options;

namespace IRSearchEngine.Api.Services
{
    public class SearchService : ISearchService, IDisposable
    {
        private readonly IRabbitMQPublisher _rabbitMQPublisher;
        private readonly RabbitMQConsumer _rabbitMQConsumer;
        private readonly RabbitMQSettings _settings;
        private bool _disposed;

        public SearchService(IRabbitMQPublisher publisher, RabbitMQConsumer consumer, IOptions<RabbitMQSettings> options)
        {
            _rabbitMQPublisher = publisher;
            _rabbitMQConsumer = consumer;
            _settings = options.Value;
        }

        public async Task<string?> SearchAsync(string query)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(SearchService));

            var correlationId = Guid.NewGuid().ToString();

            // Publish the search request with correlation ID
            await _rabbitMQPublisher.PublishAsync(query, _settings.RequestQueue, correlationId);

            // Wait for response with correlation ID matching (timeout after 30 seconds)
            var result = await _rabbitMQConsumer.WaitForResponseAsync(correlationId, TimeSpan.FromSeconds(30));

            return result;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            // Don't dispose consumer here - it's shared
            _disposed = true;
        }
    }
}
