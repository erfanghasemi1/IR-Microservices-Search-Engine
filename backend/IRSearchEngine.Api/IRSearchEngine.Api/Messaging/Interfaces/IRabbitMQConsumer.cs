namespace IRSearchEngine.Api.Messaging.Interfaces
{
    public interface IRabbitMQConsumer
    {
        Task<string?> ConsumeAsync(string queueName);
    }
}
