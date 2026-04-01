using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace Domain.UnitTests;

public class ReportRequestTests
{
    [Fact]
    public void CreateReportRequest_ShouldSetCorrectProperties()
    {
        var productId = 123;
        var orderId = 456;
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;

        var request = new ReportRequest(productId, orderId, periodFrom, periodTo);

        request.Id.Should().NotBeEmpty();
        request.ProductId.Should().Be(productId);
        request.OrderId.Should().Be(orderId);
        request.PeriodFrom.Should().Be(periodFrom);
        request.PeriodTo.Should().Be(periodTo);
        request.Status.Should().Be(ReportStatus.Pending);
        request.RetryCount.Should().Be(0);
    }

    [Fact]
    public void CreateReportRequest_WithInvalidPeriod_ShouldThrowInvalidPeriodException()
    {
        var periodFrom = DateTime.UtcNow;
        var periodTo = DateTime.UtcNow.AddHours(-1);

        Action act = () => new ReportRequest(1, 1, periodFrom, periodTo);

        act.Should().Throw<InvalidPeriodException>()
            .WithMessage($"Invalid period: From {periodFrom} must be less than To {periodTo}");
    }

    [Fact]
    public void MarkAsProcessing_ShouldChangeStatusToProcessing()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);

        request.MarkAsProcessing();

        request.Status.Should().Be(ReportStatus.Processing);
    }

    [Fact]
    public void MarkAsProcessing_WhenNotPending_ShouldThrowInvalidReportStatusException()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);
        request.MarkAsProcessing();

        Action act = () => request.MarkAsProcessing();

        act.Should().Throw<InvalidReportStatusException>()
            .WithMessage($"Cannot transition report request {request.Id} from Processing to Processing");
    }

    [Fact]
    public void MarkAsCompleted_ShouldChangeStatusToCompleted()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);
        request.MarkAsProcessing();
        var result = new ReportResult(request.Id, 0.5, 10);

        request.MarkAsCompleted(result);

        request.Status.Should().Be(ReportStatus.Completed);
        request.Result.Should().Be(result);
        request.ProcessedAt.Should().NotBeNull();
    }

    [Fact]
    public void MarkAsCompleted_WhenNotProcessing_ShouldThrowInvalidReportStatusException()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);
        var result = new ReportResult(request.Id, 0.5, 10);

        Action act = () => request.MarkAsCompleted(result);

        act.Should().Throw<InvalidReportStatusException>()
            .WithMessage($"Cannot transition report request {request.Id} from Pending to Completed");
    }

    [Fact]
    public void MarkAsFailed_ShouldChangeStatusToFailed()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);

        request.MarkAsFailed("Error message");

        request.Status.Should().Be(ReportStatus.Failed);
        request.ErrorMessage.Should().Be("Error message");
        request.ProcessedAt.Should().NotBeNull();
    }

    [Fact]
    public void MarkAsFailed_WithEmptyErrorMessage_ShouldThrowArgumentException()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);

        Action act = () => request.MarkAsFailed("");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void IncrementRetry_ShouldIncreaseRetryCountAndResetToPending()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);
        request.MarkAsProcessing();

        request.IncrementRetry();

        request.RetryCount.Should().Be(1);
        request.Status.Should().Be(ReportStatus.Pending);
        request.ProcessedAt.Should().BeNull();
        request.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public void IncrementRetry_WhenMaxRetryExceeded_ShouldThrowMaxRetryCountExceededException()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);
        
        request.IncrementRetry();
        request.IncrementRetry();
        request.IncrementRetry();

        Action act = () => request.IncrementRetry();

        act.Should().Throw<MaxRetryCountExceededException>()
            .WithMessage($"Report request {request.Id} exceeded max retry count. Current: 3, Max: 3");
    }

    [Fact]
    public void CanBeRetried_ShouldReturnTrue_WhenRetryCountLessThan3()
    {
        var periodFrom = DateTime.UtcNow.AddDays(-7);
        var periodTo = DateTime.UtcNow;
        var request = new ReportRequest(1, 1, periodFrom, periodTo);
        
        request.CanBeRetried().Should().BeTrue();
        
        request.IncrementRetry();
        request.CanBeRetried().Should().BeTrue();
        
        request.IncrementRetry();
        request.CanBeRetried().Should().BeTrue();
        
        request.IncrementRetry();
        request.CanBeRetried().Should().BeFalse();
    }
}