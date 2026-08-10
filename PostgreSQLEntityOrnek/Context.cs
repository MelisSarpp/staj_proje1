using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostgreSQLEntityOrnek
{
     public class Context: DbContext//DbContext, Entity Framework’ün veritabanı ile uygulama arasında bağlantıyı kurduğu temel sınıftır.
    {
        public Context():base ("Name=Context")//Bu satır, Entity Framework'e hangi veritabanına bağlanacağını söyler.
        //base(...), Entity Framework'ün temel sınıfı olan DbContext'e bir bağlantı bilgisi (connection string) verir.
        {
            // buraya constructor metotdaki yapılandırma işlemlerini yani 
            //veritabanı bağlantısı dışında Entity Framework’ün nasıl davranacağını
            //belirleyen ayarları da ekleyebilirsin.
            //***Context sınıfı, DbContext sınıfından türetilerek oluşturulmuş ve proje içinde tanımlanan Personel ve Birim sınıfları
            //bu context’e eklenerek EF tarafından veritabanında karşılık gelen tablolar oluşturulmuştur.
        }
        public DbSet<Birim>Birims { get; set; }// sonuna s alarak isim verdim sınıflara bu isimler veri tabanına yansıcak olan tablo isimleridir.
                                               // Birim ve Personel sınıflarımız s takısı almış halleri ise veritabanına yansımış 
        public DbSet<Personel> Personels { get; set; }
    }
}
