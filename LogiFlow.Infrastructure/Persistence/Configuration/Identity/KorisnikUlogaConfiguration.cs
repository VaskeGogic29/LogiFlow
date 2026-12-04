using LogiFlow.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Identity
{
    public class KorisnikUlogaConfiguration : IEntityTypeConfiguration<KorisnikUloga>
    {
        public void Configure(EntityTypeBuilder<KorisnikUloga> builder)
        {
            builder.HasKey(ku => ku.Id);

            // Veza ka Korisniku je podesena u KorisnikConfiguration (jedno mesto za jednu vezu)
            builder.HasOne(ku => ku.Uloga)
                   .WithMany()                       // Uloga nema inverznu kolekciju
                   .HasForeignKey(ku => ku.UlogaId); // Restrict: uloga koja je dodeljena ne moze se obrisati

            builder.HasIndex(ku => new { ku.KorisnikId, ku.UlogaId }).IsUnique();
        }
    }
}
