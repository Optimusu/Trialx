using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trialx.Domain.EntitiesStudy;

namespace Trialx.AppInfra.ModelConfig.EntitiesStudy;

public class StudyUserConfig : IEntityTypeConfiguration<StudyUser>
{
    public void Configure(EntityTypeBuilder<StudyUser> builder)
    {
        builder.HasIndex(e => e.StudyUserId);
        builder.Property(x => x.StudyUserId).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.HasIndex(e => new { e.UsuarioId, e.StudyId, e.CorporationId }).IsUnique();
        //Proteccion de Borrado en Cascada
        builder.HasOne(e => e.Usuario).WithMany(e => e.StudyUsers).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Study).WithMany(e => e.StudyUsers).OnDelete(DeleteBehavior.Restrict);
    }
}