using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Define la tabla y las restricciones de las tareas.</summary>
public sealed class TareaConfiguration : IEntityTypeConfiguration<TareaEntity>
{
    public void Configure(EntityTypeBuilder<TareaEntity> builder)
    {
        builder.ToTable("Tareas");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Titulo).IsRequired().HasMaxLength(TareaEntity.LongitudMaximaTitulo);
    }
}
