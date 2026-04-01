using Domain.Interfaces;
using Infrastructure.BackgroundServices;
using Infrastructure.DataProviders;
using Infrastructure.MessageBus;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IConversionDataProvider, FakeConversionDataProvider>();
        
        var rabbitMqOptions = new RabbitMqOptions();
        configuration.GetSection("RabbitMQ").Bind(rabbitMqOptions);
        services.AddSingleton(rabbitMqOptions);
        
        var batchOptions = new BatchProcessingOptions();
        configuration.GetSection("BatchProcessing").Bind(batchOptions);
        services.AddSingleton(batchOptions);
        
        services.AddSingleton<IMessageBusProducer, RabbitMqProducer>();
        services.AddHostedService<RabbitMqConsumer>();
        services.AddHostedService<BatchProcessingService>();
        
        return services;
    }
}