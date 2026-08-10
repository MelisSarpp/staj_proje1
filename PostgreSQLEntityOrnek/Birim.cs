using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostgreSQLEntityOrnek
{
    public class Birim
    {
        [Key] //C#’ta [Key] attribute'u, Entity Framework (EF) kullanılırken bir sınıftaki hangi özelliğin
              //birincil anahtar (primary key) olduğunu belirtmek için kullanılır.
        public int birimid { get; set; }
        public string birimad { get; set; }
    }
}
