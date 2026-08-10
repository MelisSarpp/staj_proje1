using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFteknikservis;

namespace Postgresql_EF_TeknikServisTakipSistemi.Entity
{
    public class Parca
    {
        [Key]
        public int Id { get; set; }
        public string Ad { get; set; }
        public int Stok { get; set; }
        public decimal AlisFiyati { get; set; }
        public decimal SatisFiyati { get; set; }

        public virtual ICollection<ParcaKullanimi> ParcaKullanimlari { get; set; }
    }
}
