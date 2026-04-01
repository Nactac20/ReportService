namespace Infrastructure.MessageBus;

public class RabbitMqOptions
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string QueueName { get; set; } = "report_requests";
    public bool DurableQueue { get; set; } = true;
    public bool ExclusiveQueue { get; set; } = false;
    public bool AutoDeleteQueue { get; set; } = false;
}