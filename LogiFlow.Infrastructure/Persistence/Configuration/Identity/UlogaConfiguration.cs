using LogiFlow.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Identity
{
    public class UlogaConfiguration : IEntityTypeConfiguration<Uloga>
    {
        public void Configure(EntityTypeBuilder<Uloga> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Naziv).IsRequired().HasMaxLength(50);
            builder.HasIndex(u => u.Naziv).IsUnique();

            builder.Property(u => u.Opis).HasMaxLength(250);
        }
    }
}
