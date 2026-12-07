using LogiFlow.Domain.Entities.Sales;
using LogiFlow.Infrastructure.Persistence.Configuration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Sales
{
    public class NarudzbinaConfiguration : IEntityTypeConfiguration<Narudzbina>
    {
        public void Configure(EntityTypeBuilder<Narudzbina> builder)
        {
            builder.HasKey(n => n.Id);

            builder.Property(n => n.BrojNarudzbine).IsRequired().HasMaxLength(30);
            builder.HasIndex(n => n.BrojNarudzbine).IsUnique();

            builder.Property(n => n.NapomenaKlijenta).HasMaxLength(1000);
            builder.Property(n => n.RazlogOtkazivanja).HasMaxLength(500);
            // UkupnoBezPdv, UkupanPdv, UkupnoSaPdv: (18,2) iz konvencije

            // Optimisticka konkurentnost: SQL Server sam menja vrednost pri svakom UPDATE
            builder.Property(n => n.RowVersion).IsRowVersion();

            // Restrict: klijent i adresa sa narudzbinama se ne mogu obrisati
            builder.HasOne(n => n.Klijent)
                   .WithMany()
                   .HasForeignKey(n => n.KlijentId);

            builder.HasOne(n => n.AdresaIsporuke)
                   .WithMany()
                   .HasForeignKey(n => n.AdresaIsporukeId);

            // Snimak adrese u trenutku kreiranja/potvrde (owned type -> kolone u tabeli Narudzbine)
            builder.OwnsOne(n => n.SnimakAdrese, s => AdresaSnimakMapping.Mapiraj(s));
            builder.Navigation(n => n.SnimakAdrese).IsRequired();

            // Deo agregata: domen brise stavku iz kolekcije dok je narudzbina Kreirana -> Cascade
            builder.HasMany(n => n.Stavke)
                   .WithOne(s => s.Narudzbina)
                   .HasForeignKey(s => s.NarudzbinaId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(n => n.Stavke).HasField("_stavke");

            //da lakse indeksira klijenta, pa onda po statusu
            builder.HasIndex(n => new { n.KlijentId, n.Status });


            //indeksira samo po statusu
            builder.HasIndex(n => n.Status);
        }
    }
}
