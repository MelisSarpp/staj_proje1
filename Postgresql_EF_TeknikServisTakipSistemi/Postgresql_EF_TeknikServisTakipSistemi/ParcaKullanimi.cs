using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postgresql_EF_TeknikServisTakipSistemi.Entity
{
    public class ParcaKullanimi
    {
        [Key]
        public int Id { get; set; }

        public int ServisKaydiId { get; set; }
        public virtual ServisKaydi ServisKaydi { get; set; }

        public int ParcaId { get; set; }
        public virtual Parca Parca { get; set; }

        public int Miktar { get; set; }
    }
}
