using System.Text;
using IRSearchEngine.Api.Messaging.Interfaces;
using RabbitMQ.Client;

namespace IRSearchEngine.Api.Messaging
{
    public class RabbitMQPublisher : IRabbitMQPublisher
    {
        private readonly RabbitMQConnection _connection;

        public RabbitMQPublisher(RabbitMQConnection connection)
        {
            _connection = connection;
        }

        public async Task Publish(string message, string queueName)
        {
            using var connection = await _connection.CreateConnection();

            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false );

            var body = Encoding.UTF8.GetBytes( message );

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: queueName,
                body: body);
        }
    }
}
