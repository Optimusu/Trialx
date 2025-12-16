using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trialx.Domain.EntitiesStudy;

namespace Trialx.AppInfra.ModelConfig.EntitiesStudy;

public class EdocStudyConfig : IEntityTypeConfiguration<EdocStudy>
{
    public void Configure(EntityTypeBuilder<EdocStudy> builder)
    {
        builder.HasIndex(e => e.EdocStudyId);
        builder.Property(x => x.EdocStudyId).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.HasIndex(e => new { e.FileNameOriginal, e.CorporationId }).IsUnique();
        //Proteccion de Borrado en Cascada
        builder.HasOne(e => e.Study).WithMany(e => e.EdocStudies).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.EdocSubCategory).WithMany(e => e.EdocStudies).OnDelete(DeleteBehavior.Restrict);
    }
}