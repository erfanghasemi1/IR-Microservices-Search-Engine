using IRSearchEngine.Api.Configuration;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace IRSearchEngine.Api.Messaging
{
    public class RabbitMQConnection
    {
        private readonly RabbitMQSettings _settings;

        public RabbitMQConnection(IOptions<RabbitMQSettings> options)
        {
            _settings = options.Value;
        }

        public async Task<IConnection> CreateConnection()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            return await factory.CreateConnectionAsync();
        }
    }
}
