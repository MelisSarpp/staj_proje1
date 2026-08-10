using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postgresql_EF_TeknikServisTakipSistemi.Entity
{
    public class Fatura
    {
        [Key]
        public int Id { get; set; }
        public int ArizaId { get; set; }
        public virtual Ariza Ariza { get; set; }

        public decimal ToplamTutar { get; set; }
        public DateTime Tarih { get; set; }
        public int ServisKaydiId { get; set; }

        [ForeignKey("ServisKaydi")]
        public virtual ServisKaydi ServisKaydi { get; set; }
    }
}
