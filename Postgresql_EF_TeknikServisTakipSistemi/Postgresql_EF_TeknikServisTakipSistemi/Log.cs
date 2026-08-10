using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postgresql_EF_TeknikServisTakipSistemi.Entity
{
    public class Log
    {
        [Key]
        public int Id { get; set; }

        public int KullaniciId { get; set; }
        public virtual Kullanici Kullanici { get; set; }

        public string Islem { get; set; }
        public string Aciklama { get; set; }
        public DateTime Tarih { get; set; }
    }

}
