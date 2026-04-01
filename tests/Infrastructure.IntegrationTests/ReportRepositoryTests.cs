using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Infrastructure.IntegrationTests;

public class ReportRepositoryTests : TestContainersBase
{
    [Fact]
    public async Task CreateAsync_ShouldAddReportRequest()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;
        
        using var context = new AppDbContext(options);
        var repository = new ReportRepository(context, Mock.Of<ILogger<ReportRepository>>());
        
        var request = new ReportRequest(1, 2, DateTime.UtcNow, DateTime.UtcNow.AddDays(1));

        var result = await repository.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(1, result.ProductId);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnRequest_WhenExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;
        
        using var context = new AppDbContext(options);
        var repository = new ReportRepository(context, Mock.Of<ILogger<ReportRepository>>());
        
        var request = new ReportRequest(1, 2, DateTime.UtcNow, DateTime.UtcNow.AddDays(1));
        await repository.CreateAsync(request);

        var result = await repository.GetByIdAsync(request.Id);

        Assert.NotNull(result);
        Assert.Equal(request.Id, result.Id);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateRequest()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;
        
        using var context = new AppDbContext(options);
        var repository = new ReportRepository(context, Mock.Of<ILogger<ReportRepository>>());
        
        var request = new ReportRequest(1, 2, DateTime.UtcNow, DateTime.UtcNow.AddDays(1));
        await repository.CreateAsync(request);
        
        request.MarkAsFailed("Test error");
        await repository.UpdateAsync(request);

        var updated = await repository.GetByIdAsync(request.Id);
        Assert.Equal("Test error", updated?.ErrorMessage);
        Assert.Equal(Domain.Enums.ReportStatus.Failed, updated?.Status);
    }
}