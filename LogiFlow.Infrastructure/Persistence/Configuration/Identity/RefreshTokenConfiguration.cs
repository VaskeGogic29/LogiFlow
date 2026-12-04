using LogiFlow.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Identity
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(rt => rt.Id);

            builder.HasOne(rt => rt.Korisnik)
                   .WithMany()                          // Korisnik nema kolekciju tokena
                   .HasForeignKey(rt => rt.KorisnikId); // Restrict

            // Cuva se samo hash (SHA-256 = 64 hex znaka), 128 ostavlja rezervu
            builder.Property(rt => rt.TokenHash).IsRequired().HasMaxLength(128);
            builder.HasIndex(rt => rt.TokenHash).IsUnique();   // pretraga pri /refresh + jedinstvenost

            builder.Property(rt => rt.ZamenjenTokenHash).HasMaxLength(128);
        }
    }
}
