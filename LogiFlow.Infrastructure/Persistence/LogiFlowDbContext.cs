using LogiFlow.Application.Abstractions;
using LogiFlow.Domain.Entities.Catalog;
using LogiFlow.Domain.Entities.Common;
using LogiFlow.Domain.Entities.Identity;
using LogiFlow.Domain.Entities.Invoicing;
using LogiFlow.Domain.Entities.Packing;
using LogiFlow.Domain.Entities.Sales;
using LogiFlow.Domain.Entities.Sistem;
using LogiFlow.Domain.Entities.Transport;
using LogiFlow.Domain.Enums;
using LogiFlow.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace LogiFlow.Infrastructure.Persistence
{
    public class LogiFlowDbContext : DbContext
    {
        // Istorijski podaci, nikad se fizicki ne brisu
        private static readonly HashSet<Type> ZabranjenoBrisanje =
        [
            typeof(Narudzbina), typeof(Faktura), typeof(StavkaFakture),
            typeof(PristupniTokenFakture), typeof(Tura), typeof(IstorijaCene),
            typeof(IstorijaStatusa), typeof(AuditLog)
        ];

        private readonly ICurrentUserService _currentUser;
        private readonly IDateTimeProvider _dateTime;

        public LogiFlowDbContext(DbContextOptions<LogiFlowDbContext> options,
                                 ICurrentUserService currentUser,
                                 IDateTimeProvider dateTime) : base(options)
        {
            _currentUser = currentUser;
            _dateTime = dateTime;
        }

        // Identity
        public DbSet<Korisnik> Korisnici => Set<Korisnik>();
        public DbSet<KorisnikUloga> KorisnikUloge => Set<KorisnikUloga>();
        public DbSet<KorisnikOvlascenje> KorisnikOvlascenja => Set<KorisnikOvlascenje>();
        public DbSet<Uloga> Uloge => Set<Uloga>();
        public DbSet<Ovlascenje> Ovlascenja => Set<Ovlascenje>();
        public DbSet<UlogaOvlascenje> UlogaOvlascenja => Set<UlogaOvlascenje>();
        public DbSet<RefreshToken> RefreshTokeni => Set<RefreshToken>();

        // Catalog
        public DbSet<Kategorija> Kategorije => Set<Kategorija>();
        public DbSet<Proizvod> Proizvodi => Set<Proizvod>();
        public DbSet<IstorijaCene> IstorijaCena => Set<IstorijaCene>();

        // Sales
        public DbSet<Klijent> Klijenti => Set<Klijent>();
        public DbSet<Adresa> Adrese => Set<Adresa>();
        public DbSet<Narudzbina> Narudzbine => Set<Narudzbina>();
        public DbSet<StavkaNarudzbine> StavkeNarudzbine => Set<StavkaNarudzbine>();

        // Invoicing
        public DbSet<Faktura> Fakture => Set<Faktura>();
        public DbSet<StavkaFakture> StavkeFakture => Set<StavkaFakture>();
        public DbSet<PristupniTokenFakture> PristupniTokeniFakture => Set<PristupniTokenFakture>();

        // Packing
        public DbSet<Paket> Paketi => Set<Paket>();
        public DbSet<StavkaPaketa> StavkePaketa => Set<StavkaPaketa>();
        public DbSet<Nalepnica> Nalepnice => Set<Nalepnica>();

        // Transport
        public DbSet<Zona> Zone => Set<Zona>();
        public DbSet<Vozilo> Vozila => Set<Vozilo>();
        public DbSet<Vozac> Vozaci => Set<Vozac>();
        public DbSet<ZaduzenjeVozila> ZaduzenjaVozila => Set<ZaduzenjeVozila>();
        public DbSet<Tura> Ture => Set<Tura>();
        public DbSet<Isporuka> Isporuke => Set<Isporuka>();

        // Sistem
        public DbSet<IstorijaStatusa> IstorijaStatusa => Set<IstorijaStatusa>();
        public DbSet<SistemskoPodesavanje> SistemskaPodesavanja => Set<SistemskoPodesavanje>();
        public DbSet<AuditLog> AuditLogovi => Set<AuditLog>();
        public DbSet<IdempotencyZapis> IdempotencyZapisi => Set<IdempotencyZapis>();

        protected override void ConfigureConventions(ModelConfigurationBuilder builder)
        {
            // Podrazumevano za novac; PdvStopa (5,2) i tezine (10,3) se preklapaju u konfiguracijama.
            builder.Properties<decimal>().HavePrecision(18, 2);

            // Enumi kao tekst: citljivo u bazi i otporno na promenu brojeva u enumu
            builder.Properties<TipKlijenta>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<JedinicaMere>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<StatusNarudzbine>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<StatusFakture>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<StatusPaketa>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<NamenaTokena>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<StatusTure>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<StatusIsporuke>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<RazlogNeuspehaIsporuke>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<TipEntitetaIstorije>().HaveConversion<string>().HaveMaxLength(30);
            builder.Properties<TipPodesavanja>().HaveConversion<string>().HaveMaxLength(30);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Ucitava sve IEntityTypeConfiguration<T> klase iz ovog projekta
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LogiFlowDbContext).Assembly);

            // Svaki FK je Restrict, osim onih kojima je u konfiguraciji izricito
            // zadato OnDelete(...) (Cascade samo koren agregata -> delovi).
            var foreignKeys = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership)
                .Cast<IConventionForeignKey>()
                .Where(fk => fk.GetDeleteBehaviorConfigurationSource() != ConfigurationSource.Explicit);

            foreach (var fk in foreignKeys)
                fk.SetDeleteBehavior(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ZastitiIstorijskePodatke();
            PopuniAuditPolja();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        //asinhroni save
        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
                                                   CancellationToken cancellationToken = default)
        {
            ZastitiIstorijskePodatke();
            PopuniAuditPolja();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ZastitiIstorijskePodatke()
        {
            foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Deleted))
            {
                var tip = entry.Metadata.ClrType;

                if (ZabranjenoBrisanje.Contains(tip))
                    throw new DomainException(
                        $"Brisanje '{tip.Name}' nije dozvoljeno; koristi otkazivanje ili storno.");

                // Isporuka se brise samo kao nacrt stanice (Tura.UkloniIsporuku dok je Planirana)
                if (entry.Entity is Isporuka &&
                    entry.OriginalValues.GetValue<StatusIsporuke>(nameof(Isporuka.Status)) != StatusIsporuke.Planirana)
                    throw new DomainException("Isporuka sa istorijom se ne može obrisati.");
            }
        }

        private void PopuniAuditPolja()
        {
            var sada = _dateTime.UtcNow;
            var korisnikId = _currentUser.KorisnikId;

            foreach (var entry in ChangeTracker.Entries<IAuditable>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = sada;
                        entry.Entity.CreatedBy = korisnikId;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = sada;
                        entry.Entity.UpdatedBy = korisnikId;
                        // Podaci o kreiranju se nikad ne prepisuju pri izmeni
                        entry.Property(nameof(IAuditable.CreatedAt)).IsModified = false;
                        entry.Property(nameof(IAuditable.CreatedBy)).IsModified = false;
                        break;
                }
            }
        }
    }
}
