using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trialx.Domain.EntitiesStudy;

namespace Trialx.AppInfra.ModelConfig.EntitiesStudy;

public class EdocCategoryConfig : IEntityTypeConfiguration<EdocCategory>
{
    public void Configure(EntityTypeBuilder<EdocCategory> builder)
    {
        builder.HasIndex(e => e.EdocCategoryId);
        builder.Property(x => x.EdocCategoryId).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.HasIndex(e => new { e.Name, e.StudyId }).IsUnique();
        //Proteccion de Borrado en Cascada
        builder.HasOne(e => e.Study).WithMany(e => e.EdocCategories).OnDelete(DeleteBehavior.Restrict);
    }
}