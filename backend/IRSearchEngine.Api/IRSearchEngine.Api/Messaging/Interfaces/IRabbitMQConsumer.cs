namespace IRSearchEngine.Api.Messaging.Interfaces
{
    public interface IRabbitMQConsumer : IDisposable
    {
        Task StartConsumingAsync(string queueName, Func<string, string, Task<string>> messageHandler);
        Task StopConsumingAsync();
    }
}
