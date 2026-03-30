using System;
using System.Collections.Generic;
using System.Text;

namespace AppPrecisionTech.Models
{
    public class RegistroProducao
    {
        public int id {get; set; }
        public int maquina_id { get; set; }
        public int pecas_boas { get; set; }
        public int pecas_defeituosas { get; set; }
        public string status { get; set; }

        
    }
}
