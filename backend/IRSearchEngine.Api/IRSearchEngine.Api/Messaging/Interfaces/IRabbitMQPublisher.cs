namespace IRSearchEngine.Api.Messaging.Interfaces
{
    public interface IRabbitMQPublisher
    {
        Task PublishAsync(string message, string queueName, string correlationId);
    }
}
