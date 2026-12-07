using LogiFlow.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Sales
{
    public class KlijentConfiguration : IEntityTypeConfiguration<Klijent>
    {
        public void Configure(EntityTypeBuilder<Klijent> builder)
        {
            builder.HasKey(k => k.Id);

            // 1:1 - jedan nalog (Korisnik) je najvise jedan klijent. Restrict
            builder.HasOne(k => k.Korisnik)
                   .WithOne()
                   .HasForeignKey<Klijent>(k => k.KorisnikId);
            builder.HasIndex(k => k.KorisnikId).IsUnique();

            builder.Property(k => k.Naziv).IsRequired().HasMaxLength(200);
            builder.Property(k => k.Pib).HasMaxLength(20);
            builder.Property(k => k.MaticniBroj).HasMaxLength(20);
            builder.Property(k => k.KontaktTelefon).HasMaxLength(30);
            builder.Property(k => k.Napomena).HasMaxLength(500);

            // Adrese se deaktiviraju (IsActive), ne brisu -> Restrict
            builder.HasMany(k => k.Adrese)
                   .WithOne(a => a.Klijent)
                   .HasForeignKey(a => a.KlijentId);

            builder.Navigation(k => k.Adrese).HasField("_adrese");
        }
    }
}
