using DotNetEnv;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;
using Xunit;

namespace Infrastructure.IntegrationTests;

public class TestContainersBase : IAsyncLifetime
{
    protected PostgreSqlContainer PostgreSql { get; private set; } = null!;
    protected RabbitMqContainer RabbitMq { get; private set; } = null!;
    protected string ConnectionString { get; private set; } = string.Empty;
    protected string RabbitMqConnectionString { get; private set; } = string.Empty;

    public TestContainersBase()
    {
        Env.Load("../../../src/Api/.env");
        
        PostgreSql = new PostgreSqlBuilder()
            .WithImage("postgres:15")
            .WithDatabase("reportdb_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithCleanUp(true)
            .Build();
        
        RabbitMq = new RabbitMqBuilder()
            .WithImage("rabbitmq:3-management")
            .WithUsername("guest")
            .WithPassword("guest")
            .WithCleanUp(true)
            .Build();
    }

    public async Task InitializeAsync()
    {
        await PostgreSql.StartAsync();
        await RabbitMq.StartAsync();
        
        ConnectionString = PostgreSql.GetConnectionString();
        RabbitMqConnectionString = RabbitMq.GetConnectionString();
        
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;
        
        using var context = new AppDbContext(options);
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await PostgreSql.DisposeAsync();
        await RabbitMq.DisposeAsync();
    }
}