using LogiFlow.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Identity
{
    public class KorisnikConfiguration : IEntityTypeConfiguration<Korisnik>
    {
        public void Configure(EntityTypeBuilder<Korisnik> builder)
        {
            builder.HasKey(k => k.Id);

            builder.Property(k => k.Email).IsRequired().HasMaxLength(256);
            builder.HasIndex(k => k.Email).IsUnique();

            builder.Property(k => k.KorisnickoIme).HasMaxLength(50);
            builder.HasIndex(k => k.KorisnickoIme)
                   .IsUnique()
                   .HasFilter("[KorisnickoIme] IS NOT NULL");   // vise korisnika sme da nema korisnicko ime

            builder.Property(k => k.PasswordHash).IsRequired().HasMaxLength(500);
            builder.Property(k => k.Ime).IsRequired().HasMaxLength(100);
            builder.Property(k => k.Prezime).IsRequired().HasMaxLength(100);
            builder.Property(k => k.Telefon).HasMaxLength(30);
            builder.Property(k => k.SecurityStamp).IsRequired().HasMaxLength(64);

            // Delovi agregata (konceptualne klase), brisu se kad ih domen izbaci iz kolekcije (UkloniUlogu)Cascade
            builder.HasMany(k => k.Uloge)
                   .WithOne(ku => ku.Korisnik)
                   .HasForeignKey(ku => ku.KorisnikId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Ovlascenja se opozivaju (OpozvanoU), ne brisu -> Restrict (iz DbContext petlje)
            builder.HasMany(k => k.DodatnaOvlascenja)
                   .WithOne(ko => ko.Korisnik)
                   .HasForeignKey(ko => ko.KorisnikId);

            // EF puni privatne liste, javni properti samo upucuje na tu listu
            builder.Navigation(k => k.Uloge).HasField("_uloge");
            builder.Navigation(k => k.DodatnaOvlascenja).HasField("_dodatnaOvlascenja");
        }
    }
}
