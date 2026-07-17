using IRSearchEngine.Api.Configuration;
using IRSearchEngine.Api.Interfaces;
using IRSearchEngine.Api.Messaging.Interfaces;
using Microsoft.Extensions.Options;

namespace IRSearchEngine.Api.Services
{
    public class SearchService : ISearchService
    {
        private readonly IRabbitMQPublisher _rabbitMQPublisher;

        public SearchService(IRabbitMQPublisher publisher)
        {
            _rabbitMQPublisher = publisher;
        }
        public async Task<string> SearchAsync(string query)
        {
            await _rabbitMQPublisher.Publish(query, "ir-search-request");

            return "Message sent to RabbitMQ.";
        }
    }
}
