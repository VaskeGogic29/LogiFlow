using LogiFlow.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Catalog
{
    public class IstorijaCeneConfiguration : IEntityTypeConfiguration<IstorijaCene>
    {
        public void Configure(EntityTypeBuilder<IstorijaCene> builder)
        {
            builder.HasKey(ic => ic.Id);

            // Cena: (18,2) iz konvencije. Veza ka Proizvodu je u ProizvodConfiguration
            // PromenioKorisnikId je samo broj (kao audit polja), bez FK ka Korisniku

            // Brz pregled istorije proizvoda hronoloski
            builder.HasIndex(ic => new { ic.ProizvodId, ic.VaziOd });
        }
    }
}
