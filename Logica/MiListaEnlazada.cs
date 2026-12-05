using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazada_DianaEvelin.Logica
{
    internal class MiListaEnlazada
    {


        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;


        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }


        public bool EstaVacia => _cantidad == 0;
        public int Cantidad => _cantidad;

        // Agrega al final
        public void Agregar(int numero)
        {
            Nodo nuevo = new Nodo(numero);

            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

        // Inserta en una posicion
        public void Insertar(int numero, int posicion)
        {
            if (posicion < 0)
            {
                posicion = 0;
            }
            if (posicion > _cantidad)
            {
                posicion = _cantidad;
            }

            // Si es al final, es lo mismo que Agregar
            if (posicion == _cantidad)
            {
                Agregar(numero);
                return;
            }

            Nodo nuevo = new Nodo(numero);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                Nodo anterior = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    anterior = anterior.Siguiente;
                }
                nuevo.Siguiente = anterior.Siguiente;
                anterior.Siguiente = nuevo;
            }
            _cantidad++;
        }

        // Elimina por posicion
        public void EliminarPosicion(int posicion)
        {
            if (EstaVacia)
            {
                throw new Exception("La lista esta vacia");
            }
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new Exception("Posicion invalida");
            }

            if (posicion == 0)
            {
                _inicio = _inicio.Siguiente;
                if (_cantidad == 1)
                {
                    _fin = null;
                }
            }
            else
            {
                Nodo anterior = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    anterior = anterior.Siguiente;
                }
                anterior.Siguiente = anterior.Siguiente.Siguiente;

                if (posicion == _cantidad - 1)
                {
                    _fin = anterior;
                }
            }
            _cantidad--;
        }

        // Elimina por valor (la primera vez que aparece)
        public bool EliminarValor(int valor)
        {
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    EliminarPosicion(posicion);
                    return true;
                }
                actual = actual.Siguiente;
                posicion++;
            }
            return false;
        }

        // Cambia el valor de una posicion
        public void Cambiar(int posicion, int nuevoValor)
        {
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new Exception("Posicion invalida");
            }

            Nodo actual = _inicio;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente;
            }
            actual.Dato = nuevoValor;
        }

        // Llena con numeros aleatorios
        public void Llenar(int cantidad, int minimo, int maximo)
        {
            Random oRandom = new Random();
            for (int i = 0; i < cantidad; i++)
            {
                Agregar(oRandom.Next(minimo, maximo));
            }
        }

        // Muestra la lista (10 por renglon)
        public override string ToString()
        {
            if (EstaVacia)
            {
                return "La lista esta vacia";
            }

            StringBuilder salida = new StringBuilder();
            Nodo actual = _inicio;
            int contador = 0;

            while (actual != null)
            {
                salida.Append(actual.Dato + "\t");
                contador++;

                if (contador > 9)
                {
                    contador = 0;
                    salida.Append("\n");
                }
                actual = actual.Siguiente;
            }
            return salida.ToString();
        }

        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        public bool EsPrimo(int numero)
        {
            if (numero < 2)
            {
                return false;
            }
            for (int i = 2; i * i <= numero; i++)
            {
                if (numero % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                {
                    pares.Agregar(actual.Dato);
                }
                actual = actual.Siguiente;
            }
            return pares;
        }

        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                {
                    primos.Agregar(actual.Dato);
                }
                actual = actual.Siguiente;
            }
            return primos;
        }

        // Regresa la posicion, o -1 si no lo encuentra
        public int BusquedaSecuencial(int valor)
        {
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    return posicion;
                }
                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        // Igual, pero tambien cuenta las comparaciones
        public int BusquedaSecuencialMejorada(int valor, out int comparaciones)
        {
            Nodo actual = _inicio;
            int posicion = 0;
            comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;
                if (actual.Dato == valor)
                {
                    return posicion;
                }
                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        // Regresa una lista con todas las posiciones donde aparece
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    posiciones.Agregar(posicion);
                }
                actual = actual.Siguiente;
                posicion++;
            }
            return posiciones;
        }

        // Burbuja: compara de dos en dos y manda el mayor hacia el final
        public void OrdenamientoBurbuja()
        {
            if (_cantidad < 2)
            {
                return;
            }

            for (int i = 0; i < _cantidad - 1; i++)
            {
                Nodo actual = _inicio;
                for (int j = 0; j < _cantidad - 1 - i; j++)
                {
                    if (actual.Dato > actual.Siguiente.Dato)
                    {
                        int aux = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = aux;
                    }
                    actual = actual.Siguiente;
                }
            }
        }

        // Seleccion: busca el minimo y lo pone al principio
        public void OrdenamientoSeleccion()
        {
            Nodo i = _inicio;

            while (i != null && i.Siguiente != null)
            {
                Nodo minimo = i;
                Nodo j = i.Siguiente;

                while (j != null)
                {
                    if (j.Dato < minimo.Dato)
                    {
                        minimo = j;
                    }
                    j = j.Siguiente;
                }

                int aux = i.Dato;
                i.Dato = minimo.Dato;
                minimo.Dato = aux;

                i = i.Siguiente;
            }
        }

        // Insercion: toma cada nodo y lo mete en su lugar en una lista ya ordenada
        public void OrdenamientoInsercion()
        {
            if (_cantidad < 2)
            {
                return;
            }

            Nodo ordenado = null;
            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo siguiente = actual.Siguiente;

                if (ordenado == null || actual.Dato < ordenado.Dato)
                {
                    actual.Siguiente = ordenado;
                    ordenado = actual;
                }
                else
                {
                    Nodo temp = ordenado;
                    while (temp.Siguiente != null && temp.Siguiente.Dato < actual.Dato)
                    {
                        temp = temp.Siguiente;
                    }
                    actual.Siguiente = temp.Siguiente;
                    temp.Siguiente = actual;
                }
                actual = siguiente;
            }

            _inicio = ordenado;

            // Hay que volver a encontrar el ultimo nodo
            Nodo ultimo = _inicio;
            while (ultimo.Siguiente != null)
            {
                ultimo = ultimo.Siguiente;
            }
            _fin = ultimo;
        }

    }
}
