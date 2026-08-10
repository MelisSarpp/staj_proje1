using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFteknikservis;

namespace Postgresql_EF_TeknikServisTakipSistemi.Entity
{
    public class Personel
    {
        [Key]
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Gorev { get; set; }
        public string Rol { get; set; }  // Admin, Teknisyen

        public virtual ICollection<ServisKaydi> ServisKayitlari { get; set; }
    }
}
