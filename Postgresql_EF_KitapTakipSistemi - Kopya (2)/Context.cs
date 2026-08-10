using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Postgresql_EF_KitapTakipSistemi
{
    public class Context: DbContext//Senin C#’ta yazdığın DbContext sınıfının adı
    {
      public Context() : base("name = KutuphaneDB")//App.config dosyandaki veritabanı bağlantı adı
        {
           
        }

        // Tablolar
        public DbSet<Kitap> Kitaplar { get; set; }
        public DbSet<Üye> Uyeler { get; set; }
        public DbSet<Ödünc> Oduncler { get; set; }
    }
}
