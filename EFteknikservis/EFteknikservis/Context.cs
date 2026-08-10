using System.Data.Entity;
using Postgresql_EF_TeknikServisTakipSistemi.Entity;

namespace Postgresql_EF_TeknikServisTakipSistemi
{
    public class Context : DbContext
    {
        public Context() : base("name=Context")
        {
        }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Cihaz> Cihazlar { get; set; }
        public DbSet<ServisKaydi> ServisKayitlari { get; set; }
        public DbSet<ParcaKullanimi> ParcaKullanimlari { get; set; }
        public DbSet<Log> Loglar { get; set; }
        public DbSet<Ariza> Arizalar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Parca> Parcalar { get; set; }
        public DbSet<Fatura> Faturalar { get; set; }
        public DbSet<Personel> Personeller { get; set; }
    }
}