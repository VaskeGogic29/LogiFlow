using LogiFlow.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Identity
{
    public class OvlascenjeConfiguration : IEntityTypeConfiguration<Ovlascenje>
    {
        public void Configure(EntityTypeBuilder<Ovlascenje> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Kod).IsRequired().HasMaxLength(100);   // npr. "faktura.storniraj"
            builder.HasIndex(o => o.Kod).IsUnique();                        // kod je kljuc za policy/claim

            builder.Property(o => o.Grupa).IsRequired().HasMaxLength(50);
            builder.Property(o => o.Opis).HasMaxLength(250);
        }
    }
}
