using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postgresql_EF_KitapTakipSistemi
{
    public class Ödünc
    {
        [Key]
        public int OduncId { get; set; }           
        public int KitapId { get; set; }           // Kitap FK
        public int UyeTC { get; set; }         // Üye FK
        public DateTime OduncTarihi { get; set; }    // Ödünç verme tarihi
        public DateTime IadeTarihi { get; set; } // İade tarihi, null ise iade edilmemiş
        

        // Navigation properties ekle
        public virtual Üye Uye { get; set; }
        public virtual Kitap Kitap { get; set; }
        


    }
}
