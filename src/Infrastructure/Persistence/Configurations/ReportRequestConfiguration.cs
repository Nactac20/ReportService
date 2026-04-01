using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ReportRequestConfiguration : IEntityTypeConfiguration<ReportRequest>
{
    public void Configure(EntityTypeBuilder<ReportRequest> builder)
    {
        builder.ToTable("report_requests");
        
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Id)
            .HasColumnName("id")
            .HasColumnType("uuid");
        
        builder.Property(r => r.ProductId)
            .HasColumnName("product_id")
            .IsRequired();
        
        builder.Property(r => r.OrderId)
            .HasColumnName("order_id")
            .IsRequired();
        
        builder.Property(r => r.PeriodFrom)
            .HasColumnName("period_from")
            .IsRequired();
        
        builder.Property(r => r.PeriodTo)
            .HasColumnName("period_to")
            .IsRequired();
        
        builder.Property(r => r.Status)
            .HasColumnName("status")
            .IsRequired();
        
        builder.Property(r => r.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
        
        builder.Property(r => r.ProcessedAt)
            .HasColumnName("processed_at");
        
        builder.Property(r => r.RetryCount)
            .HasColumnName("retry_count")
            .HasDefaultValue(0);
        
        builder.Property(r => r.ErrorMessage)
            .HasColumnName("error_message")
            .HasMaxLength(1000);

        builder.HasIndex(r => r.Status)
            .HasDatabaseName("ix_report_requests_status");
        
        builder.HasIndex(r => r.CreatedAt)
            .HasDatabaseName("ix_report_requests_created_at");
        
        builder.HasIndex(r => new { r.Status, r.CreatedAt })
            .HasDatabaseName("ix_report_requests_status_created_at");
  
        builder.HasOne(r => r.Result)
            .WithOne(r => r.Request)
            .HasForeignKey<ReportResult>(r => r.RequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}