using IRSearchEngine.Api.Configuration;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace IRSearchEngine.Api.Messaging
{
    public class RabbitMQConnection : IDisposable
    {
        private readonly RabbitMQSettings _settings;
        private IConnection? _connection;
        private readonly SemaphoreSlim _connectionLock = new(1, 1);
        private bool _disposed;

        public RabbitMQConnection(IOptions<RabbitMQSettings> options)
        {
            _settings = options.Value;
        }

        public bool IsConnected => _connection != null && _connection.IsOpen;

        public async Task<IConnection> GetConnectionAsync()
        {
            if (IsConnected)
                return _connection!;

            await _connectionLock.WaitAsync();
            try
            {
                // Double-check after acquiring lock
                if (IsConnected)
                    return _connection!;

                // Dispose old connection if exists
                if (_connection != null)
                {
                    try
                    {
                        if (_connection.IsOpen)
                            await _connection.CloseAsync();
                        _connection.Dispose();
                    }
                    catch
                    {
                        // Ignore errors during cleanup
                    }
                    _connection = null;
                }

                // Create new connection with retry
                _connection = await CreateConnectionWithRetryAsync();
                return _connection;
            }
            finally
            {
                _connectionLock.Release();
            }
        }

        private async Task<IConnection> CreateConnectionWithRetryAsync(int maxRetries = 5, int delayMs = 2000)
        {
            Exception? lastException = null;

            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    var factory = new ConnectionFactory()
                    {
                        HostName = _settings.HostName,
                        Port = _settings.Port,
                        UserName = _settings.UserName,
                        Password = _settings.Password,
                        AutomaticRecoveryEnabled = true,
                        NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
                        RequestedHeartbeat = TimeSpan.FromSeconds(30)
                    };

                    var connection = await factory.CreateConnectionAsync();
                    Console.WriteLine($"Successfully connected to RabbitMQ at {_settings.HostName}:{_settings.Port}");
                    return connection;
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    Console.WriteLine($"Failed to connect to RabbitMQ (attempt {i + 1}/{maxRetries}): {ex.Message}");

                    if (i < maxRetries - 1)
                    {
                        await Task.Delay(delayMs * (i + 1)); // Exponential backoff
                    }
                }
            }

            throw new InvalidOperationException(
                $"Failed to connect to RabbitMQ after {maxRetries} attempts", lastException);
        }

        public async Task<IChannel> CreateChannelAsync()
        {
            var connection = await GetConnectionAsync();

            if (!connection.IsOpen)
            {
                throw new InvalidOperationException("RabbitMQ connection is not open.");
            }

            return await connection.CreateChannelAsync();
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            try
            {
                if (_connection != null)
                {
                    if (_connection.IsOpen)
                    {
                        _connection.CloseAsync().Wait(TimeSpan.FromSeconds(5));
                    }
                    _connection.Dispose();
                    _connection = null;
                }
            }
            catch
            {
                // Ignore errors during disposal
            }
            finally
            {
                _connectionLock.Dispose();
            }

            _disposed = true;
        }
    }
}
