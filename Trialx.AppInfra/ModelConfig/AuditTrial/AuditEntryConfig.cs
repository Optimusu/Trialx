using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trialx.Domain.AuditTrial;

namespace Trialx.AppInfra.ModelConfig.AuditTrial;

public class AuditEntryConfig : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.HasKey(e => e.AuditEntryId);
        builder.Property(x => x.AuditEntryId).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(e => e.Timestamp).IsRequired();
        builder.Property(e => e.Actor).HasMaxLength(100);
        builder.Property(e => e.Action).HasMaxLength(100);
        builder.Property(e => e.Entity).HasMaxLength(100);
        builder.Property(e => e.EntityId).HasMaxLength(100);
        builder.Property(e => e.ChangesJson).HasColumnType("nvarchar(max)");
        builder.Property(e => e.SourceIp).HasMaxLength(45); // IPv6 compatible
        builder.Property(e => e.Context).HasMaxLength(100);
        builder.Property(e => e.Hash).HasMaxLength(256);
    }
}