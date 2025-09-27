using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ED_Pacial1Videla
{
    internal class Pila
    {
        // Propiedades de la clase Pila
        public Nodo Primero { get; set; } // apuntador al primer nodo de la pila (base)
        public Nodo Ultimo { get; set; } // apuntador al último nodo de la pila (tope)

        public Pila() // constructor
        {
            Primero = null; // ambos apuntadores en nulo indican Pila vacía
            Ultimo = null;
        }

        // Métodos públicos de la clase Pila
        public void Agregar(Nodo nodo) // agrega un nuevo nodo al tope de la pila (modifica al apuntador Ultimo)
        {
            if (Primero == null && Ultimo == null) // si la pila está vacía
            {
                Primero = nodo; // el nodo nuevo se asigna a ambos apuntadores
                Ultimo = nodo;
            }
            else // si la Pila ya tiene nodos, el nodo nuevo se enlaza al último y se convierte en el nuevo último
            {
                nodo.Anterior = Ultimo;
                Ultimo = nodo;
            }
        }

        public Nodo Eliminar() // saca de la pila el nodo ubicado en el tope de la Pila (el último)
        {
            Nodo nodo = Ultimo;
            if (Ultimo != null) // controlar que la pila no esté vacía
            {
                Ultimo = Ultimo.Anterior;
                if (Ultimo == null) // si la Pila queda vacía, asignar nulo también al Primero
                {
                    Primero = null;
                }
            }
            return nodo; // devuelve el nodo eliminado
        }

        public List<Nodo> Listar() // recorre la Pila y devuelve la lista de nodos que contiene, desde el Ultimo hasta el Primero
        {
            List<Nodo> lista = new List<Nodo>(); // crea una lista vacía
            Nodo nodo = Ultimo;
            while (nodo != null)
            {
                lista.Add(nodo); // agrega cada nodo a la lista
                nodo = nodo.Anterior;
            }
            return lista; // devuelve la lista de nodos
        }
    }
}
