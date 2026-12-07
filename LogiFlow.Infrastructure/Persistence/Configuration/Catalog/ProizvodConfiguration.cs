using LogiFlow.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Catalog
{
    public class ProizvodConfiguration : IEntityTypeConfiguration<Proizvod>
    {
        public void Configure(EntityTypeBuilder<Proizvod> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Sifra).IsRequired().HasMaxLength(50);
            builder.HasIndex(p => p.Sifra).IsUnique(); //nije password

            builder.Property(p => p.Naziv).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Opis).HasMaxLength(1000);
            builder.Property(p => p.Dimenzije).HasMaxLength(100);
            builder.Property(p => p.SlikaUrl).HasMaxLength(500);

            // TrenutnaCena: (18,2) iz globalne konvencije
            builder.Property(p => p.PdvStopa).HasPrecision(5, 2);   // procenat 0-100, npr. 20.00
            builder.Property(p => p.TezinaKg).HasPrecision(10, 3);  // npr. 12.345 kg

            builder.HasOne(p => p.Kategorija)
                   .WithMany()
                   .HasForeignKey(p => p.KategorijaId);             // Restrict

            // Istorija cena se zatvara (VaziDo), ne brise -> Restrict
            builder.HasMany(p => p.IstorijaCena)
                   .WithOne(ic => ic.Proizvod)
                   .HasForeignKey(ic => ic.ProizvodId);

            builder.Navigation(p => p.IstorijaCena).HasField("_istorijaCena");
        }
    }
}
