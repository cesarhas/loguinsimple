using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using loguinsimple.Domain.Entities;
 
namespace loguinsimple.Infrastructure.Data.Configurations;
 
public class ProductosConfigurations : IEntityTypeConfiguration<Productos>
{
    public void Configure(EntityTypeBuilder<Productos> b)
    {
        b.ToTable("productos");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(500).IsRequired();
        b.Property(x => x.Precio).HasPrecision(18, 2).IsRequired();
        b.HasOne(x => x.Categorias)
            .WithMany(x => x.Productos)
            .HasForeignKey(x => x.CategoriaId);
    }
}