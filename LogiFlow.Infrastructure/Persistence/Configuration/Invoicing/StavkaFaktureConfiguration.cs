using LogiFlow.Domain.Entities.Invoicing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Invoicing
{
    public class StavkaFaktureConfiguration : IEntityTypeConfiguration<StavkaFakture>
    {
        public void Configure(EntityTypeBuilder<StavkaFakture> builder)
        {
            builder.HasKey(s => s.Id);

            // Veza ka Fakturi je u FakturaConfiguration
            builder.HasOne(s => s.StavkaNarudzbine)
                   .WithMany()
                   .HasForeignKey(s => s.StavkaNarudzbineId);   // Restrict

            // Snimak proizvoda: faktura se ne menja ako se proizvod kasnije preimenuje
            builder.Property(s => s.NazivProizvoda).IsRequired().HasMaxLength(200);
            builder.Property(s => s.SifraProizvoda).IsRequired().HasMaxLength(50);
            builder.Property(s => s.PdvStopa).HasPrecision(5, 2);
            // ProizvodId je samo broj za izvestaje (nema navigaciju) -> nema FK.

            builder.HasIndex(s => s.ProizvodId);   // izvestaji "prodato po proizvodu"
        }
    }
}
