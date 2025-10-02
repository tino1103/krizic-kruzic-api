using Microsoft.EntityFrameworkCore;
using KrizicKruzicApi.Models;

namespace KrizicKruzicApi.Data
{
    public class AplikacijaKontekst : DbContext
    {
        public AplikacijaKontekst(DbContextOptions<AplikacijaKontekst> opcije) : base(opcije) { }

        public DbSet<Korisnik> Korisnici { get; set; }
        public DbSet<Igra> Igre { get; set; }
        public DbSet<Potez> Potezi { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Igra>()
                .HasOne(i => i.PrviIgrac)
                .WithMany(k => k.IgreKaoPrvi)
                .HasForeignKey(i => i.PrviIgracId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Igra>()
                .HasOne(i => i.DrugiIgrac)
                .WithMany(k => k.IgreKaoDrugi)
                .HasForeignKey(i => i.DrugiIgracId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Igra>()
                .HasOne(i => i.Pobjednik)
                .WithMany()
                .HasForeignKey(i => i.PobjednikId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
