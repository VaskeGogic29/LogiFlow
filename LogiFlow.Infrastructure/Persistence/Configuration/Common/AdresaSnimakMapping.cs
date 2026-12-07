using LogiFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiFlow.Infrastructure.Persistence.Configuration.Common
{
    //owned type koji se koristi za Narudzbinu, Isporuku i Nalepnicu
    public static class AdresaSnimakMapping
    {
        public static void Mapiraj<TOwner>(OwnedNavigationBuilder<TOwner, AdresaSnimak> snimak)
            where TOwner : class
        {
            snimak.Property(a => a.Naziv).HasMaxLength(100);
            snimak.Property(a => a.Ulica).IsRequired().HasMaxLength(200);
            snimak.Property(a => a.Broj).IsRequired().HasMaxLength(20);
            snimak.Property(a => a.Grad).IsRequired().HasMaxLength(100);
            snimak.Property(a => a.PostanskiBroj).IsRequired().HasMaxLength(10);
            snimak.Property(a => a.Napomena).HasMaxLength(500);
        }
    }
}
