using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ReportResultConfiguration : IEntityTypeConfiguration<ReportResult>
{
    public void Configure(EntityTypeBuilder<ReportResult> builder)
    {
        builder.ToTable("report_results");
        
        builder.HasKey(r => r.RequestId);
        
        builder.Property(r => r.RequestId)
            .HasColumnName("request_id")
            .HasColumnType("uuid");
        
        builder.Property(r => r.Ratio)
            .HasColumnName("ratio")
            .HasPrecision(10, 4);
        
        builder.Property(r => r.PaymentCount)
            .HasColumnName("payment_count");
        
        builder.Property(r => r.CalculatedAt)
            .HasColumnName("calculated_at")
            .IsRequired();
    }
}