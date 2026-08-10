using System.Data.Entity;
using Postgresql_EF_TeknikServisTakipSistemi.Entity;

namespace Postgresql_EF_TeknikServisTakipSistemi
{
    public class Context : DbContext
    {
        public Context() : base("name=PostgreSqlConnection")
        {
        }

        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Cihaz> Cihazlar { get; set; }
        public DbSet<ServisKaydi> ServisKayitlari { get; set; }
        public DbSet<ParcaKullanimi> ParcaKullanimlari { get; set; }
        public DbSet<Log> Loglar { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Musteri → Cihaz (1 - Çok)
            modelBuilder.Entity<Cihaz>()// 'Cihaz' tablosunun yapılandırmasına başlar.
                .HasRequired(c => c.Musteri)// Her 'Cihaz'ın bir 'Musteri' (müşteri) kaydı olmak zorunda olduğunu belirtir.
                .WithMany(m => m.Cihazlar)// Bir 'Musteri'nin birden çok 'Cihaz'ı olabileceğini belirtir (1-Çok ilişkisi).
                .HasForeignKey(c => c.MusteriId)// 'Cihaz' tablosundaki 'MusteriId' alanının yabancı anahtar olduğunu belirtir.
                .WillCascadeOnDelete(false);// Müşteri silinse bile ona bağlı cihazların otomatik silinmeyeceğini belirtir.

            // Cihaz → ServisKaydi (1 - Çok)
            modelBuilder.Entity<ServisKaydi>()
                .HasRequired(s => s.Cihaz)
                .WithMany(c => c.ServisKayitlari)
                .HasForeignKey(s => s.CihazId)
                .WillCascadeOnDelete(false);

            // ServisKaydi → ParcaKullanimi (1 - Çok)
            modelBuilder.Entity<ParcaKullanimi>()
                .HasRequired(p => p.ServisKaydi)
                .WithMany(s => s.ParcaKullanimlari)
                .HasForeignKey(p => p.ServisKaydiId)
                .WillCascadeOnDelete(false);

            // ServisKaydi → Ariza (1 - Çok)
            modelBuilder.Entity<Ariza>()
                .HasRequired(a => a.ServisKaydi)
                .WithMany(s => s.Arizalar)
                .HasForeignKey(a => a.ServisKaydiId)
                .WillCascadeOnDelete(false);

            // ServisKaydi → Personel (N - 1)
            modelBuilder.Entity<ServisKaydi>()
                .HasRequired(s => s.Personel)
                .WithMany(p => p.ServisKayitlari)
                .HasForeignKey(s => s.PersonelId)
                .WillCascadeOnDelete(false);

            // ParcaKullanimi → Parca (N - 1)
            modelBuilder.Entity<ParcaKullanimi>()
                .HasRequired(pk => pk.Parca)
                .WithMany(p => p.ParcaKullanimlari)
                .HasForeignKey(pk => pk.ParcaId)
                .WillCascadeOnDelete(false);

            // ServisKaydi → Fatura (1 - 1)
            modelBuilder.Entity<Fatura>()
                .HasRequired(f => f.ServisKaydi)
                .WithOptional(s => s.Fatura)
                .WillCascadeOnDelete(false);

            // Log → Kullanici (N - 1)
            modelBuilder.Entity<Log>()
                .HasRequired(l => l.Kullanici)
                .WithMany(k => k.Loglar)
                .HasForeignKey(l => l.KullaniciId)
                .WillCascadeOnDelete(false);
        }
    }
}