using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazada_DianaEvelin.Logica
{
    internal class Nodo
    {

        public int Dato;
        public Nodo Siguiente;

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }

    }
}
