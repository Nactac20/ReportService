using Domain.Entities;

namespace Domain.Interfaces;

public interface IReportRepository
{
    Task<ReportRequest> CreateAsync(ReportRequest request, CancellationToken cancellationToken = default);
    Task<ReportRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ReportResult?> GetResultByRequestIdAsync(Guid requestId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReportRequest>> GetPendingBatchAsync(int batchSize, CancellationToken cancellationToken = default);
    Task UpdateAsync(ReportRequest request, CancellationToken cancellationToken = default);
    Task UpdateBatchAsync(IEnumerable<ReportRequest> requests, CancellationToken cancellationToken = default);
}