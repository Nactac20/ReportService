using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Infrastructure.MessageBus.Models;

namespace Infrastructure.MessageBus;

public interface IMessageBusConsumer
{
    Task StartConsumingAsync(CancellationToken cancellationToken = default);
}

public class RabbitMqConsumer : BackgroundService, IMessageBusConsumer
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private readonly RabbitMqOptions _options;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RabbitMqConsumer> _logger;
    private AsyncEventingBasicConsumer? _consumer;

    public RabbitMqConsumer(
        RabbitMqOptions options,
        IServiceScopeFactory scopeFactory,
        ILogger<RabbitMqConsumer> logger)
    {
        _options = options;
        _scopeFactory = scopeFactory;
        _logger = logger;
        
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
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("RabbitMQ consumer started for queue: {QueueName}", _options.QueueName);
        
        _consumer = new AsyncEventingBasicConsumer(_channel);
        
        _consumer.ReceivedAsync += async (sender, args) =>
        {
            var correlationId = Guid.NewGuid().ToString();
            
            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId,
                ["MessageId"] = args.BasicProperties?.MessageId ?? "unknown"
            }))
            {
                try
                {
                    var body = args.Body.ToArray();
                    var message = JsonSerializer.Deserialize<ReportRequestMessage>(body);
                    
                    _logger.LogInformation(
                        "Received message for product {ProductId}, order {OrderId}, period {PeriodFrom} to {PeriodTo}",
                        message?.ProductId, message?.OrderId, message?.PeriodFrom, message?.PeriodTo);
                    
                    using var scope = _scopeFactory.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<MediatR.IMediator>();
                    
                    if (message != null)
                    {
                        var command = new Application.Commands.CreateReport.CreateReportCommand(
                            message.ProductId,
                            message.OrderId,
                            message.PeriodFrom,
                            message.PeriodTo);
                        
                        await mediator.Send(command, stoppingToken);
                    }
                    
                    await _channel.BasicAckAsync(args.DeliveryTag, false, stoppingToken);
                    
                    _logger.LogInformation("Message processed successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message");
                    await _channel.BasicNackAsync(args.DeliveryTag, false, true, stoppingToken);
                }
            }
        };
        
        await _channel.BasicConsumeAsync(
            queue: _options.QueueName,
            autoAck: false,
            consumer: _consumer,
            cancellationToken: stoppingToken);
        
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
    
    public async Task StartConsumingAsync(CancellationToken cancellationToken = default)
    {
        await ExecuteAsync(cancellationToken);
    }
    
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("RabbitMQ consumer stopping");
        
        try
        {
            if (_channel != null && _channel.IsOpen)
            {
                await _channel.CloseAsync(cancellationToken);
            }
            if (_connection != null && _connection.IsOpen)
            {
                await _connection.CloseAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error closing RabbitMQ connection during stop");
        }
        
        await base.StopAsync(cancellationToken);
    }
    
    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}