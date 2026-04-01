using Application.Commands.CreateReport;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using FluentAssertions;
using Xunit;

namespace Application.UnitTests;

public class CreateReportCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateReportRequest()
    {
        var repositoryMock = new Mock<IReportRepository>();
        var loggerMock = new Mock<ILogger<CreateReportCommandHandler>>();
        
        var handler = new CreateReportCommandHandler(repositoryMock.Object, loggerMock.Object);
        var command = new CreateReportCommand(123, 456, DateTime.UtcNow.AddDays(-7), DateTime.UtcNow);
        
        repositoryMock.Setup(x => x.CreateAsync(It.IsAny<ReportRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ReportRequest r, CancellationToken ct) => r);
        
        var result = await handler.Handle(command, CancellationToken.None);
        
        result.RequestId.Should().NotBeEmpty();
        result.Status.Should().Be(Domain.Enums.ReportStatus.Pending);
        result.Message.Should().Be("Report request created successfully");
        
        repositoryMock.Verify(x => x.CreateAsync(It.IsAny<ReportRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}