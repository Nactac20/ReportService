using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Infrastructure.MessageBus;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;
using DotNetEnv;
using Xunit;

namespace Api.IntegrationTests;

public class WebApplicationFactoryWithContainers : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSql;
    private readonly RabbitMqContainer _rabbitMq;

    public WebApplicationFactoryWithContainers()
    {
        Env.Load("../../../src/Api/.env");
        
        _postgreSql = new PostgreSqlBuilder()
            .WithImage("postgres:15")
            .WithDatabase("reportdb_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithCleanUp(true)
            .Build();
        
        _rabbitMq = new RabbitMqBuilder()
            .WithImage("rabbitmq:3-management")
            .WithUsername("guest")
            .WithPassword("guest")
            .WithPortBinding(5672, true)
            .WithCleanUp(true)
            .Build();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }
            
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(_postgreSql.GetConnectionString()));
            
            var rabbitMqOptionsDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(RabbitMqOptions));
            
            if (rabbitMqOptionsDescriptor != null)
            {
                services.Remove(rabbitMqOptionsDescriptor);
            }
            
            var rabbitMqOptions = new RabbitMqOptions
            {
                HostName = "localhost",
                Port = _rabbitMq.GetMappedPublicPort(5672),
                UserName = "guest",
                Password = "guest",
                QueueName = "report_requests_test"
            };
            services.AddSingleton(rabbitMqOptions);
        });
        
        builder.UseEnvironment("Testing");
    }

    public async Task InitializeAsync()
    {
        await _postgreSql.StartAsync();
        await _rabbitMq.StartAsync();
        
        await Task.Delay(5000);
        
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_postgreSql.GetConnectionString())
            .Options;
        
        using var context = new AppDbContext(options);
        await context.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        await _postgreSql.DisposeAsync();
        await _rabbitMq.DisposeAsync();
    }
}