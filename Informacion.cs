using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    public class Informacion
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Cantidad_prestamo { get; set; }
        public string Estado { get; set; } // Estado: disponible - no disponible 
    }

}