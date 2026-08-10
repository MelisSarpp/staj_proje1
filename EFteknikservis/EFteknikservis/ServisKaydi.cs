using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFteknikservis;

namespace Postgresql_EF_TeknikServisTakipSistemi.Entity
{
    public class ServisKaydi
    {
        [Key]
        public int Id { get; set; }
        public int ArizaId { get; set; }
        public virtual Ariza Ariza { get; set; }

        public int PersonelId { get; set; }
        public virtual Personel Personel { get; set; }

        public string YapilanIslem { get; set; }
        public DateTime Tarih { get; set; }

        public int CihazId { get; set; }  // Foreign Key

        public virtual Cihaz Cihaz { get; set; }  // Navigasyon Property
        public virtual Fatura Fatura { get; set; }
        public virtual ICollection<ParcaKullanimi> ParcaKullanimlari { get; set; }
        public virtual ICollection<Ariza> Arizalar { get; set; }
    }
}
