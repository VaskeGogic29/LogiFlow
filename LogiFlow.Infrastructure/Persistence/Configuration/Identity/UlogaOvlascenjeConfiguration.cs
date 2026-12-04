using LogiFlow.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Identity
{
    public class UlogaOvlascenjeConfiguration : IEntityTypeConfiguration<UlogaOvlascenje>
    {
        public void Configure(EntityTypeBuilder<UlogaOvlascenje> builder)
        {
            builder.HasKey(uo => uo.Id);

            // Samostalna vezna tabela obe veze ka sifarnicima -> Restrict.
            builder.HasOne(uo => uo.Uloga)
                   .WithMany()
                   .HasForeignKey(uo => uo.UlogaId);

            builder.HasOne(uo => uo.Ovlascenje)
                   .WithMany()
                   .HasForeignKey(uo => uo.OvlascenjeId);

            // Uloga ne moze dvaput imati isto podrazumevano ovlascenje
            builder.HasIndex(uo => new { uo.UlogaId, uo.OvlascenjeId }).IsUnique();
        }
    }
}
