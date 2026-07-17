namespace IRSearchEngine.Api.Messaging.Interfaces
{
    public interface IRabbitMQPublisher
    {
        Task Publish(string message, string queueName);
    }
}
