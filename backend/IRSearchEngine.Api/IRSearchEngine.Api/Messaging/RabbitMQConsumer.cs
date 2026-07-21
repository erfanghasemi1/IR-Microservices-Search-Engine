using System.Collections.Concurrent;
using System.Text;
using IRSearchEngine.Api.Configuration;
using IRSearchEngine.Api.Messaging.Interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace IRSearchEngine.Api.Messaging;

public class RabbitMQConsumer : IRabbitMQConsumer
{
    private readonly RabbitMQConnection _connection;
    private readonly RabbitMQSettings _settings;
    private IChannel? _channel;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<string>> _pendingRequests = new();
    private AsyncEventingBasicConsumer? _consumer;
    private string? _consumerTag;
    private readonly SemaphoreSlim _channelLock = new(1, 1);
    private bool _disposed;

    public RabbitMQConsumer(RabbitMQConnection connection, IOptions<RabbitMQSettings> options)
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
                queue: _settings.ResponseQueue,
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

    public async Task StartConsumingAsync(string queueName, Func<string, string, Task<string>> messageHandler)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(RabbitMQConsumer));

        var channel = await GetChannelAsync();

        _consumer = new AsyncEventingBasicConsumer(channel);

        _consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            var correlationId = eventArgs.BasicProperties?.CorrelationId;
            var body = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

            if (!string.IsNullOrEmpty(correlationId) && _pendingRequests.TryRemove(correlationId, out var tcs))
            {
                // We have a pending request waiting for this correlation ID
                tcs.TrySetResult(body);
            }
            else if (messageHandler != null)
            {
                // Process the message using the handler
                try
                {
                    var response = await messageHandler(body, correlationId ?? string.Empty);
                    // Response is handled by the caller via callback
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing message: {ex.Message}");
                }
            }

            // Acknowledge the message
            await channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false);
        };

        // Set prefetch to 1 to ensure fair distribution
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

        _consumerTag = await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: _consumer
        );

        Console.WriteLine($"Started consuming from queue: {queueName}");
    }

    public async Task<string?> WaitForResponseAsync(string correlationId, TimeSpan timeout)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(RabbitMQConsumer));

        var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingRequests[correlationId] = tcs;

        using var cts = new CancellationTokenSource(timeout);
        cts.Token.Register(() => tcs.TrySetCanceled());

        try
        {
            return await tcs.Task;
        }
        catch (TaskCanceledException)
        {
            _pendingRequests.TryRemove(correlationId, out _);
            Console.WriteLine($"Timeout waiting for response with correlationId: {correlationId}");
            return null;
        }
    }

    public async Task StopConsumingAsync()
    {
        if (!string.IsNullOrEmpty(_consumerTag) && _channel != null && _channel.IsOpen)
        {
            await _channel.BasicCancelAsync(_consumerTag);
            _consumerTag = null;
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        try
        {
            // Cancel all pending requests
            foreach (var kvp in _pendingRequests)
            {
                kvp.Value.TrySetCanceled();
            }
            _pendingRequests.Clear();

            // Stop consuming
            StopConsumingAsync().Wait(TimeSpan.FromSeconds(5));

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
