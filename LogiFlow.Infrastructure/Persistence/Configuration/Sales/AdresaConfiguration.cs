using LogiFlow.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Sales
{
    public class AdresaConfiguration : IEntityTypeConfiguration<Adresa>
    {
        public void Configure(EntityTypeBuilder<Adresa> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Naziv).HasMaxLength(100);          // npr. "Magacin Zemun"
            builder.Property(a => a.Ulica).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Broj).IsRequired().HasMaxLength(20);
            builder.Property(a => a.Grad).IsRequired().HasMaxLength(100);
            builder.Property(a => a.PostanskiBroj).IsRequired().HasMaxLength(10);
            builder.Property(a => a.Napomena).HasMaxLength(500);

            // Zona je opciona dok je sef ne dodeli. Restrict: dok ima adresa koje joj pripadaju nema brisanja zone
            builder.HasOne(a => a.Zona)
                   .WithMany()
                   .HasForeignKey(a => a.ZonaId);
        }
    }
}
