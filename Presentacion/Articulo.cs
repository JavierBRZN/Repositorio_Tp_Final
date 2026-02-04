using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentacion
{
    public class Articulo
    {
        public string Codigo { get; set; }                 
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Idmarca { get; set; }
        public int Idcategoria { get; set; }
        public string ImagenUrl { get; set; }
        public decimal Precio { get; set; }
    }
}
