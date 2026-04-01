using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReportRepository> _logger;

    public ReportRepository(AppDbContext context, ILogger<ReportRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ReportRequest> CreateAsync(ReportRequest request, CancellationToken cancellationToken = default)
    {
        await _context.ReportRequests.AddAsync(request, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogDebug("Created report request {RequestId}", request.Id);
        return request;
    }

    public async Task<ReportRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ReportRequests
            .Include(r => r.Result)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<ReportResult?> GetResultByRequestIdAsync(Guid requestId, CancellationToken cancellationToken = default)
    {
        return await _context.ReportResults
            .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken);
    }

    public async Task<IReadOnlyList<ReportRequest>> GetPendingBatchAsync(int batchSize, CancellationToken cancellationToken = default)
    {
        var pendingRequests = await _context.ReportRequests
            .FromSqlRaw(@"
                UPDATE report_requests 
                SET status = 1, updated_at = NOW()
                WHERE id IN (
                    SELECT id FROM report_requests 
                    WHERE status = 0
                    ORDER BY created_at 
                    LIMIT {0}
                    FOR UPDATE SKIP LOCKED
                )
                RETURNING *", batchSize)
            .ToListAsync(cancellationToken);
        
        return pendingRequests;
    }

    public async Task UpdateAsync(ReportRequest request, CancellationToken cancellationToken = default)
    {
        _context.ReportRequests.Update(request);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateBatchAsync(IEnumerable<ReportRequest> requests, CancellationToken cancellationToken = default)
    {
        foreach (var request in requests)
        {
            _context.ReportRequests.Update(request);
        }
        await _context.SaveChangesAsync(cancellationToken);
    }
}