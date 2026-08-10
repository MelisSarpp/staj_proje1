using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFteknikservis;

namespace Postgresql_EF_TeknikServisTakipSistemi.Entity
{
    public class Cihaz
    {
        [Key]
        public int Id { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public string SeriNo { get; set; }

        public int MusteriId { get; set; }
        public virtual Musteri Musteri { get; set; }

        public virtual ICollection<Ariza> Arizalar { get; set; }
        public virtual ICollection<ServisKaydi> ServisKayitlari { get; set; }

    }
}
