using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFteknikservis;

namespace Postgresql_EF_TeknikServisTakipSistemi.Entity
{
    public class Ariza
    {
        [Key]
        public int Id { get; set; }
        public string Aciklama { get; set; }
        public DateTime KayitTarihi { get; set; }
        public string Durum { get; set; }

        public int CihazId { get; set; }
        public virtual Cihaz Cihaz { get; set; }

        public virtual ICollection<ServisKaydi> ServisKayitlari { get; set; }
        public virtual Fatura Fatura { get; set; }
        public int ServisKaydiId { get; set; } // foreign key

        public virtual ServisKaydi ServisKaydi { get; set; } // navigation property
    }
}
