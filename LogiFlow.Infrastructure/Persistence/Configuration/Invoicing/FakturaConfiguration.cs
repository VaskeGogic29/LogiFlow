using LogiFlow.Domain.Entities.Invoicing;
using LogiFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Invoicing
{
    public class FakturaConfiguration : IEntityTypeConfiguration<Faktura>
    {
        public void Configure(EntityTypeBuilder<Faktura> builder)
        {
            builder.HasKey(f => f.Id);

            builder.Property(f => f.BrojFakture).IsRequired().HasMaxLength(30);   // npr. IF26-000456
            builder.HasIndex(f => f.BrojFakture).IsUnique();

            builder.Property(f => f.Valuta).IsRequired().HasMaxLength(3);
            builder.Property(f => f.RazlogStorniranja).HasMaxLength(500);
            builder.Property(f => f.PdfPutanja).HasMaxLength(500);
            builder.Property(f => f.PdfHash).HasMaxLength(128);                   // SHA-256 = 64 hex
            // Ukupno*: (18,2) iz konvencije. DatumPrometa/RokPlacanja (DateOnly) -> kolona tipa date

            // 1:0..1 - jedna narudžbina ima najviše jednu fakturu. Restrict
            builder.HasOne(f => f.Narudzbina)
                   .WithOne()
                   .HasForeignKey<Faktura>(f => f.NarudzbinaId);
            builder.HasIndex(f => f.NarudzbinaId).IsUnique();

            builder.HasOne(f => f.Klijent)
                   .WithMany()
                   .HasForeignKey(f => f.KlijentId);                             // Restrict

            // Snimci kupca i prodavca u trenutku izdavanja (owned) -> kolone Kupac_*, Prodavac_*.
            builder.OwnsOne(f => f.Kupac, s => MapirajSubjekt(s));
            builder.OwnsOne(f => f.Prodavac, s => MapirajSubjekt(s));
            builder.Navigation(f => f.Kupac).IsRequired();
            builder.Navigation(f => f.Prodavac).IsRequired();

            // stavke i tokeni se nikad ne brisu -> Restrict (bez OnDelete)
            builder.HasMany(f => f.Stavke)
                   .WithOne(s => s.Faktura)
                   .HasForeignKey(s => s.FakturaId);

            builder.HasMany(f => f.PristupniTokeni)
                   .WithOne(t => t.Faktura)
                   .HasForeignKey(t => t.FakturaId);

            builder.Navigation(f => f.Stavke).HasField("_stavke");
            builder.Navigation(f => f.PristupniTokeni).HasField("_pristupniTokeni");
        }


        //koristi ga samo faktura zato nije u common
        private static void MapirajSubjekt(OwnedNavigationBuilder<Faktura, SubjektSnimak> s)
        {
            s.Property(x => x.Naziv).IsRequired().HasMaxLength(200);
            s.Property(x => x.Pib).HasMaxLength(20);
            s.Property(x => x.MaticniBroj).HasMaxLength(20);
            s.Property(x => x.Ulica).IsRequired().HasMaxLength(200);
            s.Property(x => x.Broj).IsRequired().HasMaxLength(20);
            s.Property(x => x.Grad).IsRequired().HasMaxLength(100);
            s.Property(x => x.PostanskiBroj).IsRequired().HasMaxLength(10);
        }
    }
}
