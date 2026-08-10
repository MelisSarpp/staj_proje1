using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postgresql_EF_KitapTakipSistemi
{
    public class Üye
    {
        [Key]
        public int UyeTC { get; set; }         
        public string AdSoyad { get; set; }          
        public string Email { get; set; }         
    }
}
