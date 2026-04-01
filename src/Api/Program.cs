using Application;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using DotNetEnv;
using Api.Grpc.Services;
using Api.Middleware;

namespace Api;

public partial class Program
{
    public static void Main(string[] args)
    {
        Env.Load();
        
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithThreadId()
            .Enrich.WithMachineName()
            .Enrich.WithEnvironmentUserName()
            .WriteTo.Console(outputTemplate: 
                "[{Timestamp:HH:mm:ss} {Level:u3}] {CorrelationId} {ThreadId} {SourceContext} {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                "logs/report-service-.log",
                rollingInterval: RollingInterval.Day,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {CorrelationId} {ThreadId} {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
        
        try
        {
            Log.Information("Starting Report Service");
            
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Host.UseSerilog();
            
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenLocalhost(5000);
                options.ListenLocalhost(5001, listenOptions =>
                {
                    listenOptions.UseHttps();
                });
            });
            
            var connectionString = $"Host={Env.GetString("POSTGRES_HOST")};" +
                                   $"Port={Env.GetString("POSTGRES_PORT")};" +
                                   $"Database={Env.GetString("POSTGRES_DB")};" +
                                   $"Username={Env.GetString("POSTGRES_USER")};" +
                                   $"Password={Env.GetString("POSTGRES_PASSWORD")}";
            
            builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString;
            
            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddGrpc();
            builder.Services.AddControllers();
            builder.Services.AddHealthChecks();
            
            var app = builder.Build();
            
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                dbContext.Database.Migrate();
            }
            
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            
            app.UseRouting();
            app.UseMiddleware<CorrelationIdMiddleware>();
            app.UseMiddleware<DomainExceptionHandlerMiddleware>();
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.MapGrpcService<ReportGrpcService>();
            app.MapControllers();
            app.MapHealthChecks("/health");
            app.MapGet("/", () => "Report Service is running!");
            
            app.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Report Service terminated unexpectedly");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}