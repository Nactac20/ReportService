using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace Infrastructure.MessageBus;

public interface IMessageBusProducer
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default);
}

public class RabbitMqProducer : IMessageBusProducer, IAsyncDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private readonly RabbitMqOptions _options;
    private bool _disposed;

    public RabbitMqProducer(RabbitMqOptions options)
    {
        _options = options;
        
        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            Port = _options.Port,
            UserName = _options.UserName,
            Password = _options.Password,
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };
        
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        
        _channel.QueueDeclareAsync(
            queue: _options.QueueName,
            durable: _options.DurableQueue,
            exclusive: _options.ExclusiveQueue,
            autoDelete: _options.AutoDeleteQueue,
            arguments: null).GetAwaiter().GetResult();
    }
    
    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);
        
        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent
        };
        
        await _channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: _options.QueueName,
            mandatory: true,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);
    }
    
    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        
        await _channel.CloseAsync();
        await _connection.CloseAsync();
        _channel.Dispose();
        _connection.Dispose();
        
        _disposed = true;
    }
}