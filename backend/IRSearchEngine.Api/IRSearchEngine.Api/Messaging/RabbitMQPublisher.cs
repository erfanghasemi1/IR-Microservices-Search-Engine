using System.Text;
using IRSearchEngine.Api.Configuration;
using IRSearchEngine.Api.Messaging.Interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace IRSearchEngine.Api.Messaging
{
    public class RabbitMQPublisher : IRabbitMQPublisher, IDisposable
    {
        private readonly RabbitMQConnection _connection;
        private readonly RabbitMQSettings _settings;
        private IChannel? _channel;
        private readonly SemaphoreSlim _channelLock = new(1, 1);
        private bool _disposed;

        public RabbitMQPublisher(RabbitMQConnection connection, IOptions<RabbitMQSettings> options)
        {
            _connection = connection;
            _settings = options.Value;
        }

        private async Task<IChannel> GetChannelAsync()
        {
            if (_channel != null && _channel.IsOpen)
                return _channel;

            await _channelLock.WaitAsync();
            try
            {
                // Double-check after acquiring lock
                if (_channel != null && _channel.IsOpen)
                    return _channel;

                // Dispose old channel
                if (_channel != null)
                {
                    try
                    {
                        if (_channel.IsOpen)
                            await _channel.CloseAsync();
                        _channel.Dispose();
                    }
                    catch
                    {
                        // Ignore errors
                    }
                    _channel = null;
                }

                // Create new channel
                _channel = await _connection.CreateChannelAsync();

                // Ensure queue exists
                await _channel.QueueDeclareAsync(
                    queue: _settings.RequestQueue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false
                );

                return _channel;
            }
            finally
            {
                _channelLock.Release();
            }
        }

        public async Task PublishAsync(string message, string queueName, string correlationId)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(RabbitMQPublisher));

            var channel = await GetChannelAsync();

            var properties = new BasicProperties
            {
                CorrelationId = correlationId,
                Persistent = true,
                ContentType = "text/plain",
                MessageId = Guid.NewGuid().ToString(),
                Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            };

            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: queueName,
                mandatory: false,
                basicProperties: properties,
                body: body
            );
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            try
            {
                if (_channel != null)
                {
                    if (_channel.IsOpen)
                    {
                        _channel.CloseAsync().Wait(TimeSpan.FromSeconds(5));
                    }
                    _channel.Dispose();
                    _channel = null;
                }
            }
            catch
            {
                // Ignore errors during disposal
            }
            finally
            {
                _channelLock.Dispose();
            }

            _disposed = true;
        }
    }
}
