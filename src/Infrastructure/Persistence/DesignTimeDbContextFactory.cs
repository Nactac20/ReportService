using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using DotNetEnv;

namespace Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        Env.Load("../Api/.env");
        
        var connectionString = $"Host={Env.GetString("POSTGRES_HOST")};" +
                               $"Port={Env.GetString("POSTGRES_PORT")};" +
                               $"Database={Env.GetString("POSTGRES_DB")};" +
                               $"Username={Env.GetString("POSTGRES_USER")};" +
                               $"Password={Env.GetString("POSTGRES_PASSWORD")}";
        
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        
        return new AppDbContext(optionsBuilder.Options);
    }
}