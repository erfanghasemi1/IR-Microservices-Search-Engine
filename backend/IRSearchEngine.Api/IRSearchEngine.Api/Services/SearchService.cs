using IRSearchEngine.Api.Configuration;
using IRSearchEngine.Api.Interfaces;
using IRSearchEngine.Api.Messaging.Interfaces;
using Microsoft.Extensions.Options;

namespace IRSearchEngine.Api.Services
{
    public class SearchService : ISearchService
    {
        private readonly IRabbitMQPublisher _rabbitMQPublisher;
        private readonly IRabbitMQConsumer _rabbitMQConsumer;

        public SearchService(IRabbitMQPublisher publisher , IRabbitMQConsumer consumer)
        {
            _rabbitMQPublisher = publisher;
            _rabbitMQConsumer = consumer;
        }
        public async Task<string?> SearchAsync(string query)
        {
            await _rabbitMQPublisher.Publish(query, "ir-search-request");

            var result = await _rabbitMQConsumer.ConsumeAsync("ir-search-response");
            return result;
        }
    }
}
