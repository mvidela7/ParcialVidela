using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ED_Pacial1Videla
{
    internal class Nodo
    {
        // propiedades de la clase
        public char Delimitador { get; set; }
        public Nodo Anterior { get; set; }

        public Nodo() // constructor
        {
            Delimitador = ' ';
            Anterior = null;
        }
    }
}
