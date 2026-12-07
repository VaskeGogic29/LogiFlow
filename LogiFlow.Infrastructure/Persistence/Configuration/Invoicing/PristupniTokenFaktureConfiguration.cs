using LogiFlow.Domain.Entities.Invoicing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Invoicing
{
    public class PristupniTokenFaktureConfiguration : IEntityTypeConfiguration<PristupniTokenFakture>
    {
        public void Configure(EntityTypeBuilder<PristupniTokenFakture> builder)
        {
            builder.HasKey(t => t.Id);

            // QR sadrzi token; u bazi samo njegov hash
            builder.Property(t => t.TokenHash).IsRequired().HasMaxLength(128);
            builder.HasIndex(t => t.TokenHash).IsUnique();   // pretraga pri skeniranju QR-a
        }
    }
}
