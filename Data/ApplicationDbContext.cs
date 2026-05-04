using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FleetApp1.Models; // Tu może zostać FleetApp.Models, jeśli tak masz w modelach, 
                       // ALE jeśli w modelach też zmieniałeś namespace, wpisz FleetApp1.Models

namespace FleetApp1.Data // <--- TU BYŁ GŁÓWNY BŁĄD. Musi być FleetApp1
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Firma> Firmy { get; set; }
        public DbSet<Pojazd> Pojazdy { get; set; }

        public DbSet<Przeglad> Przeglady { get; set; }
        
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Pojazd>()
                .HasOne(p => p.Firma)
                .WithMany(f => f.Pojazdy)
                .HasForeignKey(p => p.FirmaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}