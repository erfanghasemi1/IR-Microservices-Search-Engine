using IRSearchEngine.Api.Configuration;
using Microsoft.Extensions.Options;

namespace IRSearchEngine.Api.Messaging;

public class RabbitMQConsumerService : BackgroundService
{
    private readonly RabbitMQConsumer _consumer;
    private readonly RabbitMQSettings _settings;
    private readonly ILogger<RabbitMQConsumerService> _logger;

    public RabbitMQConsumerService(
        RabbitMQConsumer consumer,
        IOptions<RabbitMQSettings> options,
        ILogger<RabbitMQConsumerService> logger)
    {
        _consumer = consumer;
        _settings = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting RabbitMQ consumer service...");

        try
        {
            // Start consuming from the response queue
            await _consumer.StartConsumingAsync(
                _settings.ResponseQueue,
                async (message, correlationId) =>
                {
                    _logger.LogInformation("Received message with correlationId: {CorrelationId}", correlationId);
                    // Messages are handled by the WaitForResponseAsync method
                    return message;
                });

            _logger.LogInformation("RabbitMQ consumer started successfully. Waiting for messages...");

            // Keep the service running until cancellation
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("RabbitMQ consumer service stopping...");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in RabbitMQ consumer service");
            throw;
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping RabbitMQ consumer service...");
        await _consumer.StopConsumingAsync();
        await base.StopAsync(cancellationToken);
    }
}
