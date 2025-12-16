using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trialx.Domain.EntitiesStudy;

namespace Trialx.AppInfra.ModelConfig.EntitiesStudy;

public class EdocSignerConfig : IEntityTypeConfiguration<EdocSigner>
{
    public void Configure(EntityTypeBuilder<EdocSigner> builder)
    {
        builder.HasIndex(e => e.EdocSignerId);
        builder.Property(x => x.EdocSignerId).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.HasIndex(e => new { e.EdocStudyId, e.UsuarioId, e.CorporationId }).IsUnique();
        //Proteccion de Borrado en Cascada
        builder.HasOne(e => e.EdocStudy).WithMany(e => e.EdocSigners).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Usuario).WithMany(e => e.EdocSigners).OnDelete(DeleteBehavior.Restrict);
    }
}