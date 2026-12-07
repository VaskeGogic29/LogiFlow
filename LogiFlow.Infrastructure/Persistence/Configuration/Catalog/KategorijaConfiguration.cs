using LogiFlow.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Catalog
{
    public class KategorijaConfiguration : IEntityTypeConfiguration<Kategorija>
    {
        public void Configure(EntityTypeBuilder<Kategorija> builder)
        {
            builder.HasKey(k => k.Id);

            builder.Property(k => k.Naziv).IsRequired().HasMaxLength(100);
            builder.Property(k => k.Opis).HasMaxLength(500);

            // Samoreferencirajuca veza: kategorija -> nadkategorija (stablo), Restrict
            builder.HasOne(k => k.Nadkategorija)
                   .WithMany()
                   .HasForeignKey(k => k.NadkategorijaId);

            // Isti naziv sme da postoji pod razlicitim roditeljima, ali ne dvaput pod istim
            // HasFilter(null): ukida automatski filter "IS NOT NULL", da vazi i za glavne kategorije
            builder.HasIndex(k => new { k.NadkategorijaId, k.Naziv })
                   .IsUnique()
                   .HasFilter(null);
        }
    }
}
