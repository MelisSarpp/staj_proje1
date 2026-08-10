using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postgresql_EF_KitapTakipSistemi
{
    public class Kitap
    {
        [Key]
        public int KitapId { get; set; }
        public string KitapAdi { get; set; }
        public string YazarAdi { get; set; }
        
        public int StokAdedi {  get; set; }

        

    }
}
