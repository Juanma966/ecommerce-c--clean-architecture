using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiApp.Domain.Entities;

namespace MiApp.Infrastructure.Persistence.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever(); // Guid generated in the domain

        builder.Property(p => p.Fecha).IsRequired();
        builder.Property(p => p.Total).HasColumnType("decimal(18,2)");

        // Store the enum as readable text, not as a number
        builder.Property(p => p.Estado)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        builder.HasOne(p => p.Usuario)
               .WithMany()
               .HasForeignKey(p => p.UsuarioId)
               .OnDelete(DeleteBehavior.Restrict);

        // Detalles is read-only: EF fills the private _detalles field
        builder.Navigation(p => p.Detalles)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
