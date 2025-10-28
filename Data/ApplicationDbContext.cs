using Microsoft.EntityFrameworkCore;
using TurgutOzalPCTakip.Models;

namespace TurgutOzalPCTakip.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bilgisayar> Bilgisayarlar { get; set; }
        public DbSet<BilgisayarGecmis> BilgisayarGecmisleri { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // İlk kullanıcıyı ekle (Kullanıcı adı: admin, Şifre: admin123)
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici
                {
                    Id = 1,
                    KullaniciAdi = "admin",
                    Sifre = "admin123",
                    AdSoyad = "Sistem Yöneticisi"
                }
            );
        }
    }
}