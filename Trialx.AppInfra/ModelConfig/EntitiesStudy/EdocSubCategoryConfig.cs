using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trialx.Domain.EntitiesStudy;

namespace Trialx.AppInfra.ModelConfig.EntitiesStudy;

public class EdocSubCategoryConfig : IEntityTypeConfiguration<EdocSubCategory>
{
    public void Configure(EntityTypeBuilder<EdocSubCategory> builder)
    {
        builder.HasIndex(e => e.EdocSubCategoryId);
        builder.Property(x => x.EdocSubCategoryId).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.HasIndex(e => new { e.Name, e.EdocCategoryId }).IsUnique();
        //Proteccion de Borrado en Cascada
        builder.HasOne(e => e.Study).WithMany(e => e.EdocSubCategories).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.EdocCategory).WithMany(e => e.EdocSubCategories).OnDelete(DeleteBehavior.Restrict);
    }
}