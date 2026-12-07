using LogiFlow.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Sales
{
    public class StavkaNarudzbineConfiguration : IEntityTypeConfiguration<StavkaNarudzbine>
    {
        public void Configure(EntityTypeBuilder<StavkaNarudzbine> builder)
        {
            builder.HasKey(s => s.Id);

            // Veza ka Narudzbini je u NarudzbinaConfiguration
            builder.HasOne(s => s.Proizvod)
                   .WithMany()
                   .HasForeignKey(s => s.ProizvodId);   // Restrict: prodat proizvod se ne brise

            builder.Property(s => s.PdvStopa).HasPrecision(5, 2);   // snimak stope proizvoda
            // JedinicnaCena, IznosBezPdv, IznosPdv: (18,2) iz konvencije

            // Obezbedjuje isti proizvod najvise jednom po narudzbini (domen spaja kolicine)
            builder.HasIndex(s => new { s.NarudzbinaId, s.ProizvodId }).IsUnique();
        }
    }
}
