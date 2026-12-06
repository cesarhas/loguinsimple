using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using loguinsimple.Domain.Entities;
 
namespace loguinsimple.Infrastructure.Data.Configurations;
 
public class CategoriaConfiguration : IEntityTypeConfiguration<Categorias>
{
    public void Configure(EntityTypeBuilder<Categorias> b)
    {
        b.ToTable("categorias");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Nombre).IsUnique();
    }
}