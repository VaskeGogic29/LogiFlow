using LogiFlow.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Identity
{
    public class KorisnikOvlascenjeConfiguration : IEntityTypeConfiguration<KorisnikOvlascenje>
    {
        public void Configure(EntityTypeBuilder<KorisnikOvlascenje> builder)
        {
            builder.HasKey(ko => ko.Id);

            builder.HasOne(ko => ko.Ovlascenje)
                   .WithMany()
                   .HasForeignKey(ko => ko.OvlascenjeId);   // Restrict

            // Nije unique: isti par se ponavlja kroz istoriju (opozvano, pa ponovo dodeljeno)
            // "Najvise jedno vazece" proverava domen (DodeliOvlascenje), jer zavisi i od VaziDo
            builder.HasIndex(ko => new { ko.KorisnikId, ko.OvlascenjeId });
        }
    }

}
