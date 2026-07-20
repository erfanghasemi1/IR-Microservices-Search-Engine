using System.Text;
using System.Threading.Channels;
using IRSearchEngine.Api.Messaging.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace IRSearchEngine.Api.Messaging;

public class RabbitMQConsumer : IRabbitMQConsumer
{
    private readonly RabbitMQConnection _connection;

    public RabbitMQConsumer(RabbitMQConnection connection)
    {
        _connection = connection;
    }


    public async Task<string?> ConsumeAsync(string queueName)
    {
        var connection = await _connection.CreateConnection();

        var channel = await connection.CreateChannelAsync();


        await channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false);


        var tcs = new TaskCompletionSource<string?>();


        var consumer = new AsyncEventingBasicConsumer(channel);


        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            var body = eventArgs.Body.ToArray();

            var message = Encoding.UTF8.GetString(body);


            tcs.TrySetResult(message);


            await channel.CloseAsync();
            await connection.CloseAsync();
        };


        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: true,
            consumerTag: string.Empty,
            noLocal: false,
            exclusive: false,
            arguments: null,
            consumer: consumer);


        return await tcs.Task;
    }
}